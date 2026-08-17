using SistemaReciclaje.Modelo;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace SistemaReciclaje.Logica
{
    public class LogicaMaterial
    {
        public static List<CLSMaterial> ListarMateriales()
        {
            List<CLSMaterial> lista =
                new List<CLSMaterial>();

            using (SqlConnection conexion =
                DBCon.ObtenerConexion())
            {
                SqlCommand comando =
                    new SqlCommand(
                        "SP_ListarMateriales",
                        conexion
                    );

                comando.CommandType =
                    CommandType.StoredProcedure;

                SqlDataReader reader =
                    comando.ExecuteReader();

                while (reader.Read())
                {
                    CLSMaterial material =
                        new CLSMaterial();

                    material.MaterialID =
                        int.Parse(
                            reader["MaterialID"].ToString()
                        );

                    material.Nombre =
                        reader["Nombre"].ToString();

                    material.PuntosPorKg =
                        int.Parse(
                            reader["PuntosPorKg"].ToString()
                        );

                    lista.Add(material);
                }
            }

            return lista;
        }


        public static int AgregarMaterial(
            CLSMaterial material)
        {
            using (SqlConnection conexion =
                DBCon.ObtenerConexion())
            {
                SqlCommand comando =
                    new SqlCommand(
                        "SP_AgregarMaterial",
                        conexion
                    );

                comando.CommandType =
                    CommandType.StoredProcedure;

                comando.Parameters.Add(
                    "@Nombre",
                    SqlDbType.VarChar,
                    50
                ).Value = material.Nombre;

                comando.Parameters.Add(
                    "@PuntosPorKg",
                    SqlDbType.Int
                ).Value = material.PuntosPorKg;

                return comando.ExecuteNonQuery();
            }
        }


        public static CLSMaterial ConsultarMaterial(
            int materialID)
        {
            using (SqlConnection conexion =
                DBCon.ObtenerConexion())
            {
                SqlCommand comando =
                    new SqlCommand(
                        "SP_ConsultarMaterial",
                        conexion
                    );

                comando.CommandType =
                    CommandType.StoredProcedure;

                comando.Parameters.Add(
                    "@MaterialID",
                    SqlDbType.Int
                ).Value = materialID;

                SqlDataReader reader =
                    comando.ExecuteReader();

                if (reader.Read())
                {
                    CLSMaterial material =
                        new CLSMaterial();

                    material.MaterialID =
                        int.Parse(
                            reader["MaterialID"].ToString()
                        );

                    material.Nombre =
                        reader["Nombre"].ToString();

                    material.PuntosPorKg =
                        int.Parse(
                            reader["PuntosPorKg"].ToString()
                        );

                    return material;
                }

                return null;
            }
        }


        public static int ActualizarMaterial(
            CLSMaterial material)
        {
            using (SqlConnection conexion =
                DBCon.ObtenerConexion())
            {
                SqlCommand comando =
                    new SqlCommand(
                        "SP_ActualizarMaterial",
                        conexion
                    );

                comando.CommandType =
                    CommandType.StoredProcedure;

                comando.Parameters.Add(
                    "@MaterialID",
                    SqlDbType.Int
                ).Value = material.MaterialID;

                comando.Parameters.Add(
                    "@Nombre",
                    SqlDbType.VarChar,
                    50
                ).Value = material.Nombre;

                comando.Parameters.Add(
                    "@PuntosPorKg",
                    SqlDbType.Int
                ).Value = material.PuntosPorKg;

                return comando.ExecuteNonQuery();
            }
        }


        public static int EliminarMaterial(
            int materialID)
        {
            using (SqlConnection conexion =
                DBCon.ObtenerConexion())
            {
                SqlCommand comando =
                    new SqlCommand(
                        "SP_EliminarMaterial",
                        conexion
                    );

                comando.CommandType =
                    CommandType.StoredProcedure;

                comando.Parameters.Add(
                    "@MaterialID",
                    SqlDbType.Int
                ).Value = materialID;

                return comando.ExecuteNonQuery();
            }
        }
    }
}