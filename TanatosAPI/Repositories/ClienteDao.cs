using Microsoft.AspNetCore.SignalR;
using Npgsql;
using NpgsqlTypes;
using TanatosAPI.Entities.Models;
using TanatosAPI.Interfaces.Helpers;
using TanatosAPI.Interfaces.Repositories;

namespace TanatosAPI.Repositories {
	public class ClienteDao(IDatabaseConnectionHelper connectionHelper) : IClienteDao {
		public async Task<List<Cliente>> Obtener(HashSet<long> ids, bool forUpdate = false, NpgsqlTransaction? transaction = null) {
			string query =
				"SELECT ID, SUB, ID_NEGOCIO, TIPO_PERSONA, " +
				"TIPO_CLIENTE, RUT, NOMBRE, ID_CLIENTE_PADRE, OBSERVACION, ULTIMA_INTERACCION, " +
				"FECHA_CREACION, FECHA_ELIMINACION, VIGENCIA " +
				"FROM TANATOS.CLIENTE " +
				"WHERE ID = ANY(@IDS)";
			if (forUpdate) query += " FOR UPDATE";

			bool disposeConnection = transaction?.Connection == null;
			NpgsqlConnection connection = transaction?.Connection ?? await connectionHelper.ObtenerConexion();

			try {
				await using NpgsqlCommand command = new(query, connection, transaction);
				command.Parameters.AddWithValue("IDS", ids.ToArray());

				await using NpgsqlDataReader reader = await command.ExecuteReaderAsync();

				List<Cliente> retorno = [];
				while (await reader.ReadAsync()) {
					retorno.Add(new Cliente {
						Id = reader.GetInt64(reader.GetOrdinal("ID")),
						Sub = reader.GetString(reader.GetOrdinal("SUB")),
						IdNegocio = reader.GetInt64(reader.GetOrdinal("ID_NEGOCIO")),
						TipoPersona = reader.GetInt16(reader.GetOrdinal("TIPO_PERSONA")),
						TipoCliente = reader.GetInt16(reader.GetOrdinal("TIPO_CLIENTE")),
						Rut = await reader.IsDBNullAsync(reader.GetOrdinal("RUT")) ? null : reader.GetString(reader.GetOrdinal("RUT")),
						Nombre = reader.GetString(reader.GetOrdinal("NOMBRE")),
						IdClientePadre = await reader.IsDBNullAsync(reader.GetOrdinal("ID_CLIENTE_PADRE")) ? null : reader.GetInt64(reader.GetOrdinal("ID_CLIENTE_PADRE")),
						Observacion = await reader.IsDBNullAsync(reader.GetOrdinal("OBSERVACION")) ? null : reader.GetString(reader.GetOrdinal("OBSERVACION")),
						UltimaInteraccion = await reader.IsDBNullAsync(reader.GetOrdinal("ULTIMA_INTERACCION")) ? null : reader.GetDateTime(reader.GetOrdinal("ULTIMA_INTERACCION")),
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

		public async Task<List<Cliente>> ObtenerConPaginacion(string sub, long idNegocio, short tipoCliente, long? idClientePadre = null, bool? vigencia = true, long? primerId = null, int? cantidad = 50, string? busqueda = null, NpgsqlTransaction? transaction = null) {
			string query =
				"SELECT ID, SUB, ID_NEGOCIO, TIPO_PERSONA, " +
				"TIPO_CLIENTE, RUT, NOMBRE, ID_CLIENTE_PADRE, OBSERVACION, ULTIMA_INTERACCION, " +
				"FECHA_CREACION, FECHA_ELIMINACION, VIGENCIA " +
				"FROM TANATOS.CLIENTE " +
				"WHERE SUB = @SUB AND " +
				"ID_NEGOCIO = @IDNEGOCIO AND " +
				"TIPO_CLIENTE = @TIPOCLIENTE AND " +
				"ID_CLIENTE_PADRE IS NOT DISTINCT FROM @IDCLIENTEPADRE AND " +
				"(VIGENCIA = @VIGENCIA OR @VIGENCIA IS NULL) AND " +
				"(" +
					"@BUSQUEDA IS NULL OR " +
					"COALESCE(RUT, '') ILIKE '%' || REPLACE(REPLACE(@BUSQUEDA, '.', ''), '-', '') || '%' OR " +
					"(" +
						"SELECT BOOL_AND(" +
							"UNACCENT(COALESCE(NOMBRE, '')) ILIKE '%' || P.PALABRA || '%' OR " +
							"UNACCENT(COALESCE(OBSERVACION, '')) ILIKE '%' || P.PALABRA || '%'" +
						") " +
						"FROM UNNEST(REGEXP_SPLIT_TO_ARRAY(UNACCENT(TRIM(@BUSQUEDA)), '\\s+')) AS P(PALABRA)" +
					")" +
				") ";

			if (primerId != null)
				query += "AND ID >= @PRIMERID ";

			query += "ORDER BY ID ";

			if (cantidad != null)
				query += "LIMIT @CANTIDAD";

			bool disposeConnection = transaction?.Connection == null;
			NpgsqlConnection connection = transaction?.Connection ?? await connectionHelper.ObtenerConexion();

			try {
				await using NpgsqlCommand command = new(query, connection, transaction);
				command.Parameters.AddWithValue("SUB", NpgsqlDbType.Text, sub);
				command.Parameters.AddWithValue("IDNEGOCIO", NpgsqlDbType.Bigint, idNegocio);
				command.Parameters.AddWithValue("TIPOCLIENTE", NpgsqlDbType.Smallint, tipoCliente);
				command.Parameters.AddWithValue("IDCLIENTEPADRE", NpgsqlDbType.Bigint, (object?)idClientePadre ?? DBNull.Value);
				command.Parameters.AddWithValue("VIGENCIA", NpgsqlDbType.Boolean, (object?)vigencia ?? DBNull.Value);
				command.Parameters.AddWithValue("BUSQUEDA", NpgsqlDbType.Text, (object?)busqueda ?? DBNull.Value);
				if (primerId != null) {
					command.Parameters.AddWithValue("PRIMERID", NpgsqlDbType.Bigint, primerId.Value);
				}
				if (cantidad != null)
					command.Parameters.AddWithValue("CANTIDAD", NpgsqlDbType.Integer, cantidad);

				await using NpgsqlDataReader reader = await command.ExecuteReaderAsync();

				List<Cliente> retorno = [];
				while (await reader.ReadAsync()) {
					retorno.Add(new Cliente {
						Id = reader.GetInt64(reader.GetOrdinal("ID")),
						Sub = reader.GetString(reader.GetOrdinal("SUB")),
						IdNegocio = reader.GetInt64(reader.GetOrdinal("ID_NEGOCIO")),
						TipoPersona = reader.GetInt16(reader.GetOrdinal("TIPO_PERSONA")),
						TipoCliente = reader.GetInt16(reader.GetOrdinal("TIPO_CLIENTE")),
						Rut = await reader.IsDBNullAsync(reader.GetOrdinal("RUT")) ? null : reader.GetString(reader.GetOrdinal("RUT")),
						Nombre = reader.GetString(reader.GetOrdinal("NOMBRE")),
						IdClientePadre = await reader.IsDBNullAsync(reader.GetOrdinal("ID_CLIENTE_PADRE")) ? null : reader.GetInt64(reader.GetOrdinal("ID_CLIENTE_PADRE")),
						Observacion = await reader.IsDBNullAsync(reader.GetOrdinal("OBSERVACION")) ? null : reader.GetString(reader.GetOrdinal("OBSERVACION")),
						UltimaInteraccion = await reader.IsDBNullAsync(reader.GetOrdinal("ULTIMA_INTERACCION")) ? null : reader.GetDateTime(reader.GetOrdinal("ULTIMA_INTERACCION")),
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

		public async Task<long> Insertar(Cliente item, NpgsqlTransaction? transaction = null) {
			string query =
				"INSERT INTO TANATOS.CLIENTE(SUB, ID_NEGOCIO, TIPO_PERSONA, TIPO_CLIENTE, RUT, NOMBRE, ID_CLIENTE_PADRE, OBSERVACION, ULTIMA_INTERACCION, FECHA_CREACION, FECHA_ELIMINACION, VIGENCIA) " +
				"VALUES (@SUB, @IDNEGOCIO, @TIPOPERSONA, @TIPOCLIENTE, @RUT, @NOMBRE, @IDCLIENTEPADRE, @OBSERVACION, @ULTIMAINTERACCION, @FECHACREACION, @FECHAELIMINACION, @VIGENCIA) " +
				"RETURNING ID";

			bool disposeConnection = transaction?.Connection == null;
			NpgsqlConnection connection = transaction?.Connection ?? await connectionHelper.ObtenerConexion();

			try {
				await using NpgsqlCommand command = new(query, connection, transaction);
				command.Parameters.AddWithValue("SUB", item.Sub);
				command.Parameters.AddWithValue("IDNEGOCIO", item.IdNegocio);
				command.Parameters.AddWithValue("TIPOPERSONA", item.TipoPersona);
				command.Parameters.AddWithValue("TIPOCLIENTE", item.TipoCliente);
				command.Parameters.AddWithValue("RUT", (object?)item.Rut ?? DBNull.Value);
				command.Parameters.AddWithValue("NOMBRE", item.Nombre);
				command.Parameters.AddWithValue("IDCLIENTEPADRE", (object?)item.IdClientePadre ?? DBNull.Value);
				command.Parameters.AddWithValue("OBSERVACION", (object?)item.Observacion ?? DBNull.Value);
				command.Parameters.AddWithValue("ULTIMAINTERACCION", (object?)item.UltimaInteraccion ?? DBNull.Value);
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

		public async Task Actualizar(Cliente item, NpgsqlTransaction? transaction = null) {
			string query =
				"UPDATE TANATOS.CLIENTE SET " +
				"SUB = @SUB, ID_NEGOCIO = @IDNEGOCIO, TIPO_PERSONA = @TIPOPERSONA, TIPO_CLIENTE = @TIPOCLIENTE, " +
				"RUT = @RUT, NOMBRE = @NOMBRE, ID_CLIENTE_PADRE = @IDCLIENTEPADRE, OBSERVACION = @OBSERVACION, ULTIMA_INTERACCION = @ULTIMAINTERACCION, " +
				"FECHA_CREACION = @FECHACREACION, FECHA_ELIMINACION = @FECHAELIMINACION, VIGENCIA = @VIGENCIA " +
				"WHERE ID = @ID";

			bool disposeConnection = transaction?.Connection == null;
			NpgsqlConnection connection = transaction?.Connection ?? await connectionHelper.ObtenerConexion();

			try {
				await using NpgsqlCommand command = new(query, connection, transaction);
				command.Parameters.AddWithValue("SUB", item.Sub);
				command.Parameters.AddWithValue("IDNEGOCIO", item.IdNegocio);
				command.Parameters.AddWithValue("TIPOPERSONA", item.TipoPersona);
				command.Parameters.AddWithValue("TIPOCLIENTE", item.TipoCliente);
				command.Parameters.AddWithValue("RUT", (object?)item.Rut ?? DBNull.Value);
				command.Parameters.AddWithValue("NOMBRE", item.Nombre);
				command.Parameters.AddWithValue("IDCLIENTEPADRE", (object?)item.IdClientePadre ?? DBNull.Value);
				command.Parameters.AddWithValue("OBSERVACION", (object?)item.Observacion ?? DBNull.Value);
				command.Parameters.AddWithValue("ULTIMAINTERACCION", (object?)item.UltimaInteraccion ?? DBNull.Value);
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
