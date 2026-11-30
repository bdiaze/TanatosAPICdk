using Npgsql;
using TanatosAPI.Entities.Models;
using TanatosAPI.Exceptions;
using TanatosAPI.Interfaces.Business;
using TanatosAPI.Interfaces.Repositories;
using TanatosAPI.Repositories;

namespace TanatosAPI.Business {
	public class TipoInteraccionBcp(ITipoInteraccionDao tipoInteraccionDao) : ITipoInteraccionBcp {
		public bool EstaVigente(TipoInteraccion? item) {
			return item != null && item.Vigencia;
		}

		public List<TipoInteraccion> FiltrarVigentes(List<TipoInteraccion> items) {
			return [.. items.Where(c => EstaVigente(c))];
		}

		public async Task<TipoInteraccion?> Obtener(long id, bool validarVigencia = false, NpgsqlTransaction? transaction = null) {
			TipoInteraccion? item = await tipoInteraccionDao.Obtener(id, transaction);
			if (validarVigencia && !EstaVigente(item)) throw new ErrorValidacion(TipoErrorValidacion.NoVigente, "El tipo de interacción no existe o no está vigente", "El tipo de interacción es inválida.");
			return item;
		}

		public async Task<List<TipoInteraccion>> ObtenerTodos(bool filtrarVigentes = false, NpgsqlTransaction? transaction = null) {
			List<TipoInteraccion> items = await tipoInteraccionDao.ObtenerTodos(transaction);
			if (filtrarVigentes) items = FiltrarVigentes(items);
			return items;
		}

		public async Task<TipoInteraccion> Crear(long id, string nombre, bool vigencia, NpgsqlTransaction? transaction = null) {
			TipoInteraccion nuevo = new() {
				Id = id,
				Nombre = nombre,
				Vigencia = vigencia
			};
			await tipoInteraccionDao.Insertar(nuevo, transaction);
			return nuevo;
		}

		public async Task Actualizar(TipoInteraccion item, NpgsqlTransaction? transaction = null) {
			await tipoInteraccionDao.Actualizar(item, transaction);
		}

		public async Task Eliminar(long id, NpgsqlTransaction? transaction = null) {
			await tipoInteraccionDao.Eliminar(id, transaction);
		}
	}
}
