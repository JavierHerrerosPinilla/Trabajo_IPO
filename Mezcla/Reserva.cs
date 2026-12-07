
using System;

namespace Eventos
{
    public class Reserva
    {
        public string Id { get; set; }

        public string Cliente { get; set; }
        public string Telefono { get; set; }
        public string Email { get; set; }

        public string Alojamiento { get; set; }

        public DateTime Entrada { get; set; }
        public DateTime Salida { get; set; }

        public int Ocupantes { get; set; }

        public string HoraEntrada { get; set; }
        public string HoraSalida { get; set; }

        public string SolicitudesEspeciales { get; set; }
        public string Observaciones { get; set; }

        public string Estado { get; set; }

        public string EstadoVisible
        {
            get { return GestorIdiomas.TraducirEstadoReserva(Estado); }
        }
    }
}

