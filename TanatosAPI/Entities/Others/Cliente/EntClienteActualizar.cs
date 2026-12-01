namespace TanatosAPI.Entities.Others.Cliente {
	public class EntClienteActualizar {
		public required long Id { get; set; }
		public required short TipoPersona { get; set; }
		public required string? Rut { get; set; }
		public required string Nombre { get; set; }
		public required string? Observacion { get; set; }
	}
}
