namespace TanatosAPI.Entities.Others.Cliente {
	public class EntClienteCrear {
		public required short TipoPersona { get; set; }
		public required short TipoCliente { get; set; }
		public required string? Rut { get; set; }
		public required string Nombre { get; set; }
		public required long? IdClientePadre { get; set; }
		public required string? Observacion { get; set; }
	}
}
