using TanatosAPI.Business;
using TanatosAPI.Entities.Models;
using TanatosAPI.Exceptions;
using TanatosAPI.Interfaces.Business;
using TanatosAPI.Interfaces.Helpers;

namespace TanatosAPI.UseCases {
    public class TareaUseCase(IDatabaseConnectionHelper connectionHelper, IDateTimeProvider dateTimeProvider, IClienteBcp clienteBcp, INegocioBcp negocioBcp, ITareaBcp tareaBcp) {
        public async Task<List<Tarea>> ObtenerPorCliente(string sub, long idNegocio, long idCliente) {
            // Se valida que el negocio pertenezca al usuario y este vigente...
            _ = await negocioBcp.Obtener(idNegocio, validarVigencia: true, validarSub: sub);

            // Se valida que el cliente pertenezca al usuario y este vigente...
            _ = await clienteBcp.Obtener(idCliente, validarVigencia: true, validarSub: sub, validarIdNegocio: idNegocio);

            List<Tarea> tareas = await tareaBcp.ObtenerPorCliente([idCliente], filtrarVigente: true);

            return tareas;
        }

        public async Task<Tarea> Crear(string sub, long idNegocio, long idCliente, string descripcion, DateTime fechaVencimiento, IDatabaseTransaction? transaction = null) {
            bool ownsTransaction = transaction == null;
            IDatabaseConnection? connection = null;
            try {
                if (ownsTransaction) {
                    connection = await connectionHelper.ObtenerConexionWrapper();
                    transaction = await connection.BeginTransactionAsync();
                }

                descripcion = descripcion.Trim();

                // Se valida que el negocio pertenezca al usuario y este vigente...
                _ = await negocioBcp.Obtener(idNegocio, validarVigencia: true, validarSub: sub, transaction: transaction!.NpgsqlTransaction());

                // Se valida que el cliente pertenezca al usuario y este vigente...
                _ = await clienteBcp.Obtener(idCliente, validarVigencia: true, validarSub: sub, validarIdNegocio: idNegocio, transaction: transaction!.NpgsqlTransaction());

                // Se valida que la fecha de vencimiento sea futura...
                if (fechaVencimiento <= dateTimeProvider.UtcNow) {
                    throw new ErrorValidacion(TipoErrorValidacion.ValorNoValido, "La fecha de vencimiento debe ser futura.");
                }

                Tarea nuevo = await tareaBcp.Crear(idCliente, descripcion, fechaVencimiento, estado: 0 /* Pendiente */, fechaCompletitud: null, transaction!.NpgsqlTransaction());

                if (ownsTransaction) {
                    await transaction!.CommitAsync();
                }

                return nuevo;
            } catch {
                if (ownsTransaction && transaction != null) {
                    await transaction.RollbackAsync();
                }
                throw;
            } finally {
                if (ownsTransaction) {
                    if (transaction != null) await transaction.DisposeAsync();
                    if (connection != null) await connection.DisposeAsync();
                }
            }
        }
    }
}
