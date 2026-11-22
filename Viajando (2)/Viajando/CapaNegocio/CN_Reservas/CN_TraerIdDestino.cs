using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;
namespace CapaNegocio
{
    public class CN_TraerIdDestino 
    {
       
        CD_TraeIdDestinos CN_TraeIdDestinos=new CD_TraeIdDestinos();
        public int TraerIdDestino(string Nombre)
        {

            int ID_Destino =CN_TraeIdDestinos.TraerIdDestino(Nombre);
            Console.WriteLine(ID_Destino);

            return ID_Destino;    
              
           
   
        }

      
        
    }
}
