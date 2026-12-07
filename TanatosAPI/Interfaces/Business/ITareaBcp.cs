using Npgsql;
using TanatosAPI.Entities.Models;

namespace TanatosAPI.Interfaces.Business {
    public interface ITareaBcp {
        public bool EstaVigente(Tarea? item);
        public bool EstaCompletada(Tarea item);
        public bool PerteneceCliente(Tarea item, long idCliente);
        public List<Tarea> FiltrarVigentes(List<Tarea> items);
        public Task<Tarea?> Obtener(long id, bool filtrarVigente = false, bool validarVigencia = false, long? validarIdCliente = null, NpgsqlTransaction? transaction = null);
        public Task<List<Tarea>> ObtenerPorCliente(HashSet<long> idsClientes, bool filtrarVigente = false, NpgsqlTransaction? transaction = null);
        public Task<Tarea> Crear(long idCliente, string descripcion, DateTime fechaVencimiento, short estado, DateTime? fechaCompletitud, NpgsqlTransaction? transaction = null);
        public Task Actualizar(Tarea item, NpgsqlTransaction? transaction = null);
        public Task Completar(Tarea item, NpgsqlTransaction? transaction = null);
        public Task Eliminar(Tarea item, NpgsqlTransaction? transaction = null);
    }
}
