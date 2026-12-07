using System.Windows;
using System.Windows.Controls;

namespace Eventos
{
    public partial class ventana_cambiar_contrasena : Window
    {
        public ventana_cambiar_contrasena()
        {
            InitializeComponent();

            Loaded += (s, e) => passActual.Focus();
        }

        private void chkMostrarContrasenas_Changed(object sender, RoutedEventArgs e)
        {
            bool mostrar = chkMostrarContrasenas.IsChecked == true;

            SincronizarCampo(passActual, txtActualVisible, mostrar);
            SincronizarCampo(passNueva, txtNuevaVisible, mostrar);
            SincronizarCampo(passConfirmar, txtConfirmarVisible, mostrar);
        }

        private static void SincronizarCampo(PasswordBox oculto, TextBox visible, bool mostrar)
        {
            if (mostrar)
            {
                visible.Text = oculto.Password;
                oculto.Visibility = Visibility.Collapsed;
                visible.Visibility = Visibility.Visible;
            }
            else
            {
                oculto.Password = visible.Text;
                visible.Visibility = Visibility.Collapsed;
                oculto.Visibility = Visibility.Visible;
            }
        }

        private string ObtenerValor(PasswordBox oculto, TextBox visible)
        {
            return chkMostrarContrasenas.IsChecked == true ? visible.Text : oculto.Password;
        }

        private Control ObtenerControlActivo(PasswordBox oculto, TextBox visible)
        {
            return chkMostrarContrasenas.IsChecked == true ? (Control)visible : oculto;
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

            string actual = ObtenerValor(passActual, txtActualVisible);
            string nueva = ObtenerValor(passNueva, txtNuevaVisible);
            string confirmar = ObtenerValor(passConfirmar, txtConfirmarVisible);

            if (string.IsNullOrWhiteSpace(actual))
            {
                MostrarError(
                    GestorIdiomas.ObtenerTexto("LocPassErrActualVacia"),
                    ObtenerControlActivo(passActual, txtActualVisible));
                return;
            }

            if (!string.Equals(actual, GestorSesion.Contrasena))
            {
                MostrarError(
                    GestorIdiomas.ObtenerTexto("LocPassErrActualIncorrecta"),
                    ObtenerControlActivo(passActual, txtActualVisible));
                return;
            }

            if (string.IsNullOrWhiteSpace(nueva))
            {
                MostrarError(
                    GestorIdiomas.ObtenerTexto("LocPassErrNuevaVacia"),
                    ObtenerControlActivo(passNueva, txtNuevaVisible));
                return;
            }

            if (nueva.Length < 4)
            {
                MostrarError(
                    GestorIdiomas.ObtenerTexto("LocPassErrLongitud"),
                    ObtenerControlActivo(passNueva, txtNuevaVisible));
                return;
            }

            if (string.Equals(nueva, actual))
            {
                MostrarError(
                    GestorIdiomas.ObtenerTexto("LocPassErrIgual"),
                    ObtenerControlActivo(passNueva, txtNuevaVisible));
                return;
            }

            if (!string.Equals(nueva, confirmar))
            {
                MostrarError(
                    GestorIdiomas.ObtenerTexto("LocPassErrNoCoincide"),
                    ObtenerControlActivo(passConfirmar, txtConfirmarVisible));
                return;
            }

            GestorSesion.CambiarContrasena(nueva);

            DialogResult = true;
            Close();
        }
    }
}
