using TanatosAPI.Entities.Others.Contacto;

namespace TanatosAPI.Entities.Others.Cliente {
	public class SalCliente {
		public required long Id { get; set; }
		public required short TipoPersona { get; set; }
		public required string? Rut { get; set; }
		public required string Nombre { get; set; }
		public required string? Observacion { get; set; }
		public required DateTime? UltimaInteraccion { get; set; }
		public required List<SalContacto> Contactos { get; set; }
	}
}
