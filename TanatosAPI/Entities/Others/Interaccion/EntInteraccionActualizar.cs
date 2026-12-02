namespace TanatosAPI.Entities.Others.Interaccion {
	public class EntInteraccionActualizar {
		public required long Id { get; set; }
		public required long? IdClienteRelacionado { get; set; }
		public required long? IdContactoRelacionado { get; set; }
		public required long IdTipoInteraccion { get; set; }
		public required DateTime FechaInteraccion { get; set; }
		public required string Detalle { get; set; }
	}
}
