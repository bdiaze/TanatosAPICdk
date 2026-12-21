using System.Text.RegularExpressions;
using TanatosAPI.Entities.Models;
using TanatosAPI.Exceptions;
using TanatosAPI.Helpers;
using TanatosAPI.Interfaces.Business;
using TanatosAPI.Interfaces.Helpers;

namespace TanatosAPI.UseCases {
	public class ClienteUseCase(IDatabaseConnectionHelper connectionHelper, IClienteBcp clienteBcp, INegocioBcp negocioBcp, IContactoBcp contactoBcp, ITipoContactoBcp tipoContactoBcp) {
		public async Task<(List<Cliente> items, long? siguienteId)> ObtenerConPaginacion(string sub, long idNegocio, short tipoCliente, long? idClientePadre = null, long? primerId = null, string? busqueda = null) {
			busqueda = busqueda?.Trim();
			if (string.IsNullOrWhiteSpace(busqueda)) busqueda = null;

			// Se valida que el negocio este vigente y pertenezca al usuario...
			_ = await negocioBcp.Obtener(idNegocio, validarVigencia: true, validarSub: sub);

			int cantRegistros = 20;
			List<Cliente> items = await clienteBcp.ObtenerConPaginacion(sub, idNegocio, tipoCliente, idClientePadre, vigencia: true, primerId, cantidad: cantRegistros + 1, busqueda);
			bool hayMas = items.Count > cantRegistros;

			long? siguiente = null;
			if (hayMas) {
				siguiente = items[^1].Id;
				items.RemoveAt(items.Count - 1);
			}

			if (items.Count > 0) {
                List<Contacto> contactos = await contactoBcp.ObtenerPorCliente([.. items.Select(c => c.Id)], filtrarVigente: true);
				if (contactos.Count > 0) {
					Dictionary<long, TipoContacto> tiposContacto = (await tipoContactoBcp.ObtenerTodos()).ToDictionary(t => t.Id, t => t);
					contactos.ForEach(c => c.TipoContacto = tiposContacto.GetValueOrDefault(c.IdTipoContacto));
				}

                ILookup<long, Contacto> contactosPorCliente = contactos.ToLookup(c => c.IdCliente);
                items.ForEach(c => c.Contactos = [.. contactosPorCliente[c.Id]]);
            }

			return (items, siguiente);
		}

		public async Task<Cliente> Obtener(string sub, long idNegocio, long idCliente) {
			// Se valida que el negocio este vigente y pertenezca al usuario...
			_ = await negocioBcp.Obtener(idNegocio, validarVigencia: true, validarSub: sub);

			Cliente cliente = (await clienteBcp.Obtener(idCliente, validarVigencia: true, validarSub: sub, validarIdNegocio: idNegocio))!;
			cliente.Contactos = await contactoBcp.ObtenerPorCliente([cliente.Id], filtrarVigente: true);
			if (cliente.Contactos.Count > 0) {
				Dictionary<long, TipoContacto> tiposContacto = (await tipoContactoBcp.ObtenerTodos()).ToDictionary(t => t.Id, t => t);
				cliente.Contactos.ForEach(c => c.TipoContacto = tiposContacto.GetValueOrDefault(c.IdTipoContacto));
			}

			return cliente;
		}

		public async Task<Cliente> Crear(string sub, long idNegocio, short tipoPersona, short tipoCliente, string? rut, string nombre, long? idClientePadre, string? observacion, IDatabaseTransaction ? transaction = null) {
			bool ownsTransaction = transaction == null;
			IDatabaseConnection? connection = null;
			try {
				if (ownsTransaction) {
					connection = await connectionHelper.ObtenerConexionWrapper();
					transaction = await connection.BeginTransactionAsync();
				}

				if (rut != null) rut = Regex.Replace(rut.ToUpper(), @"[^0-9K]", "", RegexOptions.NonBacktracking);
				if (string.IsNullOrWhiteSpace(rut)) rut = null;
				if (rut != null && !RutHelper.RutValido(rut)) throw new ErrorValidacion(TipoErrorValidacion.ValorNoValido, "El RUT es inválido.");

				nombre = nombre.Trim();
				observacion = observacion?.Trim();
				if (string.IsNullOrWhiteSpace(observacion)) observacion = null;

				if (!new[] { 1, 2 }.Contains(tipoPersona)) {
					throw new ErrorValidacion(TipoErrorValidacion.TipoNoValido, "El tipo de persona es inválido.");
				}

				if (!new[] { 1, 2 }.Contains(tipoCliente)) {
					throw new ErrorValidacion(TipoErrorValidacion.TipoNoValido, "El tipo de cliente es inválido.");
				}

				// Si es subcliente, debe incluir idClientePadre...
				if (tipoCliente == 2 /* Subcliente */ && idClientePadre == null) {
					throw new ErrorValidacion(TipoErrorValidacion.ValorNoValido, "El cliente es subcliente, pero no se proporcionó el ID del cliente padre", "Se debe indicar el cliente al que pertenece.");
				}

				// Si es cliente, no debe incluir idClientePadre...
				if (tipoCliente == 1 /* Cliente */ && idClientePadre != null) {
					throw new ErrorValidacion(TipoErrorValidacion.ValorNoValido, "El cliente es cliente, pero se proporcionó un ID de cliente padre", "No se debe indicar un cliente al que pertenezca.");
				}

				// Se valida que el negocio pertenezca al usuario y este vigente...
				_ = (await negocioBcp.Obtener(idNegocio, validarVigencia: true, validarSub: sub, transaction: transaction!.NpgsqlTransaction()))!;

				// Se valida que el cliente padre exista y pertenezca al negocio...
				if (idClientePadre != null) {
					_ = await clienteBcp.Obtener(idClientePadre.Value, validarVigencia: true, validarSub: sub, validarIdNegocio: idNegocio, transaction: transaction!.NpgsqlTransaction());
				}

				// Se valida que no exista otro cliente con el mismo nombre ni RUT...
				List<Cliente> clientesExistentes = await clienteBcp.ObtenerConPaginacion(sub, idNegocio, tipoCliente, idClientePadre, vigencia: true, primerId: null, cantidad: null, busqueda: null, transaction: transaction!.NpgsqlTransaction());
				if (clientesExistentes.Any(c => c.Nombre.Equals(nombre, StringComparison.InvariantCultureIgnoreCase))) {
					throw new ErrorValidacion(TipoErrorValidacion.YaExiste, "Ya existe un cliente con el mismo nombre.");
				}
				if (rut != null && clientesExistentes.Any(c => c.Rut != null && c.Rut.Equals(rut, StringComparison.InvariantCultureIgnoreCase))) {
					throw new ErrorValidacion(TipoErrorValidacion.YaExiste, "Ya existe un cliente con el mismo RUT.");
				}

				Cliente nuevo = await clienteBcp.Crear(sub, idNegocio, tipoPersona, tipoCliente, rut, nombre, idClientePadre, observacion, transaction!.NpgsqlTransaction());
				nuevo.Contactos = [];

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

		public async Task<Cliente> Actualizar(string sub, long idNegocio, long idCliente, short tipoPersona, string? rut, string nombre, string? observacion, IDatabaseTransaction? transaction = null) {
			bool ownsTransaction = transaction == null;
			IDatabaseConnection? connection = null;
			try {
				if (ownsTransaction) {
					connection = await connectionHelper.ObtenerConexionWrapper();
					transaction = await connection.BeginTransactionAsync();
				}

				if (rut != null) rut = Regex.Replace(rut.ToUpper(), @"[^0-9K]", "", RegexOptions.NonBacktracking);
				if (string.IsNullOrWhiteSpace(rut)) rut = null;
				if (rut != null && !RutHelper.RutValido(rut)) throw new ErrorValidacion(TipoErrorValidacion.ValorNoValido, "El RUT es inválido.");

				nombre = nombre.Trim();
				observacion = observacion?.Trim();
				if (string.IsNullOrWhiteSpace(observacion)) observacion = null;

				if (!new[] { 1, 2 }.Contains(tipoPersona)) {
					throw new ErrorValidacion(TipoErrorValidacion.TipoNoValido, "El tipo de persona es inválido.");
				}

				// Se valida que el cliente pertenezca al usuario y este vigente...
				Cliente cliente = (await clienteBcp.Obtener(idCliente, validarVigencia: true, validarSub: sub, validarIdNegocio: idNegocio, transaction: transaction!.NpgsqlTransaction()))!;

				// Se valida que el negocio pertenezca al usuario y este vigente...
				_ = (await negocioBcp.Obtener(idNegocio, validarVigencia: true, validarSub: sub, transaction: transaction!.NpgsqlTransaction()))!;

				// Se valida que no exista otro cliente con el mismo nombre ni RUT...
				List<Cliente> clientesExistentes = await clienteBcp.ObtenerConPaginacion(sub, idNegocio, cliente.TipoCliente, cliente.IdClientePadre, vigencia: true, primerId: null, cantidad: null, busqueda: null, transaction: transaction!.NpgsqlTransaction());
				if (clientesExistentes.Any(c => c.Id != cliente.Id && c.Nombre.Equals(nombre, StringComparison.InvariantCultureIgnoreCase))) {
					throw new ErrorValidacion(TipoErrorValidacion.YaExiste, "Ya existe un cliente con el mismo nombre.");
				}
				if (rut != null && clientesExistentes.Any(c => c.Id != cliente.Id && c.Rut != null && c.Rut.Equals(rut, StringComparison.InvariantCultureIgnoreCase))) {
					throw new ErrorValidacion(TipoErrorValidacion.YaExiste, "Ya existe un cliente con el mismo RUT.");
				}

                if (cliente.TipoPersona != tipoPersona || cliente.Rut != rut || cliente.Nombre != nombre || cliente.Observacion != observacion) {
					cliente.TipoPersona = tipoPersona;
					cliente.Rut = rut;
					cliente.Nombre = nombre;
					cliente.Observacion = observacion;

					await clienteBcp.Actualizar(cliente, transaction!.NpgsqlTransaction());
				}

                // Se obtienen los contactos del cliente para retorno...
                List<Contacto> contactos = await contactoBcp.ObtenerPorCliente([idCliente], filtrarVigente: true);
                if (contactos.Count > 0) {
                    Dictionary<long, TipoContacto> tiposContacto = (await tipoContactoBcp.ObtenerTodos()).ToDictionary(t => t.Id, t => t);
                    contactos.ForEach(c => c.TipoContacto = tiposContacto.GetValueOrDefault(c.IdTipoContacto));
                }
				cliente.Contactos = contactos;

                if (ownsTransaction) {
					await transaction!.CommitAsync();
				}

				return cliente;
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

		public async Task Eliminar(string sub, long idNegocio, long idCliente, IDatabaseTransaction? transaction = null) {
			bool ownsTransaction = transaction == null;
			IDatabaseConnection? connection = null;
			try {
				if (ownsTransaction) {
					connection = await connectionHelper.ObtenerConexionWrapper();
					transaction = await connection.BeginTransactionAsync();
				}

				// Se valida que el negocio pertenezca al usuario y este vigente...
				_ = (await negocioBcp.Obtener(idNegocio, validarVigencia: true, validarSub: sub, transaction: transaction!.NpgsqlTransaction()))!;

				Cliente? cliente = await clienteBcp.Obtener(idCliente, filtrarVigente: true, validarSub: sub, validarIdNegocio: idNegocio, transaction: transaction!.NpgsqlTransaction());
				if (cliente != null) {
					await clienteBcp.Eliminar(cliente, transaction!.NpgsqlTransaction());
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
