
using System.Collections.Generic;

namespace Eventos
{
    public class Bungalow
    {
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public int Tamano { get; set; }
        public int CapacidadMaxima { get; set; }
        public decimal PrecioNoche { get; set; }

        // Null significa que no hay estancia mínima
        public int? EstanciaMinima { get; set; }

        public string Descripcion { get; set; }

        // Equipamiento
        public bool TieneMenaje { get; set; }
        public bool TieneMicroondas { get; set; }
        public bool TieneRopaCama { get; set; }
        public bool TieneToallas { get; set; }
        public bool TieneWifi { get; set; }
        public bool TieneTerraza { get; set; }
        public bool TieneAireAcondicionado { get; set; }

        // Fotografías del bungalow
        public List<string> Fotos { get; set; }
            = new List<string>();

        public string Resumen
        {
            get
            {
                return Nombre + " · " +
                       CapacidadMaxima + " personas";
            }
        }

        public string TextoEstanciaMinima
        {
            get
            {
                if (EstanciaMinima.HasValue)
                    return EstanciaMinima.Value + " noches";

                return "Sin estancia mínima";
            }
        }
    }
}

