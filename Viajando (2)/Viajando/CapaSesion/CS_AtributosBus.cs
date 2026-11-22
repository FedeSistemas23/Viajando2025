namespace CapaSesion
{
    public class CS_AtributosBus
    {
        public int Id_ProvedorBus { get; set; }
        
        public int CantidadDeAsientos { get; set; }
        public int Cama { get; set; }
        public int Semicama { get; set; }
        public string Calle { get; set; }
        public int Numero { get; set; }
        public string Localidad { get; set; }
        public string Partido { get; set; }
        public string Provincia { get; set; }
        public string Telefono { get; set; }
        public string Email { get; set; }
        public string Destino { get; set; }
        public string NombreTitularBus { get; set; }
        public string ApellidoTitularBus { get; set; }
        public string Cuit { get; set; }
        public string Celular { get; set; }
        public string NombreBus { get; set; }

        public int Id_Destino { get; set; }

    }
}
