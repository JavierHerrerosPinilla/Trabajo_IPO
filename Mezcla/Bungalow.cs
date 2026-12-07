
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

        public string NombreVisible
        {
            get { return GestorIdiomas.TraducirDato(Nombre); }
        }

        public string DescripcionVisible
        {
            get { return GestorIdiomas.TraducirDato(Descripcion); }
        }

        public string CapacidadVisible
        {
            get { return GestorIdiomas.ObtenerFormato("LocComunPersonasFmt", CapacidadMaxima); }
        }

        public string Resumen
        {
            get
            {
                return Tamano + " m² · " + CapacidadVisible + " · " +
                       PrecioNoche.ToString("N2", GestorIdiomas.CulturaActual) + " €";
            }
        }

        public string TextoEstanciaMinima
        {
            get
            {
                if (EstanciaMinima.HasValue)
                {
                    return EstanciaMinima.Value == 1
                        ? GestorIdiomas.ObtenerTexto("LocComunNocheSingular")
                        : GestorIdiomas.ObtenerFormato("LocComunNochesPlural", EstanciaMinima.Value);
                }

                return GestorIdiomas.ObtenerTexto("LocAlojSinEstanciaMin");
            }
        }
    }
}

