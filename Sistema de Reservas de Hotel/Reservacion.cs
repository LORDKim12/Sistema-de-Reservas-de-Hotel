using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sistema_de_Reservas_de_Hotel
{
    public class Reservacion
    {
        
        public string Nombre { get; set; }
        public string Habitacion { get; set; }
        public DateTime Nocheinicial { get; set; }
        public DateTime Nochefinal { get; set; }
        public string Disponibilidad { get; set; } = "disponible";


        public Reservacion(string nombre, string cuarto, DateTime ingreso, DateTime salida, string disponible)
        {
            Nombre = nombre;
            Habitacion = cuarto;
            Nocheinicial = ingreso;
            Nochefinal = salida;
            Disponibilidad = disponible;

        }
        public Reservacion() { }
    }
}
