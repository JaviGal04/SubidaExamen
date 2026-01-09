using System.Data.SqlClient;
using System.Data;
using WebApplication1.Models;

namespace WebApplication1.Datos
{
	public class ClienteDT
	{
		public List<Cliente> GetCustomer()
		{
			List<Cliente> oLista = new List<Cliente>();

			using (SqlConnection conn = new SqlConnection(new Conexion().GetCadenaSQL()))
			{
				string sp = "USP_GET_CLIENTE";
				SqlCommand cmd = new SqlCommand(sp, conn);
				cmd.CommandType = CommandType.StoredProcedure;
				conn.Open();

				SqlDataReader dr = cmd.ExecuteReader();

				while (dr.Read())
				{
					oLista.Add(new Cliente
					{
						CLIId = Convert.ToInt32(dr["CLIId"]),
						CLINombre = dr["CLINombre"].ToString(),
						CLICorreo = dr["CLIEmail"].ToString(),
					});
				}
			}
			return oLista;
		}
	}
}
