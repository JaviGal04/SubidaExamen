using System.Data.SqlClient;
using System.Data;
using WebApplication1.Models;

namespace WebApplication1.Datos
{
	public class ProductoDT
	{
		public List<Producto> GetProducts()
		{
			List<Producto> oLista = new List<Producto>();

			using (SqlConnection conn = new SqlConnection(new Conexion().GetCadenaSQL()))
			{
				string sp = "USP_GET_PRODUCTO";
				SqlCommand cmd = new SqlCommand(sp, conn);
				cmd.CommandType = CommandType.StoredProcedure;
				conn.Open();

				SqlDataReader dr = cmd.ExecuteReader();

				while (dr.Read())
				{
					oLista.Add(new Producto
					{
						PROId = Convert.ToInt32(dr["PROId"]),
						PRONombre = dr["PRONombre"].ToString(),
						PROPrecio = Convert.ToDouble(dr["PROPrecio"]),
						PROStock = Convert.ToInt32(dr["PROStock"]),
					});
				}
			}
			return oLista;
		}
	}
}

