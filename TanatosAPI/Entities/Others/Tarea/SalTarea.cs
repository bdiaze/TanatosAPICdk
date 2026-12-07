namespace TanatosAPI.Entities.Others.Tarea {
	public class SalTarea {
		public required long Id { get; set; }
		public required string Descripcion { get; set; }
		public required DateTime FechaVencimiento { get; set; }
		public required short Estado { get; set; }
		public required DateTime? FechaCompletitud { get; set; }
	}
}
