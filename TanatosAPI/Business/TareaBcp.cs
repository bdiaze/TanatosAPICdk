using Npgsql;
using TanatosAPI.Entities.Models;
using TanatosAPI.Exceptions;
using TanatosAPI.Helpers;
using TanatosAPI.Interfaces.Business;
using TanatosAPI.Interfaces.Helpers;
using TanatosAPI.Interfaces.Repositories;
using TanatosAPI.Repositories;

namespace TanatosAPI.Business {
    public class TareaBcp(IDateTimeProvider dateTimeProvider, ITareaDao tareaDao) : ITareaBcp {
        public bool EstaVigente(Tarea? item) {
            return item != null && item.Vigencia;
        }

        public bool EstaCompletada(Tarea item) {
            return item.Estado == 1 /* Completada */;
        }

        public bool PerteneceCliente(Tarea item, long idCliente) {
            return item.IdCliente == idCliente;
        }

        public List<Tarea> FiltrarVigentes(List<Tarea> items) {
            return [.. items.Where(c => EstaVigente(c))];
        }

        public async Task<Tarea?> Obtener(long id, bool filtrarVigente = false, bool validarVigencia = false, long? validarIdCliente = null, NpgsqlTransaction? transaction = null) {
            Tarea? item = (await tareaDao.Obtener([id], transaction)).FirstOrDefault();
            if (validarVigencia && !EstaVigente(item)) throw new ErrorValidacion(TipoErrorValidacion.NoVigente, "La tarea no existe o no está vigente", "La tarea es inválida.");
            if (item != null) {
                if (validarIdCliente != null && !PerteneceCliente(item, validarIdCliente.Value)) throw new ErrorValidacion(TipoErrorValidacion.NoPertenece, "La tarea no pertenece al cliente", "La tarea es inválida.");
            }

            // Se aplican los filtros...
            if (filtrarVigente && !EstaVigente(item)) return null;
            return item;
        }

        public async Task<List<Tarea>> ObtenerPorCliente(HashSet<long> idsClientes, bool filtrarVigente = false, NpgsqlTransaction? transaction = null) {
            List<Tarea> items = await tareaDao.ObtenerPorCliente(idsClientes, transaction);
            if (filtrarVigente) items = FiltrarVigentes(items);
            return items;
        }

        public async Task<Tarea> Crear(long idCliente, string descripcion, DateTime fechaVencimiento, short estado, DateTime? fechaCompletitud, NpgsqlTransaction? transaction = null) {
            Tarea nuevo = new() {
                Id = 0,
                IdCliente = idCliente,
                Descripcion = descripcion,
                FechaVencimiento = fechaVencimiento,
                Estado = estado,
                FechaCompletitud = fechaCompletitud,
                FechaCreacion = dateTimeProvider.UtcNow,
                FechaEliminacion = null,
                Vigencia = true
            };
            nuevo.Id = await tareaDao.Insertar(nuevo, transaction);
            return nuevo;
        }

        public async Task Actualizar(Tarea item, NpgsqlTransaction? transaction = null) {
            await tareaDao.Actualizar(item, transaction);
        }

        public async Task Completar(Tarea item, NpgsqlTransaction? transaction = null) {
            if (!EstaCompletada(item)) {
                item.FechaCompletitud = dateTimeProvider.UtcNow;
                item.Estado = 1; // Completada
                await tareaDao.Actualizar(item, transaction);

            }
        }

        public async Task Eliminar(Tarea item, NpgsqlTransaction? transaction = null) {
            if (EstaVigente(item)) {
                item.FechaEliminacion = dateTimeProvider.UtcNow;
                item.Vigencia = false;
                await tareaDao.Actualizar(item, transaction);
            }
        }
    }
}
