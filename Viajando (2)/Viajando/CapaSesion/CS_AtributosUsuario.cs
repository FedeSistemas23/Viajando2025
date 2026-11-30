using System;
using System.Collections.Generic;


namespace CapaSesion 
{ 
       // Esta clase es la del usuario que esta logeado en el sistema.
    public class CN_Nuevo_Usuario
    {
        public int Id_Usuario { get; set; }
        //esta
        public string Username { get; set; }
        //esta
        public string password { get; set; } // se genera con el Aleatorio en Servicios
        //esta
        public int Digito { get; set; }
        //esta
        public string Nombre { get; set; }
       //esta
        public string Apellidos { get; set; }
        
        public string Email { get; set; }

        //esta
        public string TipoDocumento { get; set; }
        //esta
        public string NumDocumento { get; set; }
        //esta
        public string Telefono { get; set; }
        //esta
        public string Celular { get; set; }

        //esta en vendedores
        public int Comision { get; set; }
        //esta en TipoUsuario --jank--
        public string Estado {  get; set; } 
        //esta en direccion
        public string Calle { get; set; }
        //esta en direccion
        public int NumCalle { get; set; }
        //esta en direccion
        public string Localidad { get; set; }
        //esta en direccion
        public string Partido { get; set; }
        //esta en direccion
        public string Provincia { get; set; }
        //esta en direccion
        public string pais { get; set; }
        //esta en usuarios
        public string Familia { get; set; }
        //intentos deberia ser 3 para todos por simplicidad
        //esta en password
        public int intentos { get; set; }
        //password
        public int VencePass { get; set; }
        //password
        public bool AvisarVencimientoPassword { get; set; }
        //no se como hacer esto. una tabla aparte quiza
        public bool ContraseñasAnteriores { get; set; }
        // todo esto en password
        public bool Minuscula { get; set; }
        public bool Mayuscula { get; set; }
        public bool Numeros { get; set; }
        public bool CaracterEspecial { get; set; }
        public bool Minimo8Caracteres { get; set; }
        public bool RealizarPreguntasSeguridad { get; set; }
        public bool Autenticacion2pasos { get; set; }
        // esta en tipo usuario
        public bool Bloqueado { get; set; }
        public int BloqueadoHasta { get; set; }
        public bool UsuarioTemporal { get; set; }
        public int VenceUsuario { get; set; }
        public int VencenPermisos { get; set; }
        //roles
        public List<string> Permisos { get; set; } = new List<string>();
       // public DateTime? fechaPrimerIngreso { get; set; }
      //  public DateTime? fechaUltimoCambio { get; set; }

        //no se para que esta esto.
        List<string> Usuarios { get; set; } = new List<string>();

    }
}

