using System;

namespace SistemaReciclaje.Modelo
{
    public class CLSReciclaje
    {
        public int ReciclajeID { get; set; }
        public int UsuarioID { get; set; }
        public int MaterialID { get; set; }
        public double CantidadKg { get; set; }
        public DateTime Fecha { get; set; }
    }
}