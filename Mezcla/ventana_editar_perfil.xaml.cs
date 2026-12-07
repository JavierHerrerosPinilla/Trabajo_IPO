using System.Windows;
using System.Windows.Controls;

namespace Eventos
{
    public partial class ventana_editar_perfil : Window
    {
        public ventana_editar_perfil()
        {
            InitializeComponent();

            txtNombreCompleto.Text = GestorSesion.NombreMostrar;
            txtUsuario.Text = GestorSesion.Usuario;

            Loaded += (s, e) =>
            {
                txtNombreCompleto.Focus();
                txtNombreCompleto.SelectAll();
            };
        }

        private void MostrarError(string mensaje, Control campo)
        {
            txtError.Text = mensaje;
            txtError.Visibility = Visibility.Visible;

            if (campo != null)
            {
                campo.Focus();
            }
        }

        private void btnGuardar_Click(object sender, RoutedEventArgs e)
        {
            txtError.Visibility = Visibility.Collapsed;

            string nombre = txtNombreCompleto.Text.Trim();
            string usuario = txtUsuario.Text.Trim();

            if (string.IsNullOrWhiteSpace(nombre))
            {
                MostrarError(GestorIdiomas.ObtenerTexto("LocPerfilErrNombre"), txtNombreCompleto);
                return;
            }

            if (string.IsNullOrWhiteSpace(usuario))
            {
                MostrarError(GestorIdiomas.ObtenerTexto("LocPerfilErrUsuario"), txtUsuario);
                return;
            }

            if (usuario.Contains(" "))
            {
                MostrarError(GestorIdiomas.ObtenerTexto("LocPerfilErrUsuarioEspacios"), txtUsuario);
                return;
            }

            GestorSesion.ActualizarPerfil(nombre, usuario);

            DialogResult = true;
            Close();
        }
    }
}
