namespace WebApplication1.Models
{
	public class DetalleVenta
	{
        public int DVNId { get; set; }
		public Venta DVNVENId { get; set; }
		public Producto DVNPROId { get; set; }
		public int DVNCantidad { get; set; }
		public double DVNPrecioUnitario { get; set; }

	}
}
