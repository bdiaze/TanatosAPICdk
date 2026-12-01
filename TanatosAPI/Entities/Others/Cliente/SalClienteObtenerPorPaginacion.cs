namespace TanatosAPI.Entities.Others.Cliente {
	public class SalClienteObtenerPorPaginacion {
		public required List<SalCliente> Items { get; set; }
		public required long? SiguienteId { get; set; }
	}
}
