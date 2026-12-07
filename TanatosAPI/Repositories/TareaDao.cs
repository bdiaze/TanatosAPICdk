using Npgsql;
using TanatosAPI.Entities.Models;
using TanatosAPI.Interfaces.Helpers;
using TanatosAPI.Interfaces.Repositories;

namespace TanatosAPI.Repositories {
    public class TareaDao(IDatabaseConnectionHelper connectionHelper) : ITareaDao {
        public async Task<List<Tarea>> Obtener(HashSet<long> ids, NpgsqlTransaction? transaction = null) {
            string query =
                "SELECT ID, ID_CLIENTE, DESCRIPCION, " +
                "FECHA_VENCIMIENTO, ESTADO, FECHA_COMPLETITUD, " +
                "FECHA_CREACION, FECHA_ELIMINACION, VIGENCIA " +
                "FROM TANATOS.TAREA " +
                "WHERE ID = ANY(@IDS)";

            bool disposeConnection = transaction?.Connection == null;
            NpgsqlConnection connection = transaction?.Connection ?? await connectionHelper.ObtenerConexion();

            try {
                await using NpgsqlCommand command = new(query, connection, transaction);
                command.Parameters.AddWithValue("IDS", ids.ToArray());

                await using NpgsqlDataReader reader = await command.ExecuteReaderAsync();

                List<Tarea> retorno = [];
                while (await reader.ReadAsync()) {
                    retorno.Add(new Tarea {
                        Id = reader.GetInt64(reader.GetOrdinal("ID")),
                        IdCliente = reader.GetInt64(reader.GetOrdinal("ID_CLIENTE")),
                        Descripcion = reader.GetString(reader.GetOrdinal("DESCRIPCION")),
                        FechaVencimiento = reader.GetDateTime(reader.GetOrdinal("FECHA_VENCIMIENTO")),
                        Estado = reader.GetInt16(reader.GetOrdinal("ESTADO")),
                        FechaCompletitud = await reader.IsDBNullAsync(reader.GetOrdinal("FECHA_COMPLETITUD")) ? null : reader.GetDateTime(reader.GetOrdinal("FECHA_COMPLETITUD")),
                        FechaCreacion = reader.GetDateTime(reader.GetOrdinal("FECHA_CREACION")),
                        FechaEliminacion = await reader.IsDBNullAsync(reader.GetOrdinal("FECHA_ELIMINACION")) ? null : reader.GetDateTime(reader.GetOrdinal("FECHA_ELIMINACION")),
                        Vigencia = reader.GetBoolean(reader.GetOrdinal("VIGENCIA"))
                    });
                }
                return retorno;
            } finally {
                if (disposeConnection && connection != null) {
                    await connection.DisposeAsync();
                }
            }
        }

        public async Task<List<Tarea>> ObtenerPorCliente(HashSet<long> idsClientes, NpgsqlTransaction? transaction = null) {
            string query =
                "SELECT ID, ID_CLIENTE, DESCRIPCION, " +
                "FECHA_VENCIMIENTO, ESTADO, FECHA_COMPLETITUD, " +
                "FECHA_CREACION, FECHA_ELIMINACION, VIGENCIA " +
                "FROM TANATOS.TAREA " +
                "WHERE ID_CLIENTE = ANY(@IDSCLIENTES)";

            bool disposeConnection = transaction?.Connection == null;
            NpgsqlConnection connection = transaction?.Connection ?? await connectionHelper.ObtenerConexion();

            try {
                await using NpgsqlCommand command = new(query, connection, transaction);
                command.Parameters.AddWithValue("IDSCLIENTES", idsClientes.ToArray());

                await using NpgsqlDataReader reader = await command.ExecuteReaderAsync();

                List<Tarea> retorno = [];
                while (await reader.ReadAsync()) {
                    retorno.Add(new Tarea {
                        Id = reader.GetInt64(reader.GetOrdinal("ID")),
                        IdCliente = reader.GetInt64(reader.GetOrdinal("ID_CLIENTE")),
                        Descripcion = reader.GetString(reader.GetOrdinal("DESCRIPCION")),
                        FechaVencimiento = reader.GetDateTime(reader.GetOrdinal("FECHA_VENCIMIENTO")),
                        Estado = reader.GetInt16(reader.GetOrdinal("ESTADO")),
                        FechaCompletitud = await reader.IsDBNullAsync(reader.GetOrdinal("FECHA_COMPLETITUD")) ? null : reader.GetDateTime(reader.GetOrdinal("FECHA_COMPLETITUD")),
                        FechaCreacion = reader.GetDateTime(reader.GetOrdinal("FECHA_CREACION")),
                        FechaEliminacion = await reader.IsDBNullAsync(reader.GetOrdinal("FECHA_ELIMINACION")) ? null : reader.GetDateTime(reader.GetOrdinal("FECHA_ELIMINACION")),
                        Vigencia = reader.GetBoolean(reader.GetOrdinal("VIGENCIA"))
                    });
                }
                return retorno;
            } finally {
                if (disposeConnection && connection != null) {
                    await connection.DisposeAsync();
                }
            }
        }

        public async Task<long> Insertar(Tarea item, NpgsqlTransaction? transaction = null) {
            string query =
                "INSERT INTO TANATOS.TAREA(ID_CLIENTE, DESCRIPCION, FECHA_VENCIMIENTO, ESTADO, FECHA_COMPLETITUD, FECHA_CREACION, FECHA_ELIMINACION, VIGENCIA) " +
                "VALUES (@IDCLIENTE, @DESCRIPCION, @FECHAVENCIMIENTO, @ESTADO, @FECHACOMPLETITUD, @FECHACREACION, @FECHAELIMINACION, @VIGENCIA) " +
                "RETURNING ID";

            bool disposeConnection = transaction?.Connection == null;
            NpgsqlConnection connection = transaction?.Connection ?? await connectionHelper.ObtenerConexion();

            try {
                await using NpgsqlCommand command = new(query, connection, transaction);
                command.Parameters.AddWithValue("IDCLIENTE", item.IdCliente);
                command.Parameters.AddWithValue("DESCRIPCION", item.Descripcion);
                command.Parameters.AddWithValue("FECHAVENCIMIENTO", item.FechaVencimiento);
                command.Parameters.AddWithValue("ESTADO", item.Estado);
                command.Parameters.AddWithValue("FECHACOMPLETITUD", (object?)item.FechaCompletitud ?? DBNull.Value);
                command.Parameters.AddWithValue("FECHACREACION", item.FechaCreacion);
                command.Parameters.AddWithValue("FECHAELIMINACION", (object?)item.FechaEliminacion ?? DBNull.Value);
                command.Parameters.AddWithValue("VIGENCIA", item.Vigencia);
                return Convert.ToInt64(await command.ExecuteScalarAsync());
            } finally {
                if (disposeConnection && connection != null) {
                    await connection.DisposeAsync();
                }
            }
        }

        public async Task Actualizar(Tarea item, NpgsqlTransaction? transaction = null) {
            string query =
                "UPDATE TANATOS.TAREA SET " +
                "ID_CLIENTE = @IDCLIENTE, DESCRIPCION = @DESCRIPCION, FECHA_VENCIMIENTO = @FECHAVENCIMIENTO, " +
                "ESTADO = @ESTADO, FECHA_COMPLETITUD = @FECHACOMPLETITUD, " +
                "FECHA_CREACION = @FECHACREACION, FECHA_ELIMINACION = @FECHAELIMINACION, VIGENCIA = @VIGENCIA " +
                "WHERE ID = @ID";

            bool disposeConnection = transaction?.Connection == null;
            NpgsqlConnection connection = transaction?.Connection ?? await connectionHelper.ObtenerConexion();

            try {
                await using NpgsqlCommand command = new(query, connection, transaction);
                command.Parameters.AddWithValue("IDCLIENTE", item.IdCliente);
                command.Parameters.AddWithValue("DESCRIPCION", item.Descripcion);
                command.Parameters.AddWithValue("FECHAVENCIMIENTO", item.FechaVencimiento);
                command.Parameters.AddWithValue("ESTADO", item.Estado);
                command.Parameters.AddWithValue("FECHACOMPLETITUD", (object?)item.FechaCompletitud ?? DBNull.Value);
                command.Parameters.AddWithValue("FECHACREACION", item.FechaCreacion);
                command.Parameters.AddWithValue("FECHAELIMINACION", (object?)item.FechaEliminacion ?? DBNull.Value);
                command.Parameters.AddWithValue("VIGENCIA", item.Vigencia);
                command.Parameters.AddWithValue("ID", item.Id);
                await command.ExecuteNonQueryAsync();
            } finally {
                if (disposeConnection && connection != null) {
                    await connection.DisposeAsync();
                }
            }
        }
    }
}
