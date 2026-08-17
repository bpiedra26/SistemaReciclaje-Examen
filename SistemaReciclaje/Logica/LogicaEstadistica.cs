using SistemaReciclaje.Modelo;
using System.Data;
using System.Data.SqlClient;

namespace SistemaReciclaje.Logica
{
    public class LogicaEstadistica
    {
        public static DataTable ObtenerEstadisticas()
        {
            DataTable tabla = new DataTable();

            using (SqlConnection conexion =
                DBCon.ObtenerConexion())
            {
                SqlCommand comando =
                    new SqlCommand(
                        "SP_EstadisticasReciclaje",
                        conexion
                    );

                comando.CommandType =
                    CommandType.StoredProcedure;

                SqlDataReader reader =
                    comando.ExecuteReader();

                tabla.Load(reader);
            }

            return tabla;
        }
    }
}