using Microsoft.AspNetCore.Mvc;
using WebApplication1.Datos;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
	public class DetalleVentaController : Controller
	{
		[HttpGet]
		[Route("[controller]/{cliId}")]
		public IActionResult GetSaleByCustomer(int cliId)
		{

			try
			{
				List<DetalleVenta> oLista = new List<DetalleVenta>();
				oLista = new DetalleVentaDT().GetSaleByCustomer(cliId);

				if (oLista.Count > 0 || oLista == null)
				{
					return StatusCode(400, new { message = "No se encontraron resultados" });
				}

				return Ok(new
				{
					success = true,
					data = oLista
				});
			}
			catch (Exception e)
			{
				return StatusCode(500, new { message = e.Message });
			}
		}
	}
}
