using Npgsql;
using System.Text.RegularExpressions;
using TanatosAPI.Entities.Models;
using TanatosAPI.Exceptions;
using TanatosAPI.Interfaces.Business;
using TanatosAPI.Interfaces.Repositories;
using TanatosAPI.Repositories;

namespace TanatosAPI.Business {
	public class TipoContactoBcp(ITipoContactoDao tipoContactoDao): ITipoContactoBcp {
		public bool EstaVigente(TipoContacto? item) {
			return item != null && item.Vigencia;
		}

		public List<TipoContacto> FiltrarVigentes(List<TipoContacto> items) {
			return [.. items.Where(c => EstaVigente(c))];
		}

		public bool RegexInvalido(TipoContacto item, string valor) {
			return !string.IsNullOrWhiteSpace(item.RegexValidacion) && !Regex.IsMatch(valor, item.RegexValidacion, RegexOptions.NonBacktracking);
		}

		public async Task<TipoContacto?> Obtener(long id, bool validarVigencia = false, NpgsqlTransaction? transaction = null) {
			TipoContacto? item = await tipoContactoDao.Obtener(id, transaction);
			if (validarVigencia && !EstaVigente(item)) throw new ErrorValidacion(TipoErrorValidacion.NoVigente, "El tipo de contacto no existe o no está vigente", "El tipo de contacto es inválido.");
			return item;
		}

		public async Task<List<TipoContacto>> ObtenerTodos(bool filtrarVigentes = false, NpgsqlTransaction? transaction = null) {
			List<TipoContacto> items = await tipoContactoDao.ObtenerTodos(transaction);
			if (filtrarVigentes) items = FiltrarVigentes(items);
			return items;
		}

		public async Task<TipoContacto> Crear(long id, string nombre, string? regexValidacion, bool vigencia, NpgsqlTransaction? transaction = null) {
			TipoContacto nuevo = new() {
				Id = id,
				Nombre = nombre,
				RegexValidacion = regexValidacion,
				Vigencia = vigencia
			};
			await tipoContactoDao.Insertar(nuevo, transaction);
			return nuevo;
		}

		public async Task Actualizar(TipoContacto item, NpgsqlTransaction? transaction = null) {
			await tipoContactoDao.Actualizar(item, transaction);
		}

		public async Task Eliminar(long id, NpgsqlTransaction? transaction = null) {
			await tipoContactoDao.Eliminar(id, transaction);
		}
	}
}
