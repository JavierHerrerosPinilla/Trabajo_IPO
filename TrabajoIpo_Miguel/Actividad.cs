
using System.Collections.Generic;

namespace Eventos
{
    public class Actividad
    {
        public string Codigo { get; set; }

        public string Nombre { get; set; }

        public string Descripcion { get; set; }

        public string Area { get; set; }

        public List<string> Monitores { get; set; }
            = new List<string>();

        public List<string> Dias { get; set; }
            = new List<string>();

        public string HoraInicio { get; set; }

        public string HoraFin { get; set; }

        public int CupoMinimo { get; set; }

        public int CupoMaximo { get; set; }

        public string Destinatarios { get; set; }

        public decimal? PrecioHora { get; set; }

        public decimal? PrecioMes { get; set; }

        public string Materiales { get; set; }

        // Propiedades para mostrar los datos

        public string Horario
        {
            get
            {
                return HoraInicio + " - " + HoraFin;
            }
        }

        public string TextoDias
        {
            get
            {
                return string.Join(", ", Dias);
            }
        }

        public string TextoMonitores
        {
            get
            {
                return string.Join(", ", Monitores);
            }
        }

        public string TextoPrecioHora
        {
            get
            {
                return PrecioHora.HasValue
                    ? PrecioHora.Value.ToString("F2") + " €"
                    : "No disponible";
            }
        }

        public string TextoPrecioMes
        {
            get
            {
                return PrecioMes.HasValue
                    ? PrecioMes.Value.ToString("F2") + " €"
                    : "No disponible";
            }
        }
    }
}
