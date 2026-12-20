namespace TanatosAPI.Entities.Others.Interaccion {
	public class SalInteraccion {
		public required long Id { get; set; }
		public required long? IdClienteRelacionado { get; set; }
		public required string? NombreClienteRelacionado { get; set; }
		public required long? IdContactoRelacionado { get; set; }
		public required string? ValorContactoRelacionado { get; set; }
		public required long? IdTipoContactoContactoRelacionado { get; set; }
		public required string? NombreTipoContactoContactoRelacionado { get; set; }
		public required long? IdTipoInteraccion { get; set; }
		public required string? NombreTipoInteraccion { get; set; }
		public required DateTime FechaInteraccion { get; set; }
		public required string Detalle { get; set; }
	}
}
