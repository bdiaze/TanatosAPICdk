using Npgsql;
using TanatosAPI.Entities.Models;

namespace TanatosAPI.Interfaces.Business {
	public interface ITipoContactoBcp {
		public bool EstaVigente(TipoContacto? item);
		public List<TipoContacto> FiltrarVigentes(List<TipoContacto> items);
		public bool RegexInvalido(TipoContacto item, string valor);
		public Task<TipoContacto?> Obtener(long id, bool validarVigencia = false, NpgsqlTransaction? transaction = null);
		public Task<List<TipoContacto>> ObtenerTodos(bool filtrarVigentes = false, NpgsqlTransaction? transaction = null);
		public Task<TipoContacto> Crear(long id, string nombre, string? regexValidacion, bool vigencia, NpgsqlTransaction? transaction = null);
		public Task Actualizar(TipoContacto item, NpgsqlTransaction? transaction = null);
		public Task Eliminar(long id, NpgsqlTransaction? transaction = null);
	}
}
