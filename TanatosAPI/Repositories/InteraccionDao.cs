using Npgsql;
using TanatosAPI.Entities.Models;
using TanatosAPI.Interfaces.Helpers;
using TanatosAPI.Interfaces.Repositories;

namespace TanatosAPI.Repositories {
	public class InteraccionDao(IDatabaseConnectionHelper connectionHelper) : IInteraccionDao {
		public async Task<List<Interaccion>> Obtener(HashSet<long> ids, NpgsqlTransaction? transaction = null) {
			string query =
				"SELECT ID, ID_CLIENTE, ID_CLIENTE_RELACIONADO, ID_CONTACTO_RELACIONADO, " +
				"ID_TIPO_INTERACCION, FECHA_INTERACCION, DETALLE, " +
				"FECHA_CREACION, FECHA_ELIMINACION, VIGENCIA " +
				"FROM TANATOS.INTERACCION " +
				"WHERE ID = ANY(@IDS)";

			bool disposeConnection = transaction?.Connection == null;
			NpgsqlConnection connection = transaction?.Connection ?? await connectionHelper.ObtenerConexion();

			try {
				await using NpgsqlCommand command = new(query, connection, transaction);
				command.Parameters.AddWithValue("IDS", ids.ToArray());

				await using NpgsqlDataReader reader = await command.ExecuteReaderAsync();

				List<Interaccion> retorno = [];
				while (await reader.ReadAsync()) {
					retorno.Add(new Interaccion {
						Id = reader.GetInt64(reader.GetOrdinal("ID")),
						IdCliente = reader.GetInt64(reader.GetOrdinal("ID_CLIENTE")),
						IdClienteRelacionado = await reader.IsDBNullAsync(reader.GetOrdinal("ID_CLIENTE_RELACIONADO")) ? null : reader.GetInt64(reader.GetOrdinal("ID_CLIENTE_RELACIONADO")),
						IdContactoRelacionado = await reader.IsDBNullAsync(reader.GetOrdinal("ID_CONTACTO_RELACIONADO")) ? null : reader.GetInt64(reader.GetOrdinal("ID_CONTACTO_RELACIONADO")),
						IdTipoInteraccion = reader.GetInt64(reader.GetOrdinal("ID_TIPO_INTERACCION")),
						FechaInteraccion = reader.GetDateTime(reader.GetOrdinal("FECHA_INTERACCION")),
						Detalle = reader.GetString(reader.GetOrdinal("DETALLE")),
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

		public async Task<List<Interaccion>> ObtenerPorCliente(HashSet<long> idsClientes, NpgsqlTransaction? transaction = null) {
			string query =
				"SELECT ID, ID_CLIENTE, ID_CLIENTE_RELACIONADO, ID_CONTACTO_RELACIONADO, " +
				"ID_TIPO_INTERACCION, FECHA_INTERACCION, DETALLE, " +
				"FECHA_CREACION, FECHA_ELIMINACION, VIGENCIA " +
				"FROM TANATOS.INTERACCION " +
				"WHERE ID_CLIENTE = ANY(@IDSCLIENTES)";

			bool disposeConnection = transaction?.Connection == null;
			NpgsqlConnection connection = transaction?.Connection ?? await connectionHelper.ObtenerConexion();

			try {
				await using NpgsqlCommand command = new(query, connection, transaction);
				command.Parameters.AddWithValue("IDSCLIENTES", idsClientes.ToArray());

				await using NpgsqlDataReader reader = await command.ExecuteReaderAsync();

				List<Interaccion> retorno = [];
				while (await reader.ReadAsync()) {
					retorno.Add(new Interaccion {
						Id = reader.GetInt64(reader.GetOrdinal("ID")),
						IdCliente = reader.GetInt64(reader.GetOrdinal("ID_CLIENTE")),
						IdClienteRelacionado = await reader.IsDBNullAsync(reader.GetOrdinal("ID_CLIENTE_RELACIONADO")) ? null : reader.GetInt64(reader.GetOrdinal("ID_CLIENTE_RELACIONADO")),
						IdContactoRelacionado = await reader.IsDBNullAsync(reader.GetOrdinal("ID_CONTACTO_RELACIONADO")) ? null : reader.GetInt64(reader.GetOrdinal("ID_CONTACTO_RELACIONADO")),
						IdTipoInteraccion = reader.GetInt64(reader.GetOrdinal("ID_TIPO_INTERACCION")),
						FechaInteraccion = reader.GetDateTime(reader.GetOrdinal("FECHA_INTERACCION")),
						Detalle = reader.GetString(reader.GetOrdinal("DETALLE")),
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

		public async Task<long> Insertar(Interaccion item, NpgsqlTransaction? transaction = null) {
			string query =
				"INSERT INTO TANATOS.INTERACCION(ID_CLIENTE, ID_CLIENTE_RELACIONADO, ID_CONTACTO_RELACIONADO, ID_TIPO_INTERACCION, FECHA_INTERACCION, DETALLE, FECHA_CREACION, FECHA_ELIMINACION, VIGENCIA) " +
				"VALUES (@IDCLIENTE, @IDCLIENTERELACIONADO, @IDCONTACTORELACIONADO, @IDTIPOINTERACCION, @FECHAINTERACCION, @DETALLE, @FECHACREACION, @FECHAELIMINACION, @VIGENCIA) " +
				"RETURNING ID";

			bool disposeConnection = transaction?.Connection == null;
			NpgsqlConnection connection = transaction?.Connection ?? await connectionHelper.ObtenerConexion();

			try {
				await using NpgsqlCommand command = new(query, connection, transaction);
				command.Parameters.AddWithValue("IDCLIENTE", item.IdCliente);
				command.Parameters.AddWithValue("IDCLIENTERELACIONADO", (object?)item.IdClienteRelacionado ?? DBNull.Value);
				command.Parameters.AddWithValue("IDCONTACTORELACIONADO", (object?)item.IdContactoRelacionado ?? DBNull.Value);
				command.Parameters.AddWithValue("IDTIPOINTERACCION", item.IdTipoInteraccion);
				command.Parameters.AddWithValue("FECHAINTERACCION", item.FechaInteraccion);
				command.Parameters.AddWithValue("DETALLE", item.Detalle);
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

		public async Task Actualizar(Interaccion item, NpgsqlTransaction? transaction = null) {
			string query =
				"UPDATE TANATOS.INTERACCION SET " +
				"ID_CLIENTE = @IDCLIENTE, ID_CLIENTE_RELACIONADO = @IDCLIENTERELACIONADO, ID_CONTACTO_RELACIONADO = @IDCONTACTORELACIONADO, " +
				"ID_TIPO_INTERACCION = @IDTIPOINTERACCION, FECHA_INTERACCION = @FECHAINTERACCION, DETALLE = @DETALLE, " +
				"FECHA_CREACION = @FECHACREACION, FECHA_ELIMINACION = @FECHAELIMINACION, VIGENCIA = @VIGENCIA " +
				"WHERE ID = @ID";

			bool disposeConnection = transaction?.Connection == null;
			NpgsqlConnection connection = transaction?.Connection ?? await connectionHelper.ObtenerConexion();

			try {
				await using NpgsqlCommand command = new(query, connection, transaction);
				command.Parameters.AddWithValue("IDCLIENTE", item.IdCliente);
				command.Parameters.AddWithValue("IDCLIENTERELACIONADO", (object?)item.IdClienteRelacionado ?? DBNull.Value);
				command.Parameters.AddWithValue("IDCONTACTORELACIONADO", (object?)item.IdContactoRelacionado ?? DBNull.Value);
				command.Parameters.AddWithValue("IDTIPOINTERACCION", item.IdTipoInteraccion);
				command.Parameters.AddWithValue("FECHAINTERACCION", item.FechaInteraccion);
				command.Parameters.AddWithValue("DETALLE", item.Detalle);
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
