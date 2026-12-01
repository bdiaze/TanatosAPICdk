using TanatosAPI.Business;
using TanatosAPI.Entities.Models;
using TanatosAPI.Exceptions;
using TanatosAPI.Interfaces.Business;

namespace TanatosAPI.UseCases {
	public class TipoInteraccionUseCase(ITipoInteraccionBcp tipoInteraccionBcp) {
		public async Task<List<TipoInteraccion>> ObtenerVigentes() {
			return await tipoInteraccionBcp.ObtenerTodos(filtrarVigentes: true);
		}

		public async Task<List<TipoInteraccion>> ObtenerTodos() {
			return await tipoInteraccionBcp.ObtenerTodos();
		}

		public async Task<TipoInteraccion> Crear(long id, string nombre, bool vigencia) {
			nombre = nombre.Trim();
			if (string.IsNullOrWhiteSpace(nombre)) throw new ErrorValidacion(TipoErrorValidacion.ValorNoValido, "El nombre del tipo de interacción es obligatorio.");

			TipoInteraccion? existente = await tipoInteraccionBcp.Obtener(id);
			if (existente != null) throw new ErrorValidacion(TipoErrorValidacion.YaExiste, "Ya existe un tipo de interacción con ese ID.");

			return await tipoInteraccionBcp.Crear(id, nombre, vigencia);
		}

		public async Task<TipoInteraccion> Actualizar(long id, string nombre, bool vigencia) {
			nombre = nombre.Trim();
			if (string.IsNullOrWhiteSpace(nombre)) throw new ErrorValidacion(TipoErrorValidacion.ValorNoValido, "El nombre del tipo de interacción es obligatorio.");

			TipoInteraccion existente = await tipoInteraccionBcp.Obtener(id) ?? throw new ErrorValidacion(TipoErrorValidacion.NoExiste, "No existe un tipo de interacción con ese ID.");
			if (existente.Nombre != nombre || existente.Vigencia != vigencia) {
				existente.Nombre = nombre;
				existente.Vigencia = vigencia;
				await tipoInteraccionBcp.Actualizar(existente);
			}
			return existente;
		}

		public async Task Eliminar(long id) {
			TipoInteraccion? existente = await tipoInteraccionBcp.Obtener(id);
			if (existente != null) {
				await tipoInteraccionBcp.Eliminar(existente.Id);
			}
		}
	}
}
