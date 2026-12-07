
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Eventos
{
    public partial class ventana_principal : Window
    {
        // CONTROLES DE LOS MÓDULOS

        private control_reservas vistaReservas;
        private control_alojamientos vistaAlojamientos;
        private control_disponibilidad vistaDisponibilidad;
        private control_guias vistaGuias;
        private control_actividades vistaActividades;
        private control_configuracion vistaConfiguracion;
        private control_ayuda vistaAyuda;
        private string claveEstadoActual = "LocNavInicio";
        private bool menuLateralVisible = true;

        public ventana_principal()
        {
            InitializeComponent();

            MostrarInicio();
            OnPerfilCambiado();
            ActualizarEstadoMenuLateral();

            GestorIdiomas.IdiomaCambiado += OnIdiomaCambiado;
            GestorSesion.PerfilCambiado += OnPerfilCambiado;
            Closed += (s, e) =>
            {
                GestorIdiomas.IdiomaCambiado -= OnIdiomaCambiado;
                GestorSesion.PerfilCambiado -= OnPerfilCambiado;
            };
        }

        private void OnIdiomaCambiado()
        {
            if (txtEstado != null && !string.IsNullOrEmpty(claveEstadoActual))
            {
                txtEstado.Text = GestorIdiomas.ObtenerTexto(claveEstadoActual);
            }

            OnPerfilCambiado();
            ActualizarEstadoMenuLateral();
        }

        private void OnPerfilCambiado()
        {
            if (txtUsuarioCabecera != null)
            {
                txtUsuarioCabecera.Text = GestorSesion.NombreMostrar;
            }

            if (fotoUsuarioCabecera != null && iconoUsuarioCabecera != null && imagenUsuarioCabecera != null)
            {
                BitmapImage img = GestorSesion.CargarImagenPerfil();
                if (img != null)
                {
                    imagenUsuarioCabecera.ImageSource = img;
                    fotoUsuarioCabecera.Visibility = Visibility.Visible;
                    iconoUsuarioCabecera.Visibility = Visibility.Collapsed;
                }
                else
                {
                    imagenUsuarioCabecera.ImageSource = null;
                    fotoUsuarioCabecera.Visibility = Visibility.Collapsed;
                    iconoUsuarioCabecera.Visibility = Visibility.Visible;
                }
            }
        }

        // ======================================
        // MOSTRAR LA PÁGINA DE INICIO
        // ======================================

        private void MostrarInicio()
        {
            btnInicio.IsChecked = true;

            panelInicio.Visibility = Visibility.Visible;

            contenidoPrincipal.Visibility =
                Visibility.Collapsed;

            panelInicio.ScrollToTop();

            claveEstadoActual = "LocNavInicio";
            txtEstado.Text = GestorIdiomas.ObtenerTexto(claveEstadoActual);
        }

        private void btnInicio_Click(
            object sender, RoutedEventArgs e)
        {
            MostrarInicio();
        }

        // ======================================
        // MOSTRAR CONTENIDO EN LA ZONA CENTRAL
        // ======================================

        private void MostrarContenido(
            RadioButton boton,
            UIElement contenido,
            string seccion)
        {
            boton.IsChecked = true;

            panelInicio.Visibility =
                Visibility.Collapsed;

            contenidoPrincipal.Content = contenido;

            contenidoPrincipal.Visibility =
                Visibility.Visible;

            claveEstadoActual = seccion;
            txtEstado.Text = GestorIdiomas.ObtenerTexto(claveEstadoActual);
        }

        // ======================================
        // VISTA PROVISIONAL DE OTROS MÓDULOS
        // ======================================

        private void MostrarSeccion(
            RadioButton boton,
            string titulo,
            string descripcion,
            Action abrirVentana)
        {
            StackPanel panel = new StackPanel();

            panel.Margin = new Thickness(30);

            TextBlock textoTitulo = new TextBlock
            {
                Text = titulo,

                FontWeight = FontWeights.Bold,

                Foreground = GestorTemas.ObtenerBrush("ThemeTextPrimary")
            };
            textoTitulo.SetResourceReference(TextBlock.FontSizeProperty, "FontSize30");

            TextBlock textoDescripcion = new TextBlock
            {
                Text = descripcion,

                TextWrapping = TextWrapping.Wrap,

                Foreground = GestorTemas.ObtenerBrush("ThemeTextSecondary"),

                Margin = new Thickness(0, 10, 0, 25)
            };
            textoDescripcion.SetResourceReference(TextBlock.FontSizeProperty, "FontSize16");

            panel.Children.Add(textoTitulo);

            panel.Children.Add(textoDescripcion);

            Border tarjeta = new Border
            {
                Background = GestorTemas.ObtenerBrush("ThemeSurface"),

                BorderBrush = GestorTemas.ObtenerBrush("ThemeBorder"),

                BorderThickness = new Thickness(1),

                CornerRadius = new CornerRadius(12),

                Padding = new Thickness(25)
            };

            StackPanel contenido = new StackPanel();

            TextBlock textoInformacion = new TextBlock
            {
                Text = abrirVentana != null
                    ? GestorIdiomas.ObtenerTexto("LocShellSeccionHerramientas")
                    : GestorIdiomas.ObtenerTexto("LocShellSeccionPendiente"),

                TextWrapping = TextWrapping.Wrap,

                Foreground = GestorTemas.ObtenerBrush("ThemeTextPrimary")
            };
            textoInformacion.SetResourceReference(TextBlock.FontSizeProperty, "FontSize16");

            contenido.Children.Add(textoInformacion);

            if (abrirVentana != null)
            {
                Button botonAbrir = new Button
                {
                    Content = GestorIdiomas.ObtenerTexto("LocShellAbrirGestion"),

                    Background = GestorTemas.ObtenerBrush("ThemeAccent"),

                    Foreground = GestorTemas.ObtenerBrush("ThemeAccentFg"),

                    FontWeight = FontWeights.SemiBold,

                    Padding = new Thickness(20, 12, 20, 12),

                    BorderThickness = new Thickness(0),

                    HorizontalAlignment =
                        HorizontalAlignment.Left,

                    Margin = new Thickness(0, 20, 0, 0),

                    Cursor =
                        System.Windows.Input.Cursors.Hand
                };
                botonAbrir.SetResourceReference(Control.FontSizeProperty, "FontSize14");

                botonAbrir.Click += (s, e) =>
                {
                    abrirVentana();
                };

                contenido.Children.Add(botonAbrir);
            }

            tarjeta.Child = contenido;

            panel.Children.Add(tarjeta);

            MostrarContenido(boton, panel, titulo);
        }

        // ======================================
        // RESERVAS - MÓDULO INTEGRADO
        // ======================================

        private void btnReservas_Click(
            object sender, RoutedEventArgs e)
        {
            if (vistaReservas == null)
            {
                vistaReservas = new control_reservas();
            }

            MostrarContenido(
                btnReservas,
                vistaReservas,
                "LocResTitulo");
        }

        // ======================================
        // ALOJAMIENTOS
        // ======================================

        private void btnAlojamientos_Click(object sender, RoutedEventArgs e)
        {
            if (vistaAlojamientos == null)
            {
                vistaAlojamientos = new control_alojamientos();
            }

            MostrarContenido(
                btnAlojamientos,
                vistaAlojamientos,
                "LocAlojTitulo");
        }

        // ======================================
        // DISPONIBILIDAD
        // ======================================

        private void btnDisponibilidad_Click(
            object sender, RoutedEventArgs e)
        {
            if (vistaDisponibilidad == null)
            {
                vistaDisponibilidad =
                    new control_disponibilidad();
                vistaDisponibilidad.DiaLibreSeleccionado += OnDiaLibreSeleccionado;
            }

            MostrarContenido(
                btnDisponibilidad,
                vistaDisponibilidad,
                "LocDispTitulo");
        }

        private void OnDiaLibreSeleccionado(
            string codigoAlojamiento,
            DateTime fechaEntrada)
        {
            if (vistaReservas == null)
            {
                vistaReservas = new control_reservas();
            }

            MostrarContenido(
                btnReservas,
                vistaReservas,
                "LocResTitulo");

            vistaReservas.PrepararReservaDesdeDisponibilidad(
                codigoAlojamiento,
                fechaEntrada);
        }

        // ======================================
        // GUÍAS Y MONITORES
        // ======================================

        private void btnEmpleados_Click(
            object sender, RoutedEventArgs e)
        {
            if (vistaGuias == null)
            {
                vistaGuias = new control_guias();
            }

            MostrarContenido(
                btnEmpleados,
                vistaGuias,
                "LocGuiasTitulo");
        }

        // ======================================
        // ACTIVIDADES
        // ======================================

        private void btnActividades_Click(
            object sender, RoutedEventArgs e)
        {
            if (vistaActividades == null)
            {
                vistaActividades = new control_actividades();
            }

            MostrarContenido(
                btnActividades,
                vistaActividades,
                "LocActTitulo");
        }

        // ======================================
        // CONFIGURACIÓN
        // ======================================

        private void btnConfiguracion_Click(
            object sender, RoutedEventArgs e)
        {
            if (vistaConfiguracion == null)
            {
                vistaConfiguracion =
                    new control_configuracion();
            }

            MostrarContenido(
                btnConfiguracion,
                vistaConfiguracion,
                "LocCfgTitulo");
        }

        // ======================================
        // AYUDA
        // ======================================

        private void btnAyuda_Click(
            object sender, RoutedEventArgs e)
        {
            if (vistaAyuda == null)
            {
                vistaAyuda = new control_ayuda();
            }

            MostrarContenido(
                btnAyuda,
                vistaAyuda,
                "LocNavAyuda");
        }

        private void btnToggleMenu_Click(
            object sender, RoutedEventArgs e)
        {
            menuLateralVisible = !menuLateralVisible;
            ActualizarEstadoMenuLateral();
        }

        private void ActualizarEstadoMenuLateral()
        {
            if (panelMenuLateral != null)
            {
                panelMenuLateral.Visibility = menuLateralVisible
                    ? Visibility.Visible
                    : Visibility.Collapsed;
            }

            if (colMenuLateral != null)
            {
                colMenuLateral.Width = menuLateralVisible
                    ? new GridLength(265)
                    : new GridLength(0);
            }

            if (btnToggleMenu != null)
            {
                string tip = GestorIdiomas.ObtenerTexto(
                    menuLateralVisible ? "LocTipOcultarMenu" : "LocTipMostrarMenu");
                btnToggleMenu.ToolTip = tip;
                System.Windows.Automation.AutomationProperties.SetName(btnToggleMenu, tip);
            }
        }

        private void VentanaPrincipal_PreviewKeyDown(
            object sender,
            System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.F1)
            {
                btnAyuda_Click(this, new RoutedEventArgs());
                e.Handled = true;
            }
            else if (e.Key == System.Windows.Input.Key.M &&
                     System.Windows.Input.Keyboard.Modifiers == System.Windows.Input.ModifierKeys.Control)
            {
                btnToggleMenu_Click(this, new RoutedEventArgs());
                e.Handled = true;
            }
        }

        // ======================================
        // CERRAR SESIÓN
        // ======================================

        private void btnCerrarSesion_Click(
            object sender, RoutedEventArgs e)
        {
            MessageBoxResult respuesta = MessageBox.Show(
                this,
                GestorIdiomas.ObtenerTexto("LocShellCerrarSesionPregunta"),
                GestorIdiomas.ObtenerTexto("LocNavCerrarSesion"),
                MessageBoxButton.YesNo,
                MessageBoxImage.Question,
                MessageBoxResult.No);

            if (respuesta == MessageBoxResult.Yes)
            {
                MainWindow inicioSesion = new MainWindow();

                Application.Current.MainWindow = inicioSesion;

                inicioSesion.Show();

                Close();
            }
        }
    }
}
