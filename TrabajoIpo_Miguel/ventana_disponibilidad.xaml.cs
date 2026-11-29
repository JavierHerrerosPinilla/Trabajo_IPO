
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Eventos
{
    public partial class ventana_disponibilidad : Window
    {
        private DateTime fechaInicio = DateTime.Today;

        private List<AlojamientoCalendario> alojamientos =
            new List<AlojamientoCalendario>();

        private readonly CultureInfo cultura =
            new CultureInfo("es-ES");

        public ventana_disponibilidad()
        {
            InitializeComponent();

            CargarAlojamientos();

            dpFechaInicio.SelectedDate = fechaInicio;
            cmbTipoAlojamiento.SelectedIndex = 0;
            cmbCategoriaParcela.SelectedIndex = 0;

            ActualizarCalendario();
        }

        // Datos de ejemplo. Más adelante utilizaremos
        // los alojamientos y las reservas reales.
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

        private void ActualizarCalendario()
        {
            if (panelCalendario == null)
                return;

            panelCalendario.Children.Clear();

            DateTime fechaFin = fechaInicio.AddDays(6);

            txtRangoFechas.Text =
                fechaInicio.ToString("dd MMM", cultura)
                + " - "
                + fechaFin.ToString("dd MMM yyyy", cultura);

            // Cabecera: alojamiento + 7 fechas
            Grid cabecera = CrearFila();

            AgregarTexto(cabecera, "Aloj.", 0, true);

            for (int dia = 0; dia < 7; dia++)
            {
                DateTime fecha = fechaInicio.AddDays(dia);

                string texto = fecha.ToString(
                    "ddd dd", cultura);

                AgregarTexto(cabecera, texto, dia + 1, true);
            }

            panelCalendario.Children.Add(cabecera);

            // Aplicamos los filtros
            IEnumerable<AlojamientoCalendario> filtrados =
                alojamientos;

            string tipo = ObtenerSeleccion(cmbTipoAlojamiento);

            if (tipo == "Parcelas" || tipo == "Bungalows")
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

            // Una fila por alojamiento
            foreach (AlojamientoCalendario alojamiento in filtrados)
            {
                Grid fila = CrearFila();

                AgregarTexto(
                    fila,
                    alojamiento.Codigo,
                    0,
                    false);

                for (int dia = 0; dia < 7; dia++)
                {
                    DateTime fecha = fechaInicio.AddDays(dia);

                    string estado =
                        ObtenerEstadoEjemplo(alojamiento.Codigo, fecha);

                    Button casilla = CrearCasilla(
                        alojamiento.Codigo,
                        fecha,
                        estado);

                    Grid.SetColumn(casilla, dia + 1);
                    fila.Children.Add(casilla);
                }

                panelCalendario.Children.Add(fila);
            }

            if (!filtrados.Any())
            {
                TextBlock mensaje = new TextBlock
                {
                    Text = "No hay alojamientos para este filtro.",
                    Margin = new Thickness(12),
                    Foreground = Brushes.Gray
                };

                panelCalendario.Children.Add(mensaje);
            }

            txtDetalleSeleccion.Text =
                "Selecciona una casilla para consultar su estado.";
        }

        // Cada fila tiene 8 columnas:
        // 1 para el código y 7 para los días.
        private Grid CrearFila()
        {
            Grid fila = new Grid
            {
                Margin = new Thickness(0, 0, 0, 4),
                Height = 46
            };

            fila.ColumnDefinitions.Add(
                new ColumnDefinition
                {
                    Width = new GridLength(95)
                });

            for (int i = 0; i < 7; i++)
            {
                fila.ColumnDefinitions.Add(
                    new ColumnDefinition
                    {
                        Width = new GridLength(
                            1, GridUnitType.Star)
                    });
            }

            return fila;
        }

        private void AgregarTexto(
            Grid fila,
            string texto,
            int columna,
            bool cabecera)
        {
            TextBlock bloque = new TextBlock
            {
                Text = texto,
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment =
                    columna == 0
                    ? HorizontalAlignment.Left
                    : HorizontalAlignment.Center,
                FontSize = cabecera ? 13 : 14,
                FontWeight = cabecera || columna == 0
                    ? FontWeights.SemiBold
                    : FontWeights.Normal,
                Foreground = new SolidColorBrush(
                    Color.FromRgb(38, 61, 42)),
                Margin = new Thickness(5, 0, 5, 0)
            };

            Grid.SetColumn(bloque, columna);
            fila.Children.Add(bloque);
        }

        private Button CrearCasilla(
            string codigo,
            DateTime fecha,
            string estado)
        {
            Color fondo;
            Color texto;

            switch (estado)
            {
                case "Reservado":
                    fondo = Color.FromRgb(246, 211, 171);
                    texto = Color.FromRgb(133, 68, 14);
                    break;

                case "Ocupado":
                    fondo = Color.FromRgb(243, 197, 197);
                    texto = Color.FromRgb(139, 40, 40);
                    break;

                case "Limpieza":
                    fondo = Color.FromRgb(215, 228, 240);
                    texto = Color.FromRgb(49, 90, 124);
                    break;

                case "Reparación":
                    fondo = Color.FromRgb(229, 216, 239);
                    texto = Color.FromRgb(104, 68, 140);
                    break;

                default:
                    fondo = Color.FromRgb(220, 238, 221);
                    texto = Color.FromRgb(37, 92, 53);
                    break;
            }

            Button boton = new Button
            {
                Content = estado,
                Background = new SolidColorBrush(fondo),
                Foreground = new SolidColorBrush(texto),
                BorderThickness = new Thickness(0),
                Margin = new Thickness(2),
                FontSize = 12,
                FontWeight = FontWeights.Medium,
                Cursor = System.Windows.Input.Cursors.Hand,
                ToolTip = codigo + " - "
                    + fecha.ToString("dd/MM/yyyy")
                    + " - " + estado
            };

            boton.Click += (sender, e) =>
            {
                txtDetalleSeleccion.Text =
                    "Alojamiento: " + codigo
                    + "     Fecha: "
                    + fecha.ToString("dd/MM/yyyy")
                    + "     Estado: " + estado;
            };

            return boton;
        }

        // Estados ficticios para probar el diseño.
        // No son reservas reales.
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

        private string ObtenerSeleccion(ComboBox combo)
        {
            ComboBoxItem elemento =
                combo.SelectedItem as ComboBoxItem;

            if (elemento == null)
                return "Todas";

            return elemento.Content.ToString();
        }

        // Cambiar fecha manualmente
        private void dpFechaInicio_SelectedDateChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            if (dpFechaInicio.SelectedDate.HasValue)
            {
                fechaInicio = dpFechaInicio.SelectedDate.Value.Date;
                ActualizarCalendario();
            }
        }

        // Retroceder 7 días
        private void btnAnterior_Click(
            object sender,
            RoutedEventArgs e)
        {
            dpFechaInicio.SelectedDate =
                fechaInicio.AddDays(-7);
        }

        // Avanzar 7 días
        private void btnSiguiente_Click(
            object sender,
            RoutedEventArgs e)
        {
            dpFechaInicio.SelectedDate =
                fechaInicio.AddDays(7);
        }

        // Filtro: todos, parcelas o bungalows
        private void cmbTipoAlojamiento_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            if (panelFiltroCategoria == null)
                return;

            string tipo =
                ObtenerSeleccion(cmbTipoAlojamiento);

            panelFiltroCategoria.Visibility =
                tipo == "Parcelas"
                ? Visibility.Visible
                : Visibility.Collapsed;

            ActualizarCalendario();
        }

        // Filtro: categoría de parcela
        private void cmbCategoriaParcela_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            ActualizarCalendario();
        }
    }

    // Clase auxiliar solo para la tabla del calendario
    public class AlojamientoCalendario
    {
        public string Codigo { get; set; }
        public string Tipo { get; set; }
        public string Categoria { get; set; }
    }
}

