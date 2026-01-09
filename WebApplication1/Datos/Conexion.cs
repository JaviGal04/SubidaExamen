using System.Data.SqlClient;

namespace WebApplication1.Datos
{
    public class Conexion
    {
        public string cadenaSQL = string.Empty;

        public Conexion()
        {
            var builder = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json").Build();

            cadenaSQL = builder.GetSection("ConnectionStrings:ExamenConnection").Value;
        }

        public string GetCadenaSQL() { return cadenaSQL; }
    }
}
