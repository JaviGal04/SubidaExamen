using Microsoft.AspNetCore.Mvc;
using WebApplication1.Datos;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
	public class VentaController : Controller
	{
		[HttpGet]
		[Route("[controller]/get")]
		public IActionResult GetSale()
		{

			try
			{
				List<Venta> oLista = new List<Venta>();
				oLista = new VentaDT().GetSales();

				if (oLista.Count == 0 || oLista == null)
				{
					return StatusCode(400, new { message = "No se encontraron resultados" });
				}

				return Ok(new
				{
					oLista
				});
			}
			catch (Exception e)
			{
				return StatusCode(500, new { message = e.Message });
			}
		}

		[HttpPost]
		[Route("[controller]/post")]
		public IActionResult SetSale([FromBody] List<DetalleVenta> Lrequest)
		{

			try
			{
				foreach(var request in Lrequest) { 
				int ans = 0;
				string msg;
				ans = new VentaDT().SetSale(request.DVNVENId.VENCLIId.CLIId, request.DVNCantidad, request.DVNPROId.PROId, request.DVNPrecioUnitario, out msg);

				if (ans == 0)
				{
					return StatusCode(400, new { message = msg });
				}
				}
				return StatusCode(200, new { message = "Venta registrada con exito" });
			}
			catch (Exception e)
			{
				return StatusCode(500, new { message = e.Message });
			}
		}
	}
}
