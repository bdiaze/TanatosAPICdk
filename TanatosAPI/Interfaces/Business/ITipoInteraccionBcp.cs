using Npgsql;
using TanatosAPI.Entities.Models;

namespace TanatosAPI.Interfaces.Business {
	public interface ITipoInteraccionBcp {
		public bool EstaVigente(TipoInteraccion? item);
		public List<TipoInteraccion> FiltrarVigentes(List<TipoInteraccion> items);
		public Task<TipoInteraccion?> Obtener(long id, bool validarVigencia = false, NpgsqlTransaction? transaction = null);
		public Task<List<TipoInteraccion>> ObtenerTodos(bool filtrarVigentes = false, NpgsqlTransaction? transaction = null);
		public Task<TipoInteraccion> Crear(long id, string nombre, bool vigencia, NpgsqlTransaction? transaction = null);
		public Task Actualizar(TipoInteraccion item, NpgsqlTransaction? transaction = null);
		public Task Eliminar(long id, NpgsqlTransaction? transaction = null);
	}
}
