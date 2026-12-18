using Npgsql;
using TanatosAPI.Entities.Models;

namespace TanatosAPI.Interfaces.Business {
	public interface IContactoBcp {
		public bool EstaVigente(Contacto? item);
		public bool PerteneceCliente(Contacto item, long idCliente);
		public List<Contacto> FiltrarVigentes(List<Contacto> items);
		public Task<Contacto?> Obtener(long id, bool filtrarVigente = false, bool validarVigencia = false, long? validarIdCliente = null, NpgsqlTransaction? transaction = null);
		public Task<List<Contacto>> ObtenerPorCliente(HashSet<long> idsClientes, bool filtrarVigente = false, NpgsqlTransaction? transaction = null);
		public Task<Contacto> Crear(long idCliente, long idTipoContacto, string valor, bool principal, NpgsqlTransaction? transaction = null);
		public Task Actualizar(Contacto item, NpgsqlTransaction? transaction = null);
		public Task Eliminar(Contacto item, NpgsqlTransaction? transaction = null);
	}
}
