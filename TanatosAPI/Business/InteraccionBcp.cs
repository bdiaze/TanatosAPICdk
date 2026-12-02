using Npgsql;
using TanatosAPI.Entities.Models;
using TanatosAPI.Exceptions;
using TanatosAPI.Interfaces.Business;
using TanatosAPI.Interfaces.Helpers;
using TanatosAPI.Interfaces.Repositories;
using TanatosAPI.Repositories;

namespace TanatosAPI.Business {
	public class InteraccionBcp(IDateTimeProvider dateTimeProvider, IInteraccionDao interaccionDao) : IInteraccionBcp {
		public bool EstaVigente(Interaccion? item) {
			return item != null && item.Vigencia;
		}

		public bool PerteneceCliente(Interaccion item, long idCliente) {
			return item.IdCliente == idCliente;
		}

		public List<Interaccion> FiltrarVigentes(List<Interaccion> items) {
			return [.. items.Where(c => EstaVigente(c))];
		}

		public async Task<Interaccion?> Obtener(long id, bool filtrarVigente = false, bool validarVigencia = false, long? validarIdCliente = null, NpgsqlTransaction? transaction = null) {
			Interaccion? item = (await interaccionDao.Obtener([id], transaction)).FirstOrDefault();
			if (validarVigencia && !EstaVigente(item)) throw new ErrorValidacion(TipoErrorValidacion.NoVigente, "La interacción no existe o no está vigente", "La interacción es inválida.");
			if (item != null) {
				if (validarIdCliente != null && !PerteneceCliente(item, validarIdCliente.Value)) throw new ErrorValidacion(TipoErrorValidacion.NoPertenece, "La interacción no pertenece al cliente", "La interacción es inválida.");
			}

			// Se aplican los filtros...
			if (filtrarVigente && !EstaVigente(item)) return null;
			return item;
		}

		public async Task<List<Interaccion>> ObtenerPorCliente(long idCliente, bool filtrarVigente = false, NpgsqlTransaction? transaction = null) {
			List<Interaccion> items = await interaccionDao.ObtenerPorCliente([idCliente], transaction);
			if (filtrarVigente) items = FiltrarVigentes(items);
			return items;
		}

		public async Task<Interaccion> Crear(long idCliente, long? idClienteRelacionado, long? idContactoRelacionado, long idTipoInteraccion, DateTime fechaInteraccion, string detalle, NpgsqlTransaction? transaction = null) {
			Interaccion nuevo = new() {
				Id = 0,
				IdCliente = idCliente,
				IdClienteRelacionado = idClienteRelacionado,
				IdContactoRelacionado = idContactoRelacionado,
				IdTipoInteraccion = idTipoInteraccion,
				FechaInteraccion = fechaInteraccion,
				Detalle = detalle,
				FechaCreacion = dateTimeProvider.UtcNow,
				FechaEliminacion = null,
				Vigencia = true
			};
			nuevo.Id = await interaccionDao.Insertar(nuevo, transaction);
			return nuevo;
		}

		public async Task Actualizar(Interaccion item, NpgsqlTransaction? transaction = null) {
			await interaccionDao.Actualizar(item, transaction);
		}

		public async Task Eliminar(Interaccion item, NpgsqlTransaction? transaction = null) {
			if (EstaVigente(item)) {
				item.FechaEliminacion = dateTimeProvider.UtcNow;
				item.Vigencia = false;
				await interaccionDao.Actualizar(item, transaction);
			}
		}
	}
}
