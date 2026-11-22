using CapaSesion;
using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class CD_CambiarDisponilidad:Conexion
    {
      

            SqlCommand cmd = new SqlCommand();
            Conexion conexion = new Conexion();
        

        public void CambiarDisponibilidad(int IdPaquete,int NuevaDisponibilidad)
        {
            try
            {
                cmd.Connection = conexion.AbrirConexion();
                cmd.CommandText = "CambiarDisponibilidad";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdPaquete", IdPaquete);
                cmd.Parameters.AddWithValue("@Disponibilidad",NuevaDisponibilidad);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al ejecutar SP o Conexion a la BD. \n \n" + ex.Message);
            }
            finally
            {
                cmd.Parameters.Clear();
                conexion.CerrarConexion();
            }
        }
    }
}
