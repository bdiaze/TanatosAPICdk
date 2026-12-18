namespace TanatosAPI.Entities.Others.Contacto {
	public class SalContacto {
		public required long Id { get; set; }
		public required long? IdTipoContacto { get; set; }
		public required string? NombreTipoContacto { get; set; }
		public required string Valor { get; set; }
		public required bool Principal { get; set; }
	}
}
