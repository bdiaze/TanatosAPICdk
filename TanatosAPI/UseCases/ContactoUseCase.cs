using System.Transactions;
using TanatosAPI.Entities.Models;
using TanatosAPI.Exceptions;
using TanatosAPI.Interfaces.Business;
using TanatosAPI.Interfaces.Helpers;

namespace TanatosAPI.UseCases {
	public class ContactoUseCase(IDatabaseConnectionHelper connectionHelper, IContactoBcp contactoBcp, IClienteBcp clienteBcp, ITipoContactoBcp tipoContactoBcp, INegocioBcp negocioBcp) {
		public async Task<List<Contacto>> ObtenerPorCliente(string sub, long idNegocio, long idCliente) {
			// Se valida que el negocio pertenezca al usuario y este vigente...
			_ = await negocioBcp.Obtener(idNegocio, validarVigencia: true, validarSub: sub);

			// Se valida que el cliente pertenezca al usuario y este vigente...
			_ = await clienteBcp.Obtener(idCliente, validarVigencia: true, validarSub: sub, validarIdNegocio: idNegocio);

			List<Contacto> contactos = await contactoBcp.ObtenerPorCliente([idCliente], filtrarVigente: true);
			
			if (contactos.Count > 0) {
				Dictionary<long, TipoContacto> tiposContactos = (await tipoContactoBcp.ObtenerTodos()).ToDictionary(tc => tc.Id, tc => tc);

				contactos.ForEach(c => {
					c.TipoContacto = tiposContactos.GetValueOrDefault(c.IdTipoContacto);
				});
			}

			return contactos;
		}

		public async Task<Contacto> Crear(string sub, long idNegocio, long idCliente, long idTipoContacto, string valor, bool principal, IDatabaseTransaction? transaction = null) {
			bool ownsTransaction = transaction == null;
			IDatabaseConnection? connection = null;
			try {
				if (ownsTransaction) {
					connection = await connectionHelper.ObtenerConexionWrapper();
					transaction = await connection.BeginTransactionAsync();
				}

				// Se valida que el negocio pertenezca al usuario y este vigente...
				_ = await negocioBcp.Obtener(idNegocio, validarVigencia: true, validarSub: sub, transaction: transaction!.NpgsqlTransaction());

				// Se valida que el cliente pertenezca al usuario y este vigente...
				_ = await clienteBcp.Obtener(idCliente, validarVigencia: true, validarSub: sub, validarIdNegocio: idNegocio, transaction: transaction!.NpgsqlTransaction());

				// Se valida que el tipo de contacto este vigente...
				TipoContacto tipoContacto = (await tipoContactoBcp.Obtener(idTipoContacto, validarVigencia: true, transaction: transaction!.NpgsqlTransaction()))!;

				// Se valida que el valor del contacto sea válido...
				if (tipoContactoBcp.RegexInvalido(tipoContacto, valor)) {
					throw new ErrorValidacion(TipoErrorValidacion.ValorNoValido, "El valor del contacto no cumple con el formato requerido", "El formato del contacto es inválido.");
				}

				// Se valida que no exista otro contacto vigente del mismo tipo y valor para el cliente...
				List<Contacto> contactosExistentes = await contactoBcp.ObtenerPorCliente([idCliente], filtrarVigente: true, transaction: transaction!.NpgsqlTransaction());
				if (contactosExistentes.Any(c => c.IdTipoContacto == idTipoContacto && c.Valor == valor)) {
					throw new ErrorValidacion(TipoErrorValidacion.YaExiste, "Ya existe un contacto vigente del mismo tipo y valor para el cliente", "El contacto ya existe.");
				}

				Contacto nuevo = await contactoBcp.Crear(idCliente, idTipoContacto, valor, principal, transaction!.NpgsqlTransaction());
				nuevo.TipoContacto = tipoContacto;

				if (ownsTransaction) {
					await transaction!.CommitAsync();
				}

				return nuevo;
			} catch {
				if (ownsTransaction && transaction != null) {
					await transaction.RollbackAsync();
				}
				throw;
			} finally {
				if (ownsTransaction) {
					if (transaction != null) await transaction.DisposeAsync();
					if (connection != null) await connection.DisposeAsync();
				}
			}
		}

		public async Task<Contacto> Actualizar(string sub, long idNegocio, long idCliente, long idContacto, long idTipoContacto, string valor, bool principal, IDatabaseTransaction? transaction = null) {
			bool ownsTransaction = transaction == null;
			IDatabaseConnection? connection = null;
			try {
				if (ownsTransaction) {
					connection = await connectionHelper.ObtenerConexionWrapper();
					transaction = await connection.BeginTransactionAsync();
				}

				// Se valida que el negocio pertenezca al usuario y este vigente...
				_ = await negocioBcp.Obtener(idNegocio, validarVigencia: true, validarSub: sub, transaction: transaction!.NpgsqlTransaction());

				// Se valida que el cliente pertenezca al usuario y este vigente...
				_ = await clienteBcp.Obtener(idCliente, validarVigencia: true, validarSub: sub, validarIdNegocio: idNegocio, transaction: transaction!.NpgsqlTransaction());

				// Se valida que el contacto pertenezca al cliente y este vigente...
				Contacto existente = (await contactoBcp.Obtener(idContacto, validarVigencia: true, validarIdCliente: idCliente, transaction: transaction!.NpgsqlTransaction()))!;

				// Se valida que el tipo de contacto este vigente...
				TipoContacto tipoContacto = (await tipoContactoBcp.Obtener(idTipoContacto, validarVigencia: true, transaction: transaction!.NpgsqlTransaction()))!;

				// Se valida que el valor del contacto sea válido...
				if (tipoContactoBcp.RegexInvalido(tipoContacto, valor)) {
					throw new ErrorValidacion(TipoErrorValidacion.ValorNoValido, "El valor del contacto no cumple con el formato requerido", "El formato del contacto es inválido.");
				}

				// Se valida que no exista otro contacto vigente del mismo tipo y valor para el cliente...
				List<Contacto> contactosExistentes = await contactoBcp.ObtenerPorCliente([idCliente], filtrarVigente: true, transaction: transaction!.NpgsqlTransaction());
				if (contactosExistentes.Any(c => c.Id != idContacto && c.IdTipoContacto == idTipoContacto && c.Valor == valor)) {
					throw new ErrorValidacion(TipoErrorValidacion.YaExiste, "Ya existe un contacto vigente del mismo tipo y valor para el cliente", "El contacto ya existe.");
				}

				if (existente.IdTipoContacto != idTipoContacto || existente.Valor != valor || existente.Principal != principal) {
					existente.IdTipoContacto = idTipoContacto;
					existente.Valor = valor;
					existente.Principal = principal;

					await contactoBcp.Actualizar(existente, transaction!.NpgsqlTransaction());
				}

				existente.TipoContacto = tipoContacto;

				if (ownsTransaction) {
					await transaction!.CommitAsync();
				}

				return existente;
			} catch {
				if (ownsTransaction && transaction != null) {
					await transaction.RollbackAsync();
				}
				throw;
			} finally {
				if (ownsTransaction) {
					if (transaction != null) await transaction.DisposeAsync();
					if (connection != null) await connection.DisposeAsync();
				}
			}
		}

		public async Task Eliminar(string sub, long idNegocio, long idCliente, long idContacto, IDatabaseTransaction? transaction = null) {
			bool ownsTransaction = transaction == null;
			IDatabaseConnection? connection = null;
			try {
				if (ownsTransaction) {
					connection = await connectionHelper.ObtenerConexionWrapper();
					transaction = await connection.BeginTransactionAsync();
				}

				// Se valida que el negocio pertenezca al usuario y este vigente...
				_ = await negocioBcp.Obtener(idNegocio, validarVigencia: true, validarSub: sub, transaction: transaction!.NpgsqlTransaction());

				// Se valida que el cliente pertenezca al usuario y este vigente...
				_ = await clienteBcp.Obtener(idCliente, validarVigencia: true, validarSub: sub, validarIdNegocio: idNegocio, transaction: transaction!.NpgsqlTransaction());

				// Se valida que el contacto pertenezca al cliente y este vigente...
				Contacto? contacto = await contactoBcp.Obtener(idContacto, filtrarVigente: true, validarIdCliente: idCliente, transaction: transaction!.NpgsqlTransaction());

				if (contacto != null) {
					await contactoBcp.Eliminar(contacto, transaction!.NpgsqlTransaction());
				}

				if (ownsTransaction) {
					await transaction!.CommitAsync();
				}
			} catch {
				if (ownsTransaction && transaction != null) {
					await transaction.RollbackAsync();
				}
				throw;
			} finally {
				if (ownsTransaction) {
					if (transaction != null) await transaction.DisposeAsync();
					if (connection != null) await connection.DisposeAsync();
				}
			}
		}
	}
}
