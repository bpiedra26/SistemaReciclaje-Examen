using SistemaReciclaje.Modelo;
using System;
using System.Data;
using System.Data.SqlClient;

namespace SistemaReciclaje.Logica
{
    public class LogicaUsuario
    {
        public static CLSUsuario ValidarLogin(string correo, string clave)
        {
            using (SqlConnection conexion = DBCon.ObtenerConexion())
            {
                SqlCommand comando =
                    new SqlCommand("SP_ValidarLogin", conexion);

                comando.CommandType =
                    CommandType.StoredProcedure;

                comando.Parameters.Add(
                    "@Correo",
                    SqlDbType.VarChar,
                    100
                ).Value = correo;

                comando.Parameters.Add(
                    "@Clave",
                    SqlDbType.VarChar,
                    50
                ).Value = clave;

                SqlDataReader reader =
                    comando.ExecuteReader();

                if (reader.Read())
                {
                    CLSUsuario usuario =
                        new CLSUsuario();

                    usuario.UsuarioID =
                        Convert.ToInt32(
                            reader["UsuarioID"]
                        );

                    usuario.Nombre =
                        reader["Nombre"].ToString();

                    usuario.Correo =
                        reader["Correo"].ToString();

                    usuario.Puntos =
                        Convert.ToInt32(
                            reader["Puntos"]
                        );

                    return usuario;
                }

                return null;
            }
        }


        public static CLSUsuario ConsultarUsuario(int usuarioID)
        {
            using (SqlConnection conexion = DBCon.ObtenerConexion())
            {
                SqlCommand comando =
                    new SqlCommand(
                        "SP_ConsultarUsuario",
                        conexion
                    );

                comando.CommandType =
                    CommandType.StoredProcedure;

                comando.Parameters.Add(
                    "@UsuarioID",
                    SqlDbType.Int
                ).Value = usuarioID;

                SqlDataReader reader =
                    comando.ExecuteReader();

                if (reader.Read())
                {
                    CLSUsuario usuario =
                        new CLSUsuario();

                    usuario.UsuarioID =
                        Convert.ToInt32(
                            reader["UsuarioID"]
                        );

                    usuario.Nombre =
                        reader["Nombre"].ToString();

                    usuario.Correo =
                        reader["Correo"].ToString();

                    usuario.Puntos =
                        Convert.ToInt32(
                            reader["Puntos"]
                        );

                    return usuario;
                }

                return null;
            }
        }
    }
}