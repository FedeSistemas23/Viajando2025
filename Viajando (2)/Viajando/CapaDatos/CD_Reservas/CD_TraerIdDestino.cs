using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace CapaDatos
{
    public class CD_TraeIdDestinos : Conexion
    {
        SqlCommand cmd = new SqlCommand();
        Conexion conn = new Conexion();

        public int TraerIdDestino(string Nombre)
        {
            try
            {
                cmd.Connection = conn.AbrirConexion();
                cmd.CommandText = "TraeIdDestino";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Nombre",Nombre);
                object result =  cmd.ExecuteScalar();

                return Convert.ToInt32(result);

            } catch (Exception ex)
            {
                Console.WriteLine("Error : " + ex.ToString());
                return 0;    
            }
            finally 
            {  cmd.Parameters.Clear();
               conn.CerrarConexion();
            }
        }
    }
}
