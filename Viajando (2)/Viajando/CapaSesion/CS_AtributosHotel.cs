namespace CapaSesion
{
    public class CS_AtributosHotel
    {
        public int Id_ProvedorHotel {  get; set; } 
        public string Destino {  get; set; }
        public string NombreDelHotel { get; set; }
        public string NombreTitularHotel { get; set; }
        public string ApellidoTitularHotel { get; set; }
        public string Cuit { get; set; }
        public string Calle { get; set; }
        public int Numero { get; set; }
        public string Localidad { get; set; }
        public string Partido { get; set; }
        public string Provincia { get; set; }
        public string Email { get; set; }
        public string Telefono { get; set; }
        public string Celular { get; set; }
        public int CantidadDeHabitaciones { get; set; }
        public int Single { get; set; }
        public int Doble { get; set; }
        public int Triple { get; set; }
        public int Cuadruple { get; set; }

        public int CamaSimple {  get; set; }
        public int CamaMatrimonial {  get; set; }
        public bool Desayuno { get; set; }
        public bool MediaPension { get; set; }
        public bool PensionCompleta { get; set; }
        public int Id_Destino { get; set; }
    }
}
