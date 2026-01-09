using Microsoft.AspNetCore.Mvc;
using WebApplication1.Datos;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
	public class ProductoController : Controller
	{
		
		[HttpGet]
		[Route("[Controller]/get")]
		public IActionResult GetProduct()
		{

			try
			{
				List<Producto> oLista = new List<Producto>();
				oLista = new ProductoDT().GetProducts();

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
				return StatusCode(500, new { message = e.Message});
			}
		}
	}
}
