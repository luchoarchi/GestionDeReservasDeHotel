using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GestionDeReservasDeHotel.Modelos;

namespace GestionDeReservasDeHotel.Container
{
    public class Contenedora
    {
        private readonly List<Reserva> _reservas;
        public Contenedora()
        {
            _reservas = new List<Reserva>();

        }


    }
}
