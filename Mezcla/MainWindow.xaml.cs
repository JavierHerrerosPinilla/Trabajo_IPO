using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Eventos
{
    public partial class MainWindow : Window
    {
        // ==========================================
        // DATOS DE ACCESO DE PRUEBA (GESTOR SESIÓN)
        // ==========================================

        private bool sesionIniciada = false;

        private bool contrasenaVisible = false;

        private bool sincronizandoContrasena = false;

        // ==========================================
        // COLORES DE LA INTERFAZ
        // ==========================================

        private Brush colorVerde =>
            GestorTemas.ObtenerBrush("ThemeAccent");

        private Brush colorVerdeSuave =>
            GestorTemas.ObtenerBrush("ThemeSuccessSoft");

        private Brush colorRojo =>
            GestorTemas.ObtenerBrush("ThemeDanger");

        private Brush colorRojoSuave =>
            GestorTemas.ObtenerBrush("ThemeDangerSoft");

        private Brush colorBordeNormal =>
            GestorTemas.ObtenerBrush("ThemeInputBorder");

        private Brush colorTextoSecundario =>
            GestorTemas.ObtenerBrush("ThemeTextSecondary");

        // ==========================================
        // IMÁGENES DEL AVATAR
        // ==========================================

        private BitmapImage imagOriginal =
            new BitmapImage(new Uri(
                "/imagenes/cabaña1.png",
                UriKind.Relative));

        private BitmapImage imagRollOver =
            new BitmapImage(new Uri(
                "/imagenes/cabaña2.png",
                UriKind.Relative));

        // ==========================================
        // CONSTRUCTOR
        // ==========================================

        public MainWindow()
        {
            InitializeComponent();

            Loaded += (sender, e) =>
            {
                txtUsuario.Focus();
            };
        }

        // ==========================================
        // PULSAR ENTER DESDE EL USUARIO
        // ==========================================

        private void txtUsuario_keydown(
            object sender,
            KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                // Pasar a la contraseña sin bloquear
                // ni obligar a validar el usuario.

                if (contrasenaVisible)
                {
                    txtContrasenaVisible.Focus();
                }
                else
                {
                    passContrasena.Focus();
                }

                e.Handled = true;
            }
        }

        // ==========================================
        // MODIFICAR EL USUARIO
        // ==========================================

        private void txtUsuario_TextChanged(
            object sender,
            TextChangedEventArgs e)
        {
            if (imgCheckUsuario == null ||
                lblEstado == null)
            {
                return;
            }

            ReiniciarCampo(
                txtUsuario,
                imgCheckUsuario);

            MostrarEstadoNormal();

            // No se bloquea ni se borra
            // la contraseña al modificar el usuario.
        }

        // ==========================================
        // MODIFICAR LA CONTRASEÑA OCULTA
        // ==========================================

        private void passContrasena_PasswordChanged(
            object sender,
            RoutedEventArgs e)
        {
            if (sincronizandoContrasena ||
                txtContrasenaVisible == null ||
                imgCheckContrasena == null ||
                lblEstado == null)
            {
                return;
            }

            sincronizandoContrasena = true;

            txtContrasenaVisible.Text =
                passContrasena.Password;

            sincronizandoContrasena = false;

            ReiniciarValidacionContrasena();

            MostrarEstadoNormal();
        }

        // ==========================================
        // MODIFICAR LA CONTRASEÑA VISIBLE
        // ==========================================

        private void txtContrasenaVisible_TextChanged(
            object sender,
            TextChangedEventArgs e)
        {
            if (sincronizandoContrasena ||
                passContrasena == null ||
                imgCheckContrasena == null ||
                lblEstado == null)
            {
                return;
            }

            sincronizandoContrasena = true;

            passContrasena.Password =
                txtContrasenaVisible.Text;

            sincronizandoContrasena = false;

            ReiniciarValidacionContrasena();

            MostrarEstadoNormal();
        }

        // ==========================================
        // PULSAR ENTER DESDE LA CONTRASEÑA
        // ==========================================

        private void passContrasena_KeyDown(
            object sender,
            KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                e.Handled = true;

                IniciarSesion();
            }
        }

        // ==========================================
        // MOSTRAR Y OCULTAR CONTRASEÑA
        // ==========================================

        private void btnMostrarContrasena_Click(
            object sender,
            RoutedEventArgs e)
        {
            contrasenaVisible = !contrasenaVisible;

            if (contrasenaVisible)
            {
                // Mostrar contraseña

                passContrasena.Visibility =
                    Visibility.Collapsed;

                txtContrasenaVisible.Visibility =
                    Visibility.Visible;

                iconoContrasena.Text = "\uED1A";

                btnMostrarContrasena.ToolTip =
                    GestorIdiomas.ObtenerTexto("LocLoginOcultarPass");

                System.Windows.Automation.AutomationProperties
                    .SetName(
                        btnMostrarContrasena,
                        GestorIdiomas.ObtenerTexto("LocLoginOcultarPass"));

                txtContrasenaVisible.Focus();

                txtContrasenaVisible.CaretIndex =
                    txtContrasenaVisible.Text.Length;
            }
            else
            {
                // Ocultar contraseña

                txtContrasenaVisible.Visibility =
                    Visibility.Collapsed;

                passContrasena.Visibility =
                    Visibility.Visible;

                iconoContrasena.Text = "\uE7B3";

                btnMostrarContrasena.ToolTip =
                    GestorIdiomas.ObtenerTexto("LocLoginMostrarPass");

                System.Windows.Automation.AutomationProperties
                    .SetName(
                        btnMostrarContrasena,
                        GestorIdiomas.ObtenerTexto("LocLoginMostrarPass"));

                passContrasena.Focus();
            }
        }

        // ==========================================
        // BOTÓN INICIAR SESIÓN
        // ==========================================

        private void btnLogin_Click(
            object sender,
            RoutedEventArgs e)
        {
            IniciarSesion();
        }

        // ==========================================
        // VALIDAR LOS DATOS E INICIAR SESIÓN
        // ==========================================

        private void IniciarSesion()
        {
            if (sesionIniciada)
                return;

            bool usuarioCorrecto =
                ComprobarEntrada(
                    txtUsuario.Text,
                    GestorSesion.Usuario,
                    txtUsuario,
                    imgCheckUsuario);

            bool contrasenaCorrecta =
                ComprobarEntrada(
                    passContrasena.Password,
                    GestorSesion.Contrasena,
                    passContrasena,
                    imgCheckContrasena);

            // Aplicar el mismo aspecto al campo
            // de contraseña visible.

            AplicarEstiloValidacion(
                txtContrasenaVisible,
                contrasenaCorrecta);

            // ======================================
            // DATOS CORRECTOS
            // ======================================

            if (usuarioCorrecto &&
                contrasenaCorrecta)
            {
                lblEstado.Content =
                    GestorIdiomas.ObtenerTexto("LocLoginOk");

                lblEstado.Foreground =
                    colorVerde;

                GestorSesion.RegistrarAcceso();

                // Crear la ventana principal

                ventana_principal ventana =
                    new ventana_principal();

                Application.Current.MainWindow =
                    ventana;

                sesionIniciada = true;

                ventana.Show();

                this.Close();

                return;
            }

            // ======================================
            // CAMPOS VACÍOS
            // ======================================

            lblEstado.Foreground = colorRojo;

            if (string.IsNullOrWhiteSpace(
                    txtUsuario.Text) &&
                string.IsNullOrWhiteSpace(
                    passContrasena.Password))
            {
                lblEstado.Content =
                    GestorIdiomas.ObtenerTexto("LocLoginVaciosAmbos");

                txtUsuario.Focus();

                return;
            }

            if (string.IsNullOrWhiteSpace(
                txtUsuario.Text))
            {
                lblEstado.Content =
                    GestorIdiomas.ObtenerTexto("LocLoginVacioUsuario");

                txtUsuario.Focus();

                return;
            }

            if (string.IsNullOrWhiteSpace(
                passContrasena.Password))
            {
                lblEstado.Content =
                    GestorIdiomas.ObtenerTexto("LocLoginVacioPass");

                EnfocarContrasena();

                return;
            }

            // ======================================
            // DATOS INCORRECTOS
            // ======================================

            if (!usuarioCorrecto &&
                !contrasenaCorrecta)
            {
                lblEstado.Content =
                    GestorIdiomas.ObtenerTexto("LocLoginMalAmbos");

                txtUsuario.Focus();

                return;
            }

            if (!usuarioCorrecto)
            {
                lblEstado.Content =
                    GestorIdiomas.ObtenerTexto("LocLoginMalUsuario");

                txtUsuario.Focus();

                return;
            }

            if (!contrasenaCorrecta)
            {
                lblEstado.Content =
                    GestorIdiomas.ObtenerTexto("LocLoginMalPass");

                EnfocarContrasena();
            }
        }

        // ==========================================
        // COMPROBAR UN CAMPO
        // ==========================================

        private bool ComprobarEntrada(
            string valorIntroducido,
            string valorValido,
            Control componenteEntrada,
            TextBlock iconoFeedback)
        {
            bool valido =
                !string.IsNullOrWhiteSpace(
                    valorIntroducido)
                && valorIntroducido.Equals(
                    valorValido);

            AplicarEstiloValidacion(
                componenteEntrada,
                valido);

            if (valido)
            {
                // Icono de confirmación

                iconoFeedback.Text = "\uE73E";

                iconoFeedback.Foreground =
                    colorVerde;
            }
            else
            {
                // Icono de error

                iconoFeedback.Text = "\uE711";

                iconoFeedback.Foreground =
                    colorRojo;
            }

            return valido;
        }

        // ==========================================
        // COLORES DE VALIDACIÓN
        // ==========================================

        private void AplicarEstiloValidacion(
            Control componente,
            bool valido)
        {
            componente.BorderThickness =
                new Thickness(1.5);

            if (valido)
            {
                componente.BorderBrush =
                    colorVerde;

                componente.Background =
                    colorVerdeSuave;
            }
            else
            {
                componente.BorderBrush =
                    colorRojo;

                componente.Background =
                    colorRojoSuave;
            }
        }

        // ==========================================
        // RESTABLECER ASPECTO DE UN CAMPO
        // ==========================================

        private void ReiniciarCampo(
            Control componente,
            TextBlock iconoFeedback)
        {
            componente.BorderBrush =
                colorBordeNormal;

            componente.Background =
                GestorTemas.ObtenerBrush("ThemeInputBg");

            componente.BorderThickness =
                new Thickness(1);

            iconoFeedback.Text = "";
        }

        // ==========================================
        // RESTABLECER CONTRASEÑA
        // ==========================================

        private void ReiniciarValidacionContrasena()
        {
            ReiniciarCampo(
                passContrasena,
                imgCheckContrasena);

            ReiniciarCampo(
                txtContrasenaVisible,
                imgCheckContrasena);
        }

        // ==========================================
        // MENSAJE NORMAL DE LA BARRA INFERIOR
        // ==========================================

        private void MostrarEstadoNormal()
        {
            lblEstado.Content =
                GestorIdiomas.ObtenerTexto("LocLoginEstadoInicial");

            lblEstado.Foreground =
                colorTextoSecundario;
        }

        // ==========================================
        // ENFOCAR EL CAMPO DE CONTRASEÑA
        // ==========================================

        private void EnfocarContrasena()
        {
            if (contrasenaVisible)
            {
                txtContrasenaVisible.Focus();
            }
            else
            {
                passContrasena.Focus();
            }
        }

        // ==========================================
        // OLVIDO DE CONTRASEÑA
        // ==========================================

        private void btnOlvidoContrasena_Click(
            object sender,
            RoutedEventArgs e)
        {
            MessageBox.Show(
                this,
                GestorIdiomas.ObtenerTexto("LocLoginRecupMsg"),
                GestorIdiomas.ObtenerTexto("LocLoginRecupTitulo"),
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        // ==========================================
        // CAMBIO DE IMAGEN DEL AVATAR
        // ==========================================

        private void imgAvatar_MouseEnter(
            object sender,
            MouseEventArgs e)
        {
            imgAvatar.Source =
                imagRollOver;
        }

        private void imgAvatar_MouseLeave(
            object sender,
            MouseEventArgs e)
        {
            imgAvatar.Source =
                imagOriginal;
        }

        // ==========================================
        // CIERRE DE LA APLICACIÓN
        // ==========================================

        private void VentanaPrincipal_Closing(
            object sender,
            System.ComponentModel.CancelEventArgs e)
        {
            if (!sesionIniciada)
            {
                MessageBox.Show(
                    this,
                    GestorIdiomas.ObtenerTexto("LocLoginDespedidaMsg"),
                    GestorIdiomas.ObtenerTexto("LocLoginDespedidaTitulo"),
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }
    }
}