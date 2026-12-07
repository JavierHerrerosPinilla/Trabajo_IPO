
namespace Eventos
{
    public class Parcela
    {
        public string Codigo { get; set; }
        public string Tipo { get; set; }
        public int Tamano { get; set; }
        public string Zona { get; set; }

        public decimal PrecioBaja { get; set; }
        public decimal PrecioMedia { get; set; }
        public decimal PrecioAlta { get; set; }

        public string DistanciaAseos { get; set; }
        public string DistanciaPiscina { get; set; }
        public string DistanciaBar { get; set; }
        public string DistanciaEntrada { get; set; }

        public bool TieneAgua { get; set; }
        public bool TieneLuz { get; set; }
        public bool TieneDesague { get; set; }
        public bool TieneSetos { get; set; }
        public bool TieneSombra { get; set; }

        public string TipoVisible
        {
            get { return GestorIdiomas.TraducirTipoParcela(Tipo); }
        }

        public string TituloVisible
        {
            get { return GestorIdiomas.ObtenerFormato("LocAlojTituloParcelaFmt", Codigo); }
        }

        public string ZonaVisible
        {
            get { return GestorIdiomas.TraducirDato(Zona); }
        }

        public string DistanciaAseosVisible
        {
            get { return GestorIdiomas.TraducirDistancia(DistanciaAseos); }
        }

        public string DistanciaPiscinaVisible
        {
            get { return GestorIdiomas.TraducirDistancia(DistanciaPiscina); }
        }

        public string DistanciaBarVisible
        {
            get { return GestorIdiomas.TraducirDistancia(DistanciaBar); }
        }

        public string DistanciaEntradaVisible
        {
            get { return GestorIdiomas.TraducirDistancia(DistanciaEntrada); }
        }

        public string Resumen
        {
            get
            {
                return TipoVisible + " · " + Tamano + " m² · " + ZonaVisible;
            }
        }
    }
}
