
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

        public string Resumen
        {
            get
            {
                return Tipo + " · " + Tamano + " m² · " + Zona;
            }
        }
    }
}
