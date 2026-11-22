using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Linq;
using System.Linq.Expressions;

namespace CapaSesion
{
    public class CS_Reserva
    {

        //1
        //no se puede eliminar porque se necesita para las funciones de editar y eliminar reserva
        public int NroReserva { get; set; }
        
      
        //2
        public int Id_Paquete { get; set; }
        
        
        //3
        public int CantidadPasajeros { get; set; }
        //4
        public int Id_Vendedor { get; set; }
        //5
        public int? CantMenorTres { get; set; }
        //6
        public int? AsientosCama { get; set; }
        //7
        public int? AsientosSemiCama { get; set; }
        //8
        public int? Single { get; set; }
        //9
        public int? Doble { get; set; }
        //10
        public int? Triple { get; set; }
        //11
        public int? Cuadruple { get; set; }
        //12
        public string AscensoMicro { get; set; }
       //13
        public int? CamaSimple { get; set; }
        //14
        public int? CamaMatrimonial { get; set; }
        //15
        public int Cotizar { get; set; }
        //16
        public double? Senia { get; set; }
        //17
        public string Observacion { get; set; }
        //18
        public DateTime FechaSalida { get; set; }
        //19
        public DateTime FechaReserva { get; set; } //= DateTime.Now;
        //20
        public DateTime FechaRegreso { get; set; }
        //21
        public string NombreTitular { get; set; }
        //22
        public string ApellidoTitular { get; set; }
        //23
        public int AdicionalCama { get; set; }
        //24
        public int? Habitaciones { get; set; }
        //25
        public string NombreVendedor { get; set; }
        //26
        public string Destino { get; set; }

        public List<CS_Reserva> ListReserva = new List<CS_Reserva>();

        public List<CS_Reserva> AgregarLista(CS_Reserva reserva)
        {
            ListReserva.Add(reserva);
            var reservaNueva = ListReserva.Where(p => p.NroReserva == reserva.NroReserva).ToList();

            return reservaNueva;


        }



    }
}




    

