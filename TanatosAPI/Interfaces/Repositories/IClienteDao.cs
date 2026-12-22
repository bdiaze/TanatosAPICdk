using Npgsql;
using TanatosAPI.Entities.Models;

namespace TanatosAPI.Interfaces.Repositories {
	public interface IClienteDao {
		public Task<List<Cliente>> Obtener(HashSet<long> ids, bool forUpdate = false, NpgsqlTransaction? transaction = null);
		public Task<List<Cliente>> ObtenerConPaginacion(string sub, long idNegocio, short tipoCliente, long? idClientePadre = null, bool? vigencia = true, long? primerId = null, int? cantidad = 50, string? busqueda = null, NpgsqlTransaction? transaction = null);
		public Task<long> Insertar(Cliente item, NpgsqlTransaction? transaction = null);
		public Task Actualizar(Cliente item, NpgsqlTransaction? transaction = null);
	}
}
