using Npgsql;
using TanatosAPI.Entities.Models;

namespace TanatosAPI.Interfaces.Business {
	public interface IInteraccionBcp {
		public bool EstaVigente(Interaccion? item);
		public bool PerteneceCliente(Interaccion item, long idCliente);
		public List<Interaccion> FiltrarVigentes(List<Interaccion> items);
		public Task<Interaccion?> Obtener(long id, bool filtrarVigente = false, bool validarVigencia = false, long? validarIdCliente = null, NpgsqlTransaction? transaction = null);
		public Task<List<Interaccion>> ObtenerPorCliente(long idCliente, bool filtrarVigente = false, NpgsqlTransaction? transaction = null);
		public Task<Interaccion> Crear(long idCliente, long? idClienteRelacionado, long? idContactoRelacionado, long idTipoInteraccion, DateTime fechaInteraccion, string detalle, NpgsqlTransaction? transaction = null);
		public Task Actualizar(Interaccion item, NpgsqlTransaction? transaction = null);
		public Task Eliminar(Interaccion item, NpgsqlTransaction? transaction = null);
	}
}
