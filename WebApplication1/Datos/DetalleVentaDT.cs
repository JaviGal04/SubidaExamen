using System.Data.SqlClient;
using System.Data;
using WebApplication1.Models;

namespace WebApplication1.Datos
{
	public class DetalleVentaDT
	{
		public List<DetalleVenta> GetSaleByCustomer(int cliente)
		{
			List<DetalleVenta> oLista = new List<DetalleVenta>();

			using (SqlConnection conn = new SqlConnection(new Conexion().GetCadenaSQL()))
			{
				string sp = "USP_GET_VENTA_CLIENTE_HISTORIAL";
				SqlCommand cmd = new SqlCommand(sp, conn);
				cmd.CommandType = CommandType.StoredProcedure;
				cmd.Parameters.AddWithValue("@CLIENTE", cliente);
				conn.Open();

				SqlDataReader dr = cmd.ExecuteReader();

				while (dr.Read())
				{
					oLista.Add(new DetalleVenta
					{
						DVNVENId = new Venta { 
							VENCLIId = new Cliente
							{
								CLINombre = dr["CLINombre"].ToString()
							},
							VENFecha = dr["VENFecha"].ToString()
						},
						DVNPROId = new Producto
						{
							PRONombre = dr["PRONombre"].ToString()
						},
						DVNCantidad = Convert.ToInt32(dr["DVNCantidad"]),
						DVNPrecioUnitario = Convert.ToDouble(dr["DVNPrecioUnitario"])

					});
				}
			}
			return oLista;
		}
	}
}
