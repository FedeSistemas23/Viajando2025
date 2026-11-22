using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;
namespace CapaNegocio
{
    public class CN_TraerDestinos 
    {
       // crea una instancia de la clase cd traer destinos para poder invocarla y llena una lista 
       // con lo que devuelve el metodo traer destinos y lo envia a la capa vista.
        CD_TraeDestinos CN_TraeDestinos= new CD_TraeDestinos();
        List<string> destinos = new List<string>();
        public List<string> TraeDestinos()
        {
           destinos = CN_TraeDestinos.TraerDestinos();

            return destinos;
           
        }

      
        
    }
}
