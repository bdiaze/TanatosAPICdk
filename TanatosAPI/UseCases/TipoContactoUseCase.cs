using System.Text.RegularExpressions;
using TanatosAPI.Business;
using TanatosAPI.Entities.Models;
using TanatosAPI.Exceptions;
using TanatosAPI.Interfaces.Business;

namespace TanatosAPI.UseCases {
	public class TipoContactoUseCase(ITipoContactoBcp tipoContactoBcp) {
		public async Task<List<TipoContacto>> ObtenerVigentes() {
			return await tipoContactoBcp.ObtenerTodos(filtrarVigentes: true);
		}

		public async Task<List<TipoContacto>> ObtenerTodos() {
			return await tipoContactoBcp.ObtenerTodos();
		}

		public async Task<TipoContacto> Crear(long id, string nombre, string? regexValidacion, bool vigencia) {
			nombre = nombre.Trim();
			if (string.IsNullOrWhiteSpace(nombre)) throw new ErrorValidacion(TipoErrorValidacion.ValorNoValido, "El nombre del tipo de contacto es obligatorio.");

			if (string.IsNullOrWhiteSpace(regexValidacion)) regexValidacion = null;
			if (regexValidacion != null) {
				try {
					_ = new Regex(regexValidacion, RegexOptions.NonBacktracking);
				} catch (ArgumentException) {
					throw new ErrorValidacion(TipoErrorValidacion.ValorNoValido, "El regex de validación es inválido.");
				}
			}

			TipoContacto? existente = await tipoContactoBcp.Obtener(id);
			if (existente != null) throw new ErrorValidacion(TipoErrorValidacion.YaExiste, "Ya existe un tipo de contacto con ese ID.");

			return await tipoContactoBcp.Crear(id, nombre, regexValidacion, vigencia);
		}

		public async Task<TipoContacto> Actualizar(long id, string nombre, string? regexValidacion, bool vigencia) {
			nombre = nombre.Trim();
			if (string.IsNullOrWhiteSpace(nombre)) throw new ErrorValidacion(TipoErrorValidacion.ValorNoValido, "El nombre del tipo de contacto es obligatorio.");

			if (string.IsNullOrWhiteSpace(regexValidacion)) regexValidacion = null;
			if (regexValidacion != null) {
				try {
					_ = new Regex(regexValidacion, RegexOptions.NonBacktracking);
				} catch (ArgumentException) {
					throw new ErrorValidacion(TipoErrorValidacion.ValorNoValido, "El regex de validación es inválido.");
				}
			}

			TipoContacto existente = await tipoContactoBcp.Obtener(id) ?? throw new ErrorValidacion(TipoErrorValidacion.NoExiste, "No existe un tipo de contacto con ese ID.");
			if (existente.Nombre != nombre || existente.RegexValidacion != regexValidacion || existente.Vigencia != vigencia) {
				existente.Nombre = nombre;
				existente.RegexValidacion = regexValidacion;
				existente.Vigencia = vigencia;
				await tipoContactoBcp.Actualizar(existente);
			}
			return existente;
		}

		public async Task Eliminar(long id) {
			TipoContacto? existente = await tipoContactoBcp.Obtener(id);
			if (existente != null) {
				await tipoContactoBcp.Eliminar(existente.Id);
			}
		}
	}
}
