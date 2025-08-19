using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionDeReservasDeHotel.Modelos
{
    public class Reserva
    {
        public string codigoUnico {  get; set; }
        public int cantidadDeDias {  get; set; }
        public TipoDeReserva TipoDeReserva { get; set; }

        public Habitacion habitacion { get; set; }

    }
}
