using Npgsql;
using TanatosAPI.Entities.Models;

namespace TanatosAPI.Interfaces.Business {
	public interface IClienteBcp {
		public bool EstaVigente(Cliente? item);
		public bool Pertenece(Cliente item, string sub);
		public bool PerteneceNegocio(Cliente item, long idNegocio);
		public bool PerteneceClientePadre(Cliente item, long idClientePadre);
		public List<Cliente> FiltrarVigentes(List<Cliente> items);
		public Task<Cliente?> Obtener(long id, bool filtrarVigente = false, bool validarVigencia = false, string? validarSub = null, long? validarIdNegocio = null, long? validarIdClientePadre = null, bool forUpdate = false, NpgsqlTransaction? transaction = null);
		public Task<List<Cliente>> ObtenerConPaginacion(string sub, long idNegocio, short tipoCliente, long? idClientePadre = null, bool? vigencia = true, long? primerId = null, int? cantidad = 50, string? busqueda = null, NpgsqlTransaction? transaction = null);
		public Task<Cliente> Crear(string sub, long idNegocio, short tipoPersona, short tipoCliente, string? rut, string nombre, long? idClientePadre, string? observacion, NpgsqlTransaction? transaction = null);
		public Task Actualizar(Cliente item, NpgsqlTransaction? transaction = null);
		public Task Eliminar(Cliente item, NpgsqlTransaction? transaction = null);
	}
}
