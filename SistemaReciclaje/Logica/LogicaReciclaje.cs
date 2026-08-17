using SistemaReciclaje.Modelo;
using System.Data;
using System.Data.SqlClient;

namespace SistemaReciclaje.Logica
{
    public class LogicaReciclaje
    {
        public static DataTable ListarReciclajes()
        {
            DataTable tabla = new DataTable();

            using (SqlConnection conexion =
                DBCon.ObtenerConexion())
            {
                SqlCommand comando =
                    new SqlCommand(
                        "SP_ListarReciclajes",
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


        public static int AgregarReciclaje(
            CLSReciclaje reciclaje)
        {
            using (SqlConnection conexion =
                DBCon.ObtenerConexion())
            {
                SqlCommand comando =
                    new SqlCommand(
                        "SP_AgregarReciclaje",
                        conexion
                    );

                comando.CommandType =
                    CommandType.StoredProcedure;

                comando.Parameters.Add(
                    "@UsuarioID",
                    SqlDbType.Int
                ).Value = reciclaje.UsuarioID;

                comando.Parameters.Add(
                    "@MaterialID",
                    SqlDbType.Int
                ).Value = reciclaje.MaterialID;

                comando.Parameters.Add(
                    "@CantidadKg",
                    SqlDbType.Float
                ).Value = reciclaje.CantidadKg;

                comando.Parameters.Add(
                    "@Fecha",
                    SqlDbType.Date
                ).Value = reciclaje.Fecha;

                return comando.ExecuteNonQuery();
            }
        }
    }
}