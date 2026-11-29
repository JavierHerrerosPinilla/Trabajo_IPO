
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
    }
}

