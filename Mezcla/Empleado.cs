
namespace Eventos
{
    public class Empleado
    {
        public string Codigo { get; set; }

        public string Nombre { get; set; }
        public string Apellidos { get; set; }

        public string Funcion { get; set; }

        public string Telefono { get; set; }
        public string Email { get; set; }

        public string Idiomas { get; set; }
        public string Formacion { get; set; }

        public string Disponibilidad { get; set; }
        public string Restricciones { get; set; }

        public string Foto { get; set; }

        public string NombreCompleto
        {
            get
            {
                return Nombre + " " + Apellidos;
            }
        }

        public string FuncionVisible
        {
            get { return GestorIdiomas.TraducirFuncionGuia(Funcion); }
        }

        public string DisponibilidadVisible
        {
            get { return GestorIdiomas.TraducirDisponibilidadGuia(Disponibilidad); }
        }

        public string IdiomasVisibles
        {
            get { return GestorIdiomas.TraducirListaIdiomas(Idiomas); }
        }

        public string FormacionVisible
        {
            get { return GestorIdiomas.TraducirDato(Formacion); }
        }

        public string RestriccionesVisibles
        {
            get { return GestorIdiomas.TraducirDato(Restricciones); }
        }
    }
}

