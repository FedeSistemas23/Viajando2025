using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaSesion;
using System.Data;
using System.Data.SqlClient;
using System.Security.Policy;

namespace CapaDatos
{
  public class CD_GuardarReserva : Conexion
    {
        SqlCommand cmd = new SqlCommand();  
        Conexion conexion = new Conexion();

        public bool GuardarReserva_CD(CS_Reserva reserva)
        {
            
            CS_Reserva CD_reserva = new CS_Reserva();

            cmd.Connection = AbrirConexion();
            cmd.CommandText = "GuardarReservas";
            cmd.CommandType = CommandType.StoredProcedure;

            //hubo un agujero de logica durante el diseño y no voy a rehacer todo el sistema de cero asi que...
            // rehice la tabla reservas asi que hay que rehacer el stored procedure y el codigo.
          
           
            

           
            //1 está +1
            cmd.Parameters.AddWithValue("@Id_Paquete",reserva.Id_Paquete);
            
            //2 está +1
            cmd.Parameters.AddWithValue("@CantidadPasajeros", reserva.CantidadPasajeros);
            
            //3 está
           
             cmd.Parameters.AddWithValue("@Id_Vendedor", reserva.Id_Vendedor);

           //4 está
            cmd.Parameters.AddWithValue("@NombreVendedor", reserva.NombreVendedor);
            
            //5 está
            cmd.Parameters.AddWithValue("@Destino", reserva.Destino);
            
            //6 está
            cmd.Parameters.AddWithValue("@FechaSalida", reserva.FechaSalida);
            
            //7 está
            cmd.Parameters.AddWithValue("@fecha", reserva.FechaReserva);
            
            //8 está
            cmd.Parameters.AddWithValue("@FechaRegreso", reserva.FechaRegreso);

            //9 está
            if (!string.IsNullOrEmpty(reserva.AscensoMicro))
                cmd.Parameters.AddWithValue("@Ascenso", reserva.AscensoMicro);
            else
                cmd.Parameters.AddWithValue("@Ascenso", DBNull.Value);

            //10 está
            if (reserva.CantMenorTres.HasValue) 
                cmd.Parameters.AddWithValue("@PasajerosMenores", reserva.CantMenorTres);
            else
                cmd.Parameters.AddWithValue("@PasajerosMenores",DBNull.Value);
            
            //11 está
            if(reserva.AsientosCama.HasValue)
                 cmd.Parameters.AddWithValue("@AsientosCama", reserva.AsientosCama);
            else
                cmd.Parameters.AddWithValue("@AsientosCama",DBNull.Value);

            //12 está
            if (reserva.AsientosSemiCama.HasValue)
                cmd.Parameters.AddWithValue("@AsientosSemicama", reserva.AsientosSemiCama);
            else
                cmd.Parameters.AddWithValue("@AsientosSemicama", DBNull.Value);

            //13 está
            if(reserva.Single.HasValue)
                cmd.Parameters.AddWithValue("@Single", reserva.Single);
            else
                cmd.Parameters.AddWithValue("@Single", DBNull.Value);
            //14 está

            if(reserva.Doble.HasValue)  
                cmd.Parameters.AddWithValue("@Doble", reserva.Doble);
            else
                cmd.Parameters.AddWithValue("@Doble", DBNull.Value);
            //15 está
            if(reserva.Triple.HasValue)
                 cmd.Parameters.AddWithValue("@Triple", reserva.Triple);
            else
                cmd.Parameters.AddWithValue("@Triple", DBNull.Value);
            //16 está
            if(reserva.Cuadruple.HasValue)
                cmd.Parameters.AddWithValue("@Cuadruple", reserva.Cuadruple);
            else
                cmd.Parameters.AddWithValue("@Cuadruple", DBNull.Value);
            //17 está
            if(reserva.CamaSimple.HasValue)
                 cmd.Parameters.AddWithValue("@CamaSimple", reserva.CamaSimple);
            else
                cmd.Parameters.AddWithValue("@CamaSimple", DBNull.Value);
            //18 está
            if(reserva.CamaMatrimonial.HasValue)
                cmd.Parameters.AddWithValue("@CamaMatrimonial", reserva.CamaMatrimonial);
            else
                cmd.Parameters.AddWithValue("@CamaMatrimonial", DBNull.Value);

          //19 está
                cmd.Parameters.AddWithValue("@Cotizar", reserva.Cotizar);
            //20 está
                cmd.Parameters.AddWithValue("@AdicionalCama", reserva.AdicionalCama);

            //21 está
            if (reserva.Senia.HasValue)
                cmd.Parameters.AddWithValue("@Seña", reserva.Senia);
            else
                cmd.Parameters.AddWithValue("@Seña", DBNull.Value);
            
           

            //22 está
            if (!string.IsNullOrEmpty(reserva.Observacion))
                cmd.Parameters.AddWithValue("@Observacion", reserva.Observacion);
            else
                cmd.Parameters.AddWithValue("@Observacion", DBNull.Value);
            
            //23  está
            if (reserva.Habitaciones.HasValue)
                cmd.Parameters.AddWithValue("@Habitaciones", reserva.Habitaciones);
            else
                cmd.Parameters.AddWithValue("@Habitaciones", DBNull.Value);
            //24 está
            if (!String.IsNullOrEmpty(reserva.NombreTitular))
                cmd.Parameters.AddWithValue("@NombreTitular", reserva.NombreTitular);
            else
                cmd.Parameters.AddWithValue("@NombreTitular", DBNull.Value);
            //25 está
            if (!String.IsNullOrEmpty(reserva.ApellidoTitular))
                cmd.Parameters.AddWithValue("@ApellidoTitular", reserva.ApellidoTitular);
            else
                cmd.Parameters.AddWithValue("@ApellidoTitular", DBNull.Value);

           
         
            cmd.ExecuteNonQuery();
            cmd.Parameters.Clear();
            conexion.CerrarConexion();

            return true;
        }
    }
}
