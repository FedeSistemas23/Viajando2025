using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;
using CapaSesion;  
        
namespace CapaNegocio
{
    public class CN_CheckDisponibilidad
    {   CD_chequearDisponibilidad CD_chkDisponibilidad = new CD_chequearDisponibilidad();
        CD_CambiarDisponilidad CD_CambiarDisponibilidad=new CD_CambiarDisponilidad();
        int NuevaDisponibilidad;

        //el metodo recibe los valores de la capa vista y los compara con la BD
        // el metodo toma el valor id paquete para ejecutar el metodo chequear disponibilidad
        // el cual trae las habitaciones disponibles 
        public bool chkDisponibilidad(List<int>ListaDisponibilidad ) 
            //orden: 0 idpaquete, 1 nropasajeros 2 single 3 doble 4 triple 5 cuadruple 6 asientocama 7 semicama 8 habitaciones 9 camasimple 10 camamatrimonial  
        {
            try
            {

              

                int[] disponibilidad = CD_chkDisponibilidad.ChequearDisponibilidad(ListaDisponibilidad[0]);
                bool chkdisponibilidad = false;
                bool chksingle = false; 
                bool chkdoble=false;    
                bool chktriple=false;
                bool chkcuadruple=false;
                bool chkasientocama = false; 
                bool chksemicama = false;
                bool chkhabitaciones=false;
                bool chkCamaSimple=false;
                bool chkCamaMatrimonial=false;
                bool chkNroHab=false;


                // modificar el sp y añadir los casos segun el orden.
                //orden
                // Disponibilidad,Single,Doble,Triple,Cuadruple,CantidadCamas,CantidadSemicamas,CantidadDeHab,camasimple,camamatrimonial 
                for (int i = 0;i<disponibilidad.Length;i++)
                {

                 
                    //guardar todos los valores en variables comparar todos en un solo if y subir las variables al metodo cambiar disponibilidad. 
                    // el metodo que utiliza es recorrer el array con un for y un switch para evaluar cada variable si el valor es mas grande que la disponibilidad de dicho valor
                    // el metodo evalua si la disponibilidad es mayor o igual a cero porque si hay un pasajero y una habitacion 1-1=0. en este caso seria posible alojar al pasajero.

                    switch (i)
                    {
                        
                        case 0:
                           if (disponibilidad[0] - ListaDisponibilidad[1] >=0) { chkdisponibilidad=true; }
                            else { chkdisponibilidad = false; }
                            break;
                            
                            


                        case 1:
                            if (disponibilidad[1] - ListaDisponibilidad[2] >= 0) { chksingle = true; }
                            else { chksingle = false; }
                            break;

                        case 2:
                            if (disponibilidad[2] - ListaDisponibilidad[3] >= 0) { chkdoble = true; }
                            else { chkdoble = false; }
                            break;


                        case 3:
                            if (disponibilidad[3] - ListaDisponibilidad[4] >= 0) { chktriple = true; }
                            else { chktriple = false; }
                            break;

                        case 4:
                            if (disponibilidad[4] - ListaDisponibilidad[5] >= 0) { chkcuadruple = true; }
                            else { chkcuadruple = false; }
                            break;

                        case 5:
                            if (disponibilidad[5] - ListaDisponibilidad[6] >= 0) { chkasientocama = true; }
                            else { chkasientocama = false; }
                            break;

                        case 6:
                            if (disponibilidad[6] - ListaDisponibilidad[7] >= 0) { chksemicama = true; }
                            else { chksemicama = false; }
                            break;

                        case 7:
                            if (disponibilidad[7] - ListaDisponibilidad[8] >= 0) { chkhabitaciones = true; }
                            else { chkhabitaciones = false; }
                            break;

                        case 8: 
                            if(disponibilidad[8] - ListaDisponibilidad[9] >= 0) { chkCamaSimple = true; }
                            else { chkCamaSimple = false; }
                            break;

                        case 9:
                            if (disponibilidad[9] - ListaDisponibilidad[10] >= 0) { chkCamaMatrimonial = true; }
                            else { chkCamaMatrimonial = false; }
                            break;











                    }
                    //este codigo evalua si la cantidad de habitaciones es mayor o igual a la cantidad de pasajeros
                    
                    if ((ListaDisponibilidad[2] * 1 + ListaDisponibilidad[3] * 2 + ListaDisponibilidad[4]*3 + ListaDisponibilidad[5] * 4) >= ListaDisponibilidad[1]) { chkNroHab = true; }

                }
                return chkdisponibilidad && chksingle && chkdoble && chktriple && chkcuadruple && chkasientocama && chksemicama && chkhabitaciones&&chkCamaSimple&&chkCamaMatrimonial&&chkNroHab;

                
            }
            catch(Exception ex)
            {
                return false;   
             
            }
        }
    }
}
