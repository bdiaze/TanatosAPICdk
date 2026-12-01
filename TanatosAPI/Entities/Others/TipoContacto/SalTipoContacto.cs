namespace TanatosAPI.Entities.Others.TipoContacto {
	public class SalTipoContacto {
		public required long Id { get; set; }
		public required string Nombre { get; set; }
		public string? RegexValidacion { get; set; }
	}
}
