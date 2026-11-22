using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace CapaDatos
{
    // esta clase hace una consulta a la base de datos y genera una lista con los destinos existentes
    public class CD_TraeDestinos : Conexion
    {
        SqlCommand cmd = new SqlCommand();
        Conexion conn = new Conexion();
        List<string> Destinos = new List<string>();
        SqlDataReader reader;

        public List<string> TraerDestinos()
        {
            try
            {
                cmd.Connection = conn.AbrirConexion();
                cmd.CommandText = "TraerDestino";
                cmd.CommandType = CommandType.StoredProcedure;
                reader= cmd.ExecuteReader();

                while (reader.Read())
                {
                    Destinos.Add(reader["Nombre"].ToString());
                }

               

                return Destinos;

            }
            catch (Exception ex)
            {
                Console.WriteLine("Error : " + ex.ToString());
                return Destinos;

            }
            finally
            {
                cmd.Parameters.Clear();
                conn.CerrarConexion();
            }
        }
    }
}
