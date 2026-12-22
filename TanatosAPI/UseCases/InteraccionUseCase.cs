using TanatosAPI.Entities.Models;
using TanatosAPI.Exceptions;
using TanatosAPI.Interfaces.Business;
using TanatosAPI.Interfaces.Helpers;

namespace TanatosAPI.UseCases {
	public class InteraccionUseCase(IDatabaseConnectionHelper connectionHelper, IContactoBcp contactoBcp, IClienteBcp clienteBcp, INegocioBcp negocioBcp, IInteraccionBcp interaccionBcp, ITipoInteraccionBcp tipoInteraccionBcp, ITipoContactoBcp tipoContactoBcp) {
		public async Task<List<Interaccion>> ObtenerPorCliente(string sub, long idNegocio, long idCliente) {
			// Se valida que el negocio pertenezca al usuario y este vigente...
			_ = await negocioBcp.Obtener(idNegocio, validarVigencia: true, validarSub: sub);

			// Se valida que el cliente pertenezca al usuario y este vigente...
			_ = await clienteBcp.Obtener(idCliente, validarVigencia: true, validarSub: sub, validarIdNegocio: idNegocio);

			List<Interaccion> interacciones = await interaccionBcp.ObtenerPorCliente(idCliente, filtrarVigente: true);

			if (interacciones.Count > 0) {
				// Se obtienen los subclientes relacionados con el cliente...
				Dictionary<long, Cliente> clientes = [];
				if (interacciones.Any(i => i.IdClienteRelacionado != null)) {
					clientes = (await clienteBcp.ObtenerConPaginacion(
						sub,
						idNegocio,
						tipoCliente: 2 /* Subcliente */,
						idClientePadre: idCliente,
						vigencia: null,
						primerId: null,
						cantidad: null,
						busqueda: null
					)).ToDictionary(c => c.Id, c => c);
				}

				// Se obtienen los contactos relacionados con el cliente y sus subclientes...
				Dictionary<long, Contacto> contactos = [];
				if (interacciones.Any(i => i.IdContactoRelacionado != null)) {
					contactos = (await contactoBcp.ObtenerPorCliente([idCliente], filtrarVigente: false)).ToDictionary(c => c.Id, c => c);
					
					foreach (Cliente cliente in clientes.Values.ToList()) {
						Dictionary<long, Contacto> contactosSubcliente = (await contactoBcp.ObtenerPorCliente([cliente.Id], filtrarVigente: false)).ToDictionary(c => c.Id, c => c);
						contactos = contactos.Union(contactosSubcliente).ToDictionary(k => k.Key, v => v.Value);	
					}
				}

				if (contactos.Count > 0) {
					Dictionary<long, TipoContacto> tiposContactos = (await tipoContactoBcp.ObtenerTodos(filtrarVigentes: false)).ToDictionary(t => t.Id, t => t);
					foreach (Contacto contacto in contactos.Values) {
						contacto.TipoContacto = tiposContactos.GetValueOrDefault(contacto.IdTipoContacto);
					}
				}

				Dictionary<long, TipoInteraccion> tiposInteracciones = (await tipoInteraccionBcp.ObtenerTodos(filtrarVigentes: false)).ToDictionary(t => t.Id, t => t);

				interacciones.ForEach(i => {
					i.ClienteRelacionado = i.IdClienteRelacionado == null ? null : clientes.GetValueOrDefault(i.IdClienteRelacionado.Value);
					i.ContactoRelacionado = i.IdContactoRelacionado == null ? null : contactos.GetValueOrDefault(i.IdContactoRelacionado.Value);
					i.TipoInteraccion = tiposInteracciones.GetValueOrDefault(i.IdTipoInteraccion);
				});
			}

			return interacciones;
		}

		public async Task<Interaccion> Crear(string sub, long idNegocio, long idCliente, long? idClienteRelacionado, long? idContactoRelacionado, long idTipoInteraccion, DateTime fechaInteraccion, string detalle, IDatabaseTransaction? transaction = null) {
			bool ownsTransaction = transaction == null;
			IDatabaseConnection? connection = null;
			try {
				if (ownsTransaction) {
					connection = await connectionHelper.ObtenerConexionWrapper();
					transaction = await connection.BeginTransactionAsync();
				}
				detalle = detalle.Trim();

				// Se valida que el negocio pertenezca al usuario y este vigente...
				_ = await negocioBcp.Obtener(idNegocio, validarVigencia: true, validarSub: sub, transaction: transaction!.NpgsqlTransaction());

				// Se valida que el cliente pertenezca al usuario y este vigente...
				Cliente cliente = (await clienteBcp.Obtener(idCliente, validarVigencia: true, validarSub: sub, validarIdNegocio: idNegocio, forUpdate: true, transaction: transaction!.NpgsqlTransaction()))!;

				// Se valida que el cliente no sea subcliente...
				if (cliente.TipoCliente == 2 /* Subcliente */) {
					throw new ErrorValidacion(TipoErrorValidacion.ValorNoValido, "No se puede crear una interacción para un subcliente", "El cliente es inválido.");
				}

				// Se valida que el cliente relacionado pertenezca al usuario, sea un subcliente del cliente y este vigente...
				Cliente? clienteRelacionado = null;
				if (idClienteRelacionado != null) {
					clienteRelacionado = await clienteBcp.Obtener(idClienteRelacionado.Value, validarVigencia: true, validarSub: sub, validarIdNegocio: idNegocio, validarIdClientePadre: idCliente, transaction: transaction!.NpgsqlTransaction());
				}

				// Se valida que el contacto relacionado pertenezca al cliente relacionado o al cliente y este vigente...
				Contacto? contactoRelacionado = null;
				if (idContactoRelacionado != null) {
					contactoRelacionado = await contactoBcp.Obtener(idContactoRelacionado.Value, validarVigencia: true, validarIdCliente: idClienteRelacionado ?? idCliente, transaction: transaction!.NpgsqlTransaction());
					contactoRelacionado?.TipoContacto = await tipoContactoBcp.Obtener(contactoRelacionado.IdTipoContacto, validarVigencia: false, transaction: transaction!.NpgsqlTransaction());
				}

				// Se valida que el tipo de interacción este vigente...
				TipoInteraccion tipoInteraccion = (await tipoInteraccionBcp.Obtener(idTipoInteraccion, validarVigencia: true, transaction!.NpgsqlTransaction()))!;

				Interaccion nuevo = await interaccionBcp.Crear(idCliente, idClienteRelacionado, idContactoRelacionado, idTipoInteraccion, fechaInteraccion, detalle, transaction: transaction!.NpgsqlTransaction());
				nuevo.ClienteRelacionado = clienteRelacionado;
				nuevo.ContactoRelacionado = contactoRelacionado;
				nuevo.TipoInteraccion = tipoInteraccion;

				if (cliente.UltimaInteraccion == null || nuevo.FechaInteraccion > cliente.UltimaInteraccion) {
					cliente.UltimaInteraccion = nuevo.FechaInteraccion;
					await clienteBcp.Actualizar(cliente, transaction: transaction!.NpgsqlTransaction());
				}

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

		public async Task<Interaccion> Actualizar(string sub, long idNegocio, long idCliente, long idInteraccion, long? idClienteRelacionado, long? idContactoRelacionado, long idTipoInteraccion, DateTime fechaInteraccion, string detalle, IDatabaseTransaction? transaction = null) {
			bool ownsTransaction = transaction == null;
			IDatabaseConnection? connection = null;
			try {
				if (ownsTransaction) {
					connection = await connectionHelper.ObtenerConexionWrapper();
					transaction = await connection.BeginTransactionAsync();
				}
				detalle = detalle.Trim();

				// Se valida que el negocio pertenezca al usuario y este vigente...
				_ = await negocioBcp.Obtener(idNegocio, validarVigencia: true, validarSub: sub, transaction: transaction!.NpgsqlTransaction());

				// Se valida que el cliente pertenezca al usuario y este vigente...
				Cliente cliente = (await clienteBcp.Obtener(idCliente, validarVigencia: true, validarSub: sub, validarIdNegocio: idNegocio, forUpdate: true, transaction: transaction!.NpgsqlTransaction()))!;

				// Se valida que el cliente no sea subcliente...
				if (cliente.TipoCliente == 2 /* Subcliente */) {
					throw new ErrorValidacion(TipoErrorValidacion.ValorNoValido, "No se puede actualizar una interacción para un subcliente", "El cliente es inválido.");
				}

				// Se valida que la interacción pertenezca al cliente y este vigente...
				Interaccion existente = (await interaccionBcp.Obtener(idInteraccion, validarVigencia: true, validarIdCliente: idCliente, transaction: transaction!.NpgsqlTransaction()))!;

				// Se valida que el cliente relacionado pertenezca al usuario, sea un subcliente del cliente y este vigente...
				Cliente? clienteRelacionado = null;
				if (idClienteRelacionado != null) {
					clienteRelacionado = await clienteBcp.Obtener(idClienteRelacionado.Value, validarVigencia: idClienteRelacionado != existente.IdClienteRelacionado, validarSub: sub, validarIdNegocio: idNegocio, validarIdClientePadre: idCliente, transaction: transaction!.NpgsqlTransaction());
				}

				// Se valida que el contacto relacionado pertenezca al cliente relacionado o al cliente y este vigente...
				Contacto? contactoRelacionado = null;
				if (idContactoRelacionado != null) {
					contactoRelacionado = await contactoBcp.Obtener(idContactoRelacionado.Value, validarVigencia: idContactoRelacionado != existente.IdContactoRelacionado, validarIdCliente: idClienteRelacionado ?? idCliente, transaction: transaction!.NpgsqlTransaction());
					contactoRelacionado?.TipoContacto = await tipoContactoBcp.Obtener(contactoRelacionado.IdTipoContacto, validarVigencia: false, transaction: transaction!.NpgsqlTransaction());
				}

				// Se valida que el tipo de interacción este vigente...
				TipoInteraccion tipoInteraccion = (await tipoInteraccionBcp.Obtener(idTipoInteraccion, validarVigencia: true, transaction!.NpgsqlTransaction()))!;

				// Si se cambia la fecha de interacción, se actualiza la última interacción si es mayor, o se recalcula si es menor y era la última interacción...
				if (existente.FechaInteraccion != fechaInteraccion) {
					if (cliente.UltimaInteraccion == null || fechaInteraccion > cliente.UltimaInteraccion) {
						cliente.UltimaInteraccion = fechaInteraccion;
						await clienteBcp.Actualizar(cliente, transaction: transaction!.NpgsqlTransaction());
					} else if (existente.FechaInteraccion == cliente.UltimaInteraccion) {
						// Se obtiene la mayor fecha de interacción del cliente (excluyendo caso actual), y se compara con la nueva fecha de interacción...
						List<Interaccion> otrasInteracciones = [.. (await interaccionBcp.ObtenerPorCliente(idCliente, filtrarVigente: true, transaction!.NpgsqlTransaction())).Where(i => i.Id != idInteraccion)];
						DateTime? mayorInteraccion = otrasInteracciones.Count > 0 ? otrasInteracciones.Max(i => i.FechaInteraccion) : null;
						if (mayorInteraccion == null) {
							cliente.UltimaInteraccion = fechaInteraccion;
							await clienteBcp.Actualizar(cliente, transaction: transaction!.NpgsqlTransaction());
						} else {
							cliente.UltimaInteraccion = fechaInteraccion > mayorInteraccion ? fechaInteraccion : mayorInteraccion;
							await clienteBcp.Actualizar(cliente, transaction: transaction!.NpgsqlTransaction());
						}
					}
				}

				if (existente.IdClienteRelacionado != idClienteRelacionado || existente.IdContactoRelacionado != idContactoRelacionado ||
					existente.IdTipoInteraccion != idTipoInteraccion || existente.FechaInteraccion != fechaInteraccion ||
					existente.Detalle != detalle) {

					existente.IdClienteRelacionado = idClienteRelacionado;
					existente.IdContactoRelacionado = idContactoRelacionado;
					existente.IdTipoInteraccion = idTipoInteraccion;
					existente.FechaInteraccion = fechaInteraccion;
					existente.Detalle = detalle;

					await interaccionBcp.Actualizar(existente, transaction: transaction!.NpgsqlTransaction());
				}

				existente.ClienteRelacionado = clienteRelacionado;
				existente.ContactoRelacionado = contactoRelacionado;
				existente.TipoInteraccion = tipoInteraccion;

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

		public async Task Eliminar(string sub, long idNegocio, long idCliente, long idInteraccion, IDatabaseTransaction? transaction = null) {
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
				Cliente cliente = (await clienteBcp.Obtener(idCliente, validarVigencia: true, validarSub: sub, validarIdNegocio: idNegocio, forUpdate: true, transaction: transaction!.NpgsqlTransaction()))!;

				// Se valida que la interacción pertenezca al cliente y este vigente...
				Interaccion? interaccion = await interaccionBcp.Obtener(idInteraccion, filtrarVigente: true, validarIdCliente: idCliente, transaction: transaction!.NpgsqlTransaction());
								
				if (interaccion != null) {
					if (interaccion.FechaInteraccion == cliente.UltimaInteraccion) {
						// Se obtiene la mayor fecha de interacción del cliente (excluyendo caso actual), y se compara con la nueva fecha de interacción...
						List<Interaccion> otrasInteracciones = [.. (await interaccionBcp.ObtenerPorCliente(idCliente, filtrarVigente: true, transaction!.NpgsqlTransaction())).Where(i => i.Id != idInteraccion)];;
						cliente.UltimaInteraccion = otrasInteracciones.Count > 0 ? otrasInteracciones.Max(i => i.FechaInteraccion) : null;
						await clienteBcp.Actualizar(cliente, transaction: transaction!.NpgsqlTransaction());
					}

					await interaccionBcp.Eliminar(interaccion, transaction!.NpgsqlTransaction());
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
