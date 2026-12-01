namespace TanatosAPI.Entities.Others.Cliente {
	public class SalCliente {
		public required long Id { get; set; }
		public required short TipoPersona { get; set; }
		public required string? Rut { get; set; }
		public required string Nombre { get; set; }
		public string? Observacion { get; set; }
	}
}
