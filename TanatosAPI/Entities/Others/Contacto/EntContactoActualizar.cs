namespace TanatosAPI.Entities.Others.Contacto {
	public class EntContactoActualizar {
		public required long Id { get; set; }
		public required long IdTipoContacto { get; set; }
		public required string Valor { get; set; }
		public required bool Principal { get; set; }
	}
}
