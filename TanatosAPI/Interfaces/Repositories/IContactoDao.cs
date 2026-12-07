using Npgsql;
using TanatosAPI.Entities.Models;

namespace TanatosAPI.Interfaces.Repositories {
	public interface IContactoDao {
		public Task<List<Contacto>> Obtener(HashSet<long> ids, NpgsqlTransaction? transaction = null);
		public Task<List<Contacto>> ObtenerPorCliente(HashSet<long> idsClientes, NpgsqlTransaction? transaction = null);
		public Task<long> Insertar(Contacto item, NpgsqlTransaction? transaction = null);
		public Task Actualizar(Contacto item, NpgsqlTransaction? transaction = null);
	}
}
