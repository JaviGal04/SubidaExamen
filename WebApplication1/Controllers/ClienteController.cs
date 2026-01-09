using Microsoft.AspNetCore.Mvc;
using WebApplication1.Datos;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
	public class ClienteController : Controller
	{
		[HttpGet]
		[Route("[controller]/get")]
		public IActionResult GetCliente()
		{

			try
			{
				List<Cliente> oLista = new List<Cliente>();
				oLista = new ClienteDT().GetCustomer();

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
	}
}
