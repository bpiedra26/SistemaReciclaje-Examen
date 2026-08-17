using System.Configuration;
using System.Data.SqlClient;

namespace SistemaReciclaje.Modelo
{
    public class DBCon
    {
        public static SqlConnection ObtenerConexion()
        {
            string cadenaConexion =
                ConfigurationManager
                .ConnectionStrings["conexion"]
                .ConnectionString;

            SqlConnection conexion =
                new SqlConnection(cadenaConexion);

            conexion.Open();

            return conexion;
        }
    }
}