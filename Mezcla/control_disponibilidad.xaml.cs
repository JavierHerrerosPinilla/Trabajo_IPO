
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Eventos
{
    public partial class control_disponibilidad : UserControl
    {
        private DateTime fechaInicio = DateTime.Today;

        private List<AlojamientoCalendario> alojamientos =
            new List<AlojamientoCalendario>();

        private CultureInfo cultura => GestorIdiomas.CulturaActual;

        public event Action<string, DateTime> DiaLibreSeleccionado;

        private bool inicializando = true;

        public control_disponibilidad()
        {
            InitializeComponent();

            CargarAlojamientos();

            dpFechaInicio.SelectedDate = fechaInicio;

            cmbTipoAlojamiento.SelectedIndex = 0;

            cmbCategoriaParcela.SelectedIndex = 0;

            inicializando = false;

            Loaded += (s, e) =>
            {
                GestorTemas.TemaCambiado -= OnTemaCambiado;
                GestorTemas.TemaCambiado += OnTemaCambiado;
                GestorIdiomas.IdiomaCambiado -= OnIdiomaCambiado;
                GestorIdiomas.IdiomaCambiado += OnIdiomaCambiado;
                OnIdiomaCambiado();
            };
            Unloaded += (s, e) =>
            {
                GestorTemas.TemaCambiado -= OnTemaCambiado;
                GestorIdiomas.IdiomaCambiado -= OnIdiomaCambiado;
            };

            ActualizarCalendario();
        }

        private void OnTemaCambiado()
        {
            ActualizarCalendario();
        }

        private void OnIdiomaCambiado()
        {
            bool anterior = inicializando;
            inicializando = true;
            try
            {
                GestorIdiomas.RefrescarCombo(cmbTipoAlojamiento);
                GestorIdiomas.RefrescarCombo(cmbCategoriaParcela);
            }
            finally
            {
                inicializando = anterior;
            }

            ActualizarCalendario();
        }

        // ==========================================
        // CARGAR ALOJAMIENTOS DE EJEMPLO
        // ==========================================

        private void CargarAlojamientos()
        {
            alojamientos.Add(new AlojamientoCalendario
            {
                Codigo = "P-01",
                Tipo = "Parcelas",
                Categoria = "Pequeñas"
            });

            alojamientos.Add(new AlojamientoCalendario
            {
                Codigo = "P-02",
                Tipo = "Parcelas",
                Categoria = "Pequeñas"
            });

            alojamientos.Add(new AlojamientoCalendario
            {
                Codigo = "M-01",
                Tipo = "Parcelas",
                Categoria = "Medianas"
            });

            alojamientos.Add(new AlojamientoCalendario
            {
                Codigo = "D-01",
                Tipo = "Parcelas",
                Categoria = "Deluxe"
            });

            alojamientos.Add(new AlojamientoCalendario
            {
                Codigo = "A-01",
                Tipo = "Parcelas",
                Categoria = "Autocaravana"
            });

            alojamientos.Add(new AlojamientoCalendario
            {
                Codigo = "B-01",
                Tipo = "Bungalows",
                Categoria = "Bungalow"
            });

            alojamientos.Add(new AlojamientoCalendario
            {
                Codigo = "B-02",
                Tipo = "Bungalows",
                Categoria = "Bungalow"
            });

            alojamientos.Add(new AlojamientoCalendario
            {
                Codigo = "B-03",
                Tipo = "Bungalows",
                Categoria = "Bungalow"
            });
        }

        // ==========================================
        // ACTUALIZAR CALENDARIO
        // ==========================================

        private void ActualizarCalendario()
        {
            if (inicializando || panelCalendario == null)
                return;

            panelCalendario.Children.Clear();

            DateTime fechaFin = fechaInicio.AddDays(6);

            txtRangoFechas.Text =
                fechaInicio.ToString("dd MMM", cultura)
                + " - "
                + fechaFin.ToString("dd MMM yyyy", cultura);

            // CABECERA DEL CALENDARIO

            Grid cabecera = CrearFila();

            cabecera.Background =
                GestorTemas.ObtenerBrush("ThemeSurfaceAlt");

            AgregarTexto(
                cabecera,
                GestorIdiomas.ObtenerTexto("LocDispColAlojamiento"),
                0,
                true);

            for (int dia = 0; dia < 7; dia++)
            {
                DateTime fecha =
                    fechaInicio.AddDays(dia);

                string texto =
                    fecha.ToString("ddd dd", cultura);

                AgregarTexto(
                    cabecera,
                    texto,
                    dia + 1,
                    true);
            }

            panelCalendario.Children.Add(cabecera);

            // APLICAR FILTROS

            IEnumerable<AlojamientoCalendario> filtrados =
                alojamientos;

            string tipo =
                ObtenerSeleccion(cmbTipoAlojamiento);

            if (tipo == "Parcelas" ||
                tipo == "Bungalows")
            {
                filtrados = filtrados.Where(
                    a => a.Tipo == tipo);
            }

            if (tipo == "Parcelas")
            {
                string categoria =
                    ObtenerSeleccion(cmbCategoriaParcela);

                if (categoria != "Todas")
                {
                    filtrados = filtrados.Where(
                        a => a.Categoria == categoria);
                }
            }

            List<AlojamientoCalendario> resultado =
                filtrados.ToList();

            // CREAR UNA FILA POR ALOJAMIENTO

            foreach (AlojamientoCalendario alojamiento
                     in resultado)
            {
                Grid fila = CrearFila();

                AgregarTexto(
                    fila,
                    alojamiento.Codigo,
                    0,
                    false);

                for (int dia = 0; dia < 7; dia++)
                {
                    DateTime fecha =
                        fechaInicio.AddDays(dia);

                    string estado =
                        ObtenerEstadoEjemplo(
                            alojamiento.Codigo,
                            fecha);

                    Button casilla = CrearCasilla(
                        alojamiento.Codigo,
                        fecha,
                        estado);

                    Grid.SetColumn(
                        casilla,
                        dia + 1);

                    fila.Children.Add(casilla);
                }

                panelCalendario.Children.Add(fila);
            }

            // MENSAJE SI NO HAY RESULTADOS

            if (resultado.Count == 0)
            {
                TextBlock mensaje = new TextBlock
                {
                    Text =
                        GestorIdiomas.ObtenerTexto("LocDispSinResultados"),

                    Margin = new Thickness(12),

                    Foreground = GestorTemas.ObtenerBrush("ThemeTextSecondary")
                };
                mensaje.SetResourceReference(TextBlock.FontSizeProperty, "FontSize14");

                panelCalendario.Children.Add(mensaje);
            }

            txtDetalleSeleccion.Text =
                GestorIdiomas.ObtenerTexto("LocDispInfoPrompt");
        }

        // ==========================================
        // CREAR FILA DEL CALENDARIO
        // ==========================================

        private Grid CrearFila()
        {
            Grid fila = new Grid
            {
                Margin = new Thickness(0, 0, 0, 4),

                Height = 46
            };

            // Primera columna: código del alojamiento

            fila.ColumnDefinitions.Add(
                new ColumnDefinition
                {
                    Width = new GridLength(110)
                });

            // Siete columnas para los días

            for (int i = 0; i < 7; i++)
            {
                fila.ColumnDefinitions.Add(
                    new ColumnDefinition
                    {
                        Width = new GridLength(
                            1,
                            GridUnitType.Star)
                    });
            }

            return fila;
        }

        // ==========================================
        // AGREGAR TEXTO A UNA FILA
        // ==========================================

        private void AgregarTexto(
            Grid fila,
            string texto,
            int columna,
            bool cabecera)
        {
            TextBlock bloque = new TextBlock
            {
                Text = texto,

                VerticalAlignment =
                    VerticalAlignment.Center,

                HorizontalAlignment =
                    columna == 0
                    ? HorizontalAlignment.Left
                    : HorizontalAlignment.Center,

                FontWeight =
                    cabecera || columna == 0
                    ? FontWeights.SemiBold
                    : FontWeights.Normal,

                Foreground = GestorTemas.ObtenerBrush("ThemeTextPrimary"),

                Margin = new Thickness(8, 0, 5, 0)
            };
            bloque.SetResourceReference(TextBlock.FontSizeProperty, cabecera ? "FontSize13" : "FontSize14");

            Grid.SetColumn(bloque, columna);

            fila.Children.Add(bloque);
        }

        // ==========================================
        // CREAR CASILLA DE DISPONIBILIDAD
        // ==========================================

        private Button CrearCasilla(
            string codigo,
            DateTime fecha,
            string estado)
        {
            Brush fondoBrush;
            Brush textoBrush;

            switch (estado)
            {
                case "Reservado":
                    fondoBrush = GestorTemas.ObtenerBrush("ThemeEstadoReservadoBg");
                    textoBrush = GestorTemas.ObtenerBrush("ThemeEstadoReservadoFg");
                    break;

                case "Ocupado":
                    fondoBrush = GestorTemas.ObtenerBrush("ThemeEstadoOcupadoBg");
                    textoBrush = GestorTemas.ObtenerBrush("ThemeEstadoOcupadoFg");
                    break;

                case "Limpieza":
                    fondoBrush = GestorTemas.ObtenerBrush("ThemeEstadoLimpiezaBg");
                    textoBrush = GestorTemas.ObtenerBrush("ThemeEstadoLimpiezaFg");
                    break;

                case "Reparación":
                    fondoBrush = GestorTemas.ObtenerBrush("ThemeEstadoReparacionBg");
                    textoBrush = GestorTemas.ObtenerBrush("ThemeEstadoReparacionFg");
                    break;

                default:
                    fondoBrush = GestorTemas.ObtenerBrush("ThemeEstadoLibreBg");
                    textoBrush = GestorTemas.ObtenerBrush("ThemeEstadoLibreFg");
                    break;
            }

            string estadoTraducido = GestorIdiomas.TraducirEstadoDisponibilidad(estado);

            Button boton = new Button
            {
                Content = estadoTraducido,

                Background = fondoBrush,

                Foreground = textoBrush,

                BorderThickness =
                    new Thickness(0),

                Margin = new Thickness(2),

                FontWeight = FontWeights.Medium,

                Cursor =
                    System.Windows.Input.Cursors.Hand,

                ToolTip = estado == "Libre"
                    ? GestorIdiomas.ObtenerFormato(
                        "LocDispCasillaLibreTip",
                        codigo,
                        fecha.ToString("dd/MM/yyyy"),
                        estadoTraducido)
                    : (codigo + " - " + fecha.ToString("dd/MM/yyyy") + " - " + estadoTraducido)
            };
            boton.SetResourceReference(Control.FontSizeProperty, "FontSize12");

            // Diseño de las casillas con bordes redondeados

            ControlTemplate plantilla =
                new ControlTemplate(typeof(Button));

            FrameworkElementFactory borde =
                new FrameworkElementFactory(typeof(Border));

            borde.SetValue(
                Border.CornerRadiusProperty,
                new CornerRadius(5));

            borde.SetBinding(
                Border.BackgroundProperty,
                new System.Windows.Data.Binding("Background")
                {
                    RelativeSource =
                        System.Windows.Data.RelativeSource
                            .TemplatedParent
                });

            borde.SetBinding(
                Border.BorderBrushProperty,
                new System.Windows.Data.Binding("BorderBrush")
                {
                    RelativeSource =
                        System.Windows.Data.RelativeSource
                            .TemplatedParent
                });

            borde.SetBinding(
                Border.BorderThicknessProperty,
                new System.Windows.Data.Binding("BorderThickness")
                {
                    RelativeSource =
                        System.Windows.Data.RelativeSource
                            .TemplatedParent
                });

            FrameworkElementFactory contenido =
                new FrameworkElementFactory(
                    typeof(ContentPresenter));

            contenido.SetValue(
                ContentPresenter.HorizontalAlignmentProperty,
                HorizontalAlignment.Center);

            contenido.SetValue(
                ContentPresenter.VerticalAlignmentProperty,
                VerticalAlignment.Center);

            borde.AppendChild(contenido);

            plantilla.VisualTree = borde;

            boton.Template = plantilla;

            // Resaltar la casilla al pasar el ratón

            boton.MouseEnter += (sender, e) =>
            {
                boton.Opacity = 0.75;
            };

            boton.MouseLeave += (sender, e) =>
            {
                boton.Opacity = 1;
            };

            // Mostrar información al pulsar una casilla

            boton.Click += (sender, e) =>
            {
                txtDetalleSeleccion.Text = GestorIdiomas.ObtenerFormato(
                    "LocDispDetalleFormato",
                    codigo,
                    fecha.ToString("dd/MM/yyyy"),
                    estadoTraducido);

                if (estado == "Libre")
                {
                    DiaLibreSeleccionado?.Invoke(codigo, fecha.Date);
                }
            };

            return boton;
        }

        // ==========================================
        // ESTADOS DE EJEMPLO
        // ==========================================

        private string ObtenerEstadoEjemplo(
            string codigo,
            DateTime fecha)
        {
            int valor = (
                fecha.DayOfYear
                + codigo[0]
                + codigo[codigo.Length - 1]) % 20;

            if (valor < 9)
                return "Libre";

            if (valor < 13)
                return "Reservado";

            if (valor < 16)
                return "Ocupado";

            if (valor < 18)
                return "Limpieza";

            return "Reparación";
        }

        // ==========================================
        // OBTENER SELECCIÓN DE UN COMBOBOX
        // ==========================================

        private string ObtenerSeleccion(ComboBox combo)
        {
            if (combo == null)
                return "Todas";

            ComboBoxItem elemento =
                combo.SelectedItem as ComboBoxItem;

            if (elemento == null)
                return "Todas";

            return elemento.Tag != null
                ? elemento.Tag.ToString()
                : (elemento.Content != null ? elemento.Content.ToString() : "Todas");
        }

        // ==========================================
        // CAMBIAR FECHA MANUALMENTE
        // ==========================================

        private void dpFechaInicio_SelectedDateChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            if (inicializando)
                return;

            if (dpFechaInicio.SelectedDate.HasValue)
            {
                fechaInicio =
                    dpFechaInicio.SelectedDate.Value.Date;

                ActualizarCalendario();
            }
        }

        // ==========================================
        // RETROCEDER SIETE DÍAS
        // ==========================================

        private void btnAnterior_Click(
            object sender,
            RoutedEventArgs e)
        {
            dpFechaInicio.SelectedDate =
                fechaInicio.AddDays(-7);
        }

        // ==========================================
        // AVANZAR SIETE DÍAS
        // ==========================================

        private void btnSiguiente_Click(
            object sender,
            RoutedEventArgs e)
        {
            dpFechaInicio.SelectedDate =
                fechaInicio.AddDays(7);
        }

        // ==========================================
        // VOLVER A HOY
        // ==========================================

        private void btnHoy_Click(
            object sender,
            RoutedEventArgs e)
        {
            dpFechaInicio.SelectedDate =
                DateTime.Today;

            fechaInicio = DateTime.Today;

            ActualizarCalendario();
        }

        // ==========================================
        // FILTRO POR TIPO DE ALOJAMIENTO
        // ==========================================

        private void cmbTipoAlojamiento_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            if (inicializando ||
                panelFiltroCategoria == null)
            {
                return;
            }

            string tipo =
                ObtenerSeleccion(cmbTipoAlojamiento);

            panelFiltroCategoria.Visibility =
                tipo == "Parcelas"
                ? Visibility.Visible
                : Visibility.Collapsed;

            ActualizarCalendario();
        }

        // ==========================================
        // FILTRO POR CATEGORÍA DE PARCELA
        // ==========================================

        private void cmbCategoriaParcela_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            ActualizarCalendario();
        }

        // ==========================================
        // LIMPIAR FILTROS
        // ==========================================

        private void btnLimpiarFiltros_Click(
            object sender,
            RoutedEventArgs e)
        {
            inicializando = true;

            fechaInicio = DateTime.Today;

            dpFechaInicio.SelectedDate = fechaInicio;

            cmbTipoAlojamiento.SelectedIndex = 0;

            cmbCategoriaParcela.SelectedIndex = 0;

            panelFiltroCategoria.Visibility =
                Visibility.Collapsed;

            inicializando = false;

            ActualizarCalendario();
        }

        // ==========================================
        // CLASE AUXILIAR DEL CALENDARIO
        // ==========================================

        private class AlojamientoCalendario
        {
            public string Codigo { get; set; }

            public string Tipo { get; set; }

            public string Categoria { get; set; }
        }
    }
}
