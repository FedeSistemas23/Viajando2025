using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaNegocio
{

    // Esta clase se llama al momento de dar de alta a un usuario en el sistema  
    public class CN_NuevoUsuario

    {

        //esta
        public string Username { get; set; }
        //esta
        public string Nombre { get; set; }
        //esta
        public string Apellidos { get; set; }

        //esta
        public string password { get; set; }
        //esta
        public string Email { get; set; }

       
        //esta
        public string TipoDocumento { get; set; }
        //esta
        public string NumDocumento { get; set; }

        //esta
        public string Telefono { get; set; }
        //esta
        public string Celular { get; set; }

        //esta
        public string Calle { get; set; }
        //esta
        public string NumCalle { get; set; }
        //esta
        public int Digito { get; set; }

        //estan
        public string Provincia { get; set; }

        public string Partido {  get; set; }
        public string Localidad { get; set; }


        //no se que es esto
        List<CN_NuevoUsuario> cN_NuevoUsuarios { get; set; }

        //hay que crear los sistemas para que esto importe
        public int familia { get; set; }

        public int intentos { get; set; }
        public int venceCada { get; set; }
        public bool Bloqueado { get; set; }

    } 

    
}
