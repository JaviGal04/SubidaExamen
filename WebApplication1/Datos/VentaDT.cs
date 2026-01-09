using System.Data.SqlClient;
using System.Data;
using WebApplication1.Models;
using Microsoft.VisualBasic;

namespace WebApplication1.Datos
{
	public class VentaDT
	{
		public List<Venta> GetSales()
		{
			List<Venta> oLista = new List<Venta>();

			using (SqlConnection conn = new SqlConnection(new Conexion().GetCadenaSQL()))
			{
				string sp = "USP_GET_VENTA";
				SqlCommand cmd = new SqlCommand(sp, conn);
				cmd.CommandType = CommandType.StoredProcedure;
				conn.Open();

				SqlDataReader dr = cmd.ExecuteReader();

				while (dr.Read())
				{
					oLista.Add(new Venta
					{
						VENId = Convert.ToInt32(dr["VENId"]),
						VENFecha = dr["VENFecha"].ToString(),
						VENCLIId = new Cliente { CLIId = Convert.ToInt32(dr["VENCLIId"]) } 
					});
				}
			}
			return oLista;
		}

		public int SetSale(int cliente, int cantidad, int producto, double precio, out string msg)
		{
			int ans = 0;
			msg = string.Empty;
			try
			{
				

				using (SqlConnection conn = new SqlConnection(new Conexion().GetCadenaSQL()))
				{
					string sp = "USP_SET_SALE";
					SqlCommand cmd = new SqlCommand(sp, conn);
					cmd.CommandType = CommandType.StoredProcedure;
					cmd.Parameters.AddWithValue("@CLIENTE", cliente);
					cmd.Parameters.AddWithValue("@CANTIDAD", cantidad);
					cmd.Parameters.AddWithValue("@PRODUCTO", producto);
					cmd.Parameters.AddWithValue("@PRECIO", precio);
					cmd.Parameters.Add("@SUCCESS", SqlDbType.Bit).Direction = ParameterDirection.Output;
					cmd.Parameters.Add("@MESSAGE", SqlDbType.VarChar, 500).Direction = ParameterDirection.Output;
					conn.Open();

					cmd.ExecuteNonQuery();

					ans = Convert.ToInt32(cmd.Parameters["@SUCCESS"].Value);
				}
			}
			catch (Exception ex)
			{
				ans = 0;
				Console.WriteLine(ex.Message, msg);	
			}

			return ans;

		}
	}
}

