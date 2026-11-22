using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace CapaDatos
{
    public class CD_chequearDisponibilidad : Conexion
    {
        SqlCommand cmd = new SqlCommand();
        Conexion conn = new Conexion();
        List<int> disponibilidad = new List<int>();
        /*
        int single;
        int doble;
        int triple;
        int cuadruple;
        int AsientoCama;
        int semicama;
        int habitaciones;
        int pasajeros;
        */


/*
      public int[] checkdispo2
        {
            cheaquardisponibilidad(int idpaquete)
            llamar otro stored procedure para las camas
            disponibilidad.add
            retur  disponivolidad.toarray
        }

        */

        public int[] ChequearDisponibilidad(int IdPaquete)
        {
            // necesito que devuelva un array de valores.
            //hay que modificar el s.p.
            
            try
            {
                cmd.Connection = conn.AbrirConexion();
                cmd.CommandText = "ChequearDisponiblidad";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdPaquete",IdPaquete);
                SqlDataReader leer = cmd.ExecuteReader();
                //esta es la parte que debo cambiar



                int i = 0;
                while (leer.Read())
                {
                    
                    /*
                    single= leer.GetOrdinal("Single");
                    doble = leer.GetOrdinal("Doble");
                    triple = leer.GetOrdinal("Triple");
                    cuadruple = leer.GetOrdinal("Cuadruple");
                    AsientoCama = leer.GetOrdinal("CantidadCamas");
                    semicama = leer.GetOrdinal("CantidadSemicamas");
                    habitaciones = leer.GetOrdinal("CantidadDeHab");
                    pasajeros = leer.GetOrdinal("Disponibilidad");
                    */
                    int variable = leer.GetInt32(i);

                    disponibilidad.Add(variable);   
                    i++;




                    
                    
                }
                leer.Close();
                
                /*
                disponibilidad.Add(single);
                disponibilidad.Add(doble);
                disponibilidad.Add(triple);
                disponibilidad.Add(cuadruple);
                disponibilidad.Add(AsientoCama);
                disponibilidad.Add(semicama);
                disponibilidad.Add(habitaciones);
                disponibilidad.Add(pasajeros);
                */
                  
                

                return disponibilidad.ToArray();

            } catch (Exception ex)
            {
                Console.WriteLine("Error : " + ex.ToString());
                return    disponibilidad.ToArray() ;
            }
            finally 
            {  cmd.Parameters.Clear();
               conn.CerrarConexion();
                
            }
        }
    }
}
