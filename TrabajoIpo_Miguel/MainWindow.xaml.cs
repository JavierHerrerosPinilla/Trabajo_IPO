
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Eventos
{
    public partial class MainWindow : Window
    {
        // Imágenes de feedback
        private BitmapImage imagCheck =
            new BitmapImage(new Uri(
                "/imagenes/check.png", UriKind.Relative));

        private BitmapImage imagCross =
            new BitmapImage(new Uri(
                "/imagenes/cross.png", UriKind.Relative));

        // Datos de acceso de prueba
        private string usuario = "admin";
        private string password = "ipo1";

        private bool sesionIniciada = false;

        // Imágenes del avatar
        private BitmapImage imagOriginal =
            new BitmapImage(new Uri(
                "/imagenes/cabaña1.png", UriKind.Relative));

        private BitmapImage imagRollOver =
            new BitmapImage(new Uri(
                "/imagenes/cabaña2.png", UriKind.Relative));

        public MainWindow()
        {
            InitializeComponent();
            txtUsuario.Focus();
        }

        // Validación del usuario al pulsar Enter
        private void txtUsuario_keydown(
            object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                if (ComprobarEntrada(
                    txtUsuario.Text,
                    usuario,
                    txtUsuario,
                    imgCheckUsuario))
                {
                    lblEstado.Content =
                        "Usuario correcto. Introduzca la contraseña.";

                    lblEstado.Foreground = Brushes.DarkGreen;

                    passContrasena.IsEnabled = true;
                    passContrasena.Focus();
                }
                else
                {
                    lblEstado.Content =
                        "Usuario incorrecto. Inténtelo de nuevo.";

                    lblEstado.Foreground = Brushes.Red;

                    passContrasena.IsEnabled = false;
                }

                e.Handled = true;
            }
        }

        // Reiniciar la validación si cambia el usuario
        private void txtUsuario_TextChanged(
            object sender, TextChangedEventArgs e)
        {
            if (imgCheckUsuario == null ||
                passContrasena == null ||
                imgCheckContrasena == null ||
                lblEstado == null)
                return;

            txtUsuario.BorderBrush = Brushes.Gray;
            txtUsuario.Background = Brushes.White;

            imgCheckUsuario.Source = null;

            passContrasena.IsEnabled = false;
            passContrasena.Clear();

            passContrasena.BorderBrush = Brushes.Gray;
            passContrasena.Background = Brushes.White;

            imgCheckContrasena.Source = null;

            lblEstado.Content = "Pulse Enter para validar el usuario.";
            lblEstado.Foreground = Brushes.Black;
        }

        // Validación de contraseña al soltar una tecla
        private void passContrasena_KeyUp(
            object sender, KeyEventArgs e)
        {
            bool correcta = ComprobarEntrada(
                passContrasena.Password,
                password,
                passContrasena,
                imgCheckContrasena);

            if (correcta)
            {
                lblEstado.Content =
                    "Contraseña correcta. Puede iniciar sesión.";

                lblEstado.Foreground = Brushes.DarkGreen;

                btnLogin.Focus();
            }
            else
            {
                lblEstado.Content =
                    "Contraseña incorrecta.";

                lblEstado.Foreground = Brushes.Red;
            }
        }

        // Botón de inicio de sesión

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            bool usuarioCorrecto = ComprobarEntrada(
                txtUsuario.Text,
                usuario,
                txtUsuario,
                imgCheckUsuario);

            bool contrasenaCorrecta = ComprobarEntrada(
                passContrasena.Password,
                password,
                passContrasena,
                imgCheckContrasena);

            if (usuarioCorrecto && contrasenaCorrecta)
            {
                lblEstado.Content = "Inicio de sesión correcto.";
                lblEstado.Foreground = Brushes.DarkGreen;

                // Crear la ventana principal
                ventana_principal ventana = new ventana_principal();

                // Mantener la aplicación abierta al cerrar el login
                Application.Current.MainWindow = ventana;

                // Mostrar la nueva ventana
                ventana.Show();

                sesionIniciada = true;
                // Cerrar la ventana de inicio de sesión
                this.Close();
            }
            else
            {
                lblEstado.Content = "Revise los datos de acceso.";
                lblEstado.Foreground = Brushes.Red;
            }
        }


        // Método reutilizable de validación
        private bool ComprobarEntrada(
            string valorIntroducido,
            string valorValido,
            Control componenteEntrada,
            Image imagenFeedBack)
        {
            bool valido =
                !string.IsNullOrWhiteSpace(valorIntroducido)
                && valorIntroducido.Equals(valorValido);

            componenteEntrada.BorderThickness =
                new Thickness(2);

            if (valido)
            {
                // Feedback correcto: verde
                componenteEntrada.BorderBrush = Brushes.Green;
                componenteEntrada.Background = Brushes.LightGreen;

                imagenFeedBack.Source = imagCheck;
            }
            else
            {
                // Feedback incorrecto: rojo
                componenteEntrada.BorderBrush = Brushes.Red;
                componenteEntrada.Background = Brushes.LightCoral;

                imagenFeedBack.Source = imagCross;
            }

            return valido;
        }

        // Cambio de avatar al entrar con el ratón
        private void imgAvatar_MouseEnter(
            object sender, MouseEventArgs e)
        {
            imgAvatar.Source = imagRollOver;
        }

        // Restaurar avatar
        private void imgAvatar_MouseLeave(
            object sender, MouseEventArgs e)
        {
            imgAvatar.Source = imagOriginal;
        }

        // Coordenadas del ratón
        private void pnlDisenoPrincipal_MouseDown(
            object sender, MouseButtonEventArgs e)
        {
            // No sobrescribimos los mensajes de validación
            // al hacer clic en los controles.
            if (e.OriginalSource is Grid ||
                e.OriginalSource is Rectangle)
            {
                Point posicion = e.GetPosition(this);

                lblEstado.Content =
                    "Coordenadas: [" +
                    posicion.X.ToString("F0") + ", " +
                    posicion.Y.ToString("F0") + "]";
            }
        }

        // Cierre de la aplicación
        private void VentanaPrincipal_Closing(
            object sender,
            System.ComponentModel.CancelEventArgs e)
        {
            if (!sesionIniciada)
            {
                MessageBox.Show(
                    "Gracias por usar Valle Verde.",
                    "Despedida",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }
    }
}

