using Npgsql;
using TanatosAPI.Entities.Models;

namespace TanatosAPI.Interfaces.Repositories {
    public interface ITareaDao {
        public Task<List<Tarea>> Obtener(HashSet<long> ids, NpgsqlTransaction? transaction = null);
        public Task<List<Tarea>> ObtenerPorCliente(HashSet<long> idsClientes, NpgsqlTransaction? transaction = null);
        public Task<long> Insertar(Tarea item, NpgsqlTransaction? transaction = null);
        public Task Actualizar(Tarea item, NpgsqlTransaction? transaction = null);
    }
}
