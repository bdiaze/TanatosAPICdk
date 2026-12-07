using Npgsql;
using TanatosAPI.Entities.Models;

namespace TanatosAPI.Interfaces.Repositories {
	public interface IInteraccionDao {
		public Task<List<Interaccion>> Obtener(HashSet<long> ids, NpgsqlTransaction? transaction = null);
		public Task<List<Interaccion>> ObtenerPorCliente(HashSet<long> idsClientes, NpgsqlTransaction? transaction = null);
		public Task<long> Insertar(Interaccion item, NpgsqlTransaction? transaction = null);
		public Task Actualizar(Interaccion item, NpgsqlTransaction? transaction = null);
	}
}
