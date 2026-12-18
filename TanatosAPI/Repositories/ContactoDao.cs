using Npgsql;
using NpgsqlTypes;
using TanatosAPI.Entities.Models;
using TanatosAPI.Interfaces.Helpers;
using TanatosAPI.Interfaces.Repositories;

namespace TanatosAPI.Repositories {
	public class ContactoDao(IDatabaseConnectionHelper connectionHelper) : IContactoDao {
		public async Task<List<Contacto>> Obtener(HashSet<long> ids, NpgsqlTransaction? transaction = null) {
			string query =
				"SELECT ID, ID_CLIENTE, ID_TIPO_CONTACTO, VALOR, PRINCIPAL, " +
				"FECHA_CREACION, FECHA_ELIMINACION, VIGENCIA " +
				"FROM TANATOS.CONTACTO " +
				"WHERE ID = ANY(@IDS)";

			bool disposeConnection = transaction?.Connection == null;
			NpgsqlConnection connection = transaction?.Connection ?? await connectionHelper.ObtenerConexion();

			try {
				await using NpgsqlCommand command = new(query, connection, transaction);
				command.Parameters.AddWithValue("IDS", ids.ToArray());

				await using NpgsqlDataReader reader = await command.ExecuteReaderAsync();

				List<Contacto> retorno = [];
				while (await reader.ReadAsync()) {
					retorno.Add(new Contacto {
						Id = reader.GetInt64(reader.GetOrdinal("ID")),
						IdCliente = reader.GetInt64(reader.GetOrdinal("ID_CLIENTE")),
						IdTipoContacto = reader.GetInt64(reader.GetOrdinal("ID_TIPO_CONTACTO")),
						Valor = reader.GetString(reader.GetOrdinal("VALOR")),
						Principal = reader.GetBoolean(reader.GetOrdinal("PRINCIPAL")),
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

		public async Task<List<Contacto>> ObtenerPorCliente(HashSet<long> idsClientes, NpgsqlTransaction? transaction = null) {
			string query =
				"SELECT ID, ID_CLIENTE, ID_TIPO_CONTACTO, VALOR, PRINCIPAL, " +
				"FECHA_CREACION, FECHA_ELIMINACION, VIGENCIA " +
				"FROM TANATOS.CONTACTO " +
				"WHERE ID_CLIENTE = ANY(@IDSCLIENTES)";

			bool disposeConnection = transaction?.Connection == null;
			NpgsqlConnection connection = transaction?.Connection ?? await connectionHelper.ObtenerConexion();

			try {
				await using NpgsqlCommand command = new(query, connection, transaction);
				command.Parameters.AddWithValue("IDSCLIENTES", idsClientes.ToArray());

				await using NpgsqlDataReader reader = await command.ExecuteReaderAsync();

				List<Contacto> retorno = [];
				while (await reader.ReadAsync()) {
					retorno.Add(new Contacto {
						Id = reader.GetInt64(reader.GetOrdinal("ID")),
						IdCliente = reader.GetInt64(reader.GetOrdinal("ID_CLIENTE")),
						IdTipoContacto = reader.GetInt64(reader.GetOrdinal("ID_TIPO_CONTACTO")),
						Valor = reader.GetString(reader.GetOrdinal("VALOR")),
						Principal = reader.GetBoolean(reader.GetOrdinal("PRINCIPAL")),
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

		public async Task<long> Insertar(Contacto item, NpgsqlTransaction? transaction = null) {
			string query =
				"INSERT INTO TANATOS.CONTACTO(ID_CLIENTE, ID_TIPO_CONTACTO, VALOR, PRINCIPAL, FECHA_CREACION, FECHA_ELIMINACION, VIGENCIA) " +
				"VALUES (@IDCLIENTE, @IDTIPOCONTACTO, @VALOR, @PRINCIPAL, @FECHACREACION, @FECHAELIMINACION, @VIGENCIA) " +
				"RETURNING ID";

			bool disposeConnection = transaction?.Connection == null;
			NpgsqlConnection connection = transaction?.Connection ?? await connectionHelper.ObtenerConexion();

			try {
				await using NpgsqlCommand command = new(query, connection, transaction);
				command.Parameters.AddWithValue("IDCLIENTE", item.IdCliente);
				command.Parameters.AddWithValue("IDTIPOCONTACTO", item.IdTipoContacto);
				command.Parameters.AddWithValue("VALOR", item.Valor);
				command.Parameters.AddWithValue("PRINCIPAL", item.Principal);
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

		public async Task Actualizar(Contacto item, NpgsqlTransaction? transaction = null) {
			string query =
				"UPDATE TANATOS.CONTACTO SET " +
				"ID_CLIENTE = @IDCLIENTE, ID_TIPO_CONTACTO = @IDTIPOCONTACTO, VALOR = @VALOR, PRINCIPAL = @PRINCIPAL, " +
				"FECHA_CREACION = @FECHACREACION, FECHA_ELIMINACION = @FECHAELIMINACION, VIGENCIA = @VIGENCIA " +
				"WHERE ID = @ID";

			bool disposeConnection = transaction?.Connection == null;
			NpgsqlConnection connection = transaction?.Connection ?? await connectionHelper.ObtenerConexion();

			try {
				await using NpgsqlCommand command = new(query, connection, transaction);
				command.Parameters.AddWithValue("IDCLIENTE", item.IdCliente);
				command.Parameters.AddWithValue("IDTIPOCONTACTO", item.IdTipoContacto);
				command.Parameters.AddWithValue("VALOR", item.Valor);
				command.Parameters.AddWithValue("PRINCIPAL", item.Principal);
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
