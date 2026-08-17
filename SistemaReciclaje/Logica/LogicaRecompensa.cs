using SistemaReciclaje.Modelo;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace SistemaReciclaje.Logica
{
    public class LogicaRecompensa
    {
        public static List<CLSRecompensa> ListarRecompensas()
        {
            List<CLSRecompensa> lista =
                new List<CLSRecompensa>();

            using (SqlConnection conexion =
                DBCon.ObtenerConexion())
            {
                SqlCommand comando =
                    new SqlCommand(
                        "SP_ListarRecompensas",
                        conexion
                    );

                comando.CommandType =
                    CommandType.StoredProcedure;

                SqlDataReader reader =
                    comando.ExecuteReader();

                while (reader.Read())
                {
                    CLSRecompensa recompensa =
                        new CLSRecompensa();

                    recompensa.RecompensaID =
                        int.Parse(
                            reader["RecompensaID"].ToString()
                        );

                    recompensa.Nombre =
                        reader["Nombre"].ToString();

                    recompensa.PuntosNecesarios =
                        int.Parse(
                            reader["PuntosNecesarios"].ToString()
                        );

                    lista.Add(recompensa);
                }
            }

            return lista;
        }


        public static int CanjearRecompensa(
            int usuarioID,
            int recompensaID)
        {
            using (SqlConnection conexion =
                DBCon.ObtenerConexion())
            {
                SqlCommand comando =
                    new SqlCommand(
                        "SP_CanjearRecompensa",
                        conexion
                    );

                comando.CommandType =
                    CommandType.StoredProcedure;

                comando.Parameters.Add(
                    "@UsuarioID",
                    SqlDbType.Int
                ).Value = usuarioID;

                comando.Parameters.Add(
                    "@RecompensaID",
                    SqlDbType.Int
                ).Value = recompensaID;

                object resultado =
                    comando.ExecuteScalar();

                return int.Parse(resultado.ToString());
            }
        }
    }
}