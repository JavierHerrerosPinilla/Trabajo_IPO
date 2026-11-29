
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace Eventos
{
    public partial class ventana_parcelas : Window
    {
        private List<Parcela> parcelas;
        private List<Bungalow> bungalows;

        private int indiceFotoActual = 0;

        public ventana_parcelas()
        {
            InitializeComponent();

            CargarParcelas();
            CargarBungalows();

            cmbTipoParcela.SelectedIndex = 0;

            lstBungalows.ItemsSource = bungalows;

            if (lstBungalows.Items.Count > 0)
                lstBungalows.SelectedIndex = 0;

            MostrarParcelas();
        }

        // NAVEGACIÓN ENTRE SECCIONES
        private void btnParcelas_Click(
            object sender, RoutedEventArgs e)
        {
            MostrarParcelas();
        }

        private void btnBungalows_Click(
            object sender, RoutedEventArgs e)
        {
            seccionParcelas.Visibility = Visibility.Collapsed;
            seccionBungalows.Visibility = Visibility.Visible;

            btnBungalows.Background =
                new System.Windows.Media.SolidColorBrush(
                    System.Windows.Media.Color.FromRgb(56, 102, 65));

            btnBungalows.Foreground =
                System.Windows.Media.Brushes.White;

            btnParcelas.Background =
                System.Windows.Media.Brushes.White;

            btnParcelas.Foreground =
                new System.Windows.Media.SolidColorBrush(
                    System.Windows.Media.Color.FromRgb(56, 102, 65));
        }

        private void MostrarParcelas()
        {
            seccionParcelas.Visibility = Visibility.Visible;
            seccionBungalows.Visibility = Visibility.Collapsed;

            btnParcelas.Background =
                new System.Windows.Media.SolidColorBrush(
                    System.Windows.Media.Color.FromRgb(56, 102, 65));

            btnParcelas.Foreground =
                System.Windows.Media.Brushes.White;

            btnBungalows.Background =
                System.Windows.Media.Brushes.White;

            btnBungalows.Foreground =
                new System.Windows.Media.SolidColorBrush(
                    System.Windows.Media.Color.FromRgb(56, 102, 65));
        }

        // DATOS DE LAS PARCELAS
        private void CargarParcelas()
        {
            parcelas = new List<Parcela>
            {
                new Parcela
                {
                    Codigo = "P-01",
                    Tipo = "Pequeñas",
                    Tamano = 60,
                    Zona = "Zona Norte",

                    PrecioBaja = 30,
                    PrecioMedia = 42,
                    PrecioAlta = 55,

                    DistanciaAseos = "80 m (1 min a pie)",
                    DistanciaPiscina = "250 m (4 min a pie)",
                    DistanciaBar = "180 m (3 min a pie)",
                    DistanciaEntrada = "400 m (6 min a pie)",

                    TieneAgua = true,
                    TieneLuz = true,
                    TieneDesague = false,
                    TieneSetos = true,
                    TieneSombra = true
                },

                new Parcela
                {
                    Codigo = "P-02",
                    Tipo = "Pequeñas",
                    Tamano = 65,
                    Zona = "Zona Este",

                    PrecioBaja = 32,
                    PrecioMedia = 44,
                    PrecioAlta = 57,

                    DistanciaAseos = "100 m (2 min a pie)",
                    DistanciaPiscina = "200 m (3 min a pie)",
                    DistanciaBar = "150 m (2 min a pie)",
                    DistanciaEntrada = "350 m (5 min a pie)",

                    TieneAgua = true,
                    TieneLuz = true,
                    TieneDesague = false,
                    TieneSetos = false,
                    TieneSombra = true
                },

                new Parcela
                {
                    Codigo = "M-01",
                    Tipo = "Medianas",
                    Tamano = 90,
                    Zona = "Zona Central",

                    PrecioBaja = 42,
                    PrecioMedia = 54,
                    PrecioAlta = 67,

                    DistanciaAseos = "60 m (1 min a pie)",
                    DistanciaPiscina = "120 m (2 min a pie)",
                    DistanciaBar = "100 m (2 min a pie)",
                    DistanciaEntrada = "300 m (4 min a pie)",

                    TieneAgua = true,
                    TieneLuz = true,
                    TieneDesague = false,
                    TieneSetos = true,
                    TieneSombra = true
                },

                new Parcela
                {
                    Codigo = "D-01",
                    Tipo = "Deluxe",
                    Tamano = 130,
                    Zona = "Zona Jardín",

                    PrecioBaja = 65,
                    PrecioMedia = 77,
                    PrecioAlta = 90,

                    DistanciaAseos = "40 m (1 min a pie)",
                    DistanciaPiscina = "100 m (2 min a pie)",
                    DistanciaBar = "120 m (2 min a pie)",
                    DistanciaEntrada = "450 m (7 min a pie)",

                    TieneAgua = true,
                    TieneLuz = true,
                    TieneDesague = true,
                    TieneSetos = true,
                    TieneSombra = true
                },

                new Parcela
                {
                    Codigo = "A-01",
                    Tipo = "Autocaravana",
                    Tamano = 100,
                    Zona = "Zona Acceso",

                    PrecioBaja = 48,
                    PrecioMedia = 60,
                    PrecioAlta = 73,

                    DistanciaAseos = "90 m (2 min a pie)",
                    DistanciaPiscina = "300 m (5 min a pie)",
                    DistanciaBar = "200 m (3 min a pie)",
                    DistanciaEntrada = "100 m (2 min a pie)",

                    TieneAgua = true,
                    TieneLuz = true,
                    TieneDesague = true,
                    TieneSetos = false,
                    TieneSombra = false
                }
            };
        }

        // FILTRAR PARCELAS POR TIPO
        private void cmbTipoParcela_SelectionChanged(
            object sender, SelectionChangedEventArgs e)
        {
            ComboBoxItem seleccionado =
                cmbTipoParcela.SelectedItem as ComboBoxItem;

            if (seleccionado == null || parcelas == null)
                return;

            string tipo = seleccionado.Content.ToString();

            lstParcelas.ItemsSource = parcelas
                .Where(p => p.Tipo == tipo)
                .ToList();

            if (lstParcelas.Items.Count > 0)
                lstParcelas.SelectedIndex = 0;
            else
                panelDetalles.DataContext = null;
        }

        // MOSTRAR PARCELA SELECCIONADA
        private void lstParcelas_SelectionChanged(
            object sender, SelectionChangedEventArgs e)
        {
            Parcela seleccionada =
                lstParcelas.SelectedItem as Parcela;

            panelDetalles.DataContext = seleccionada;
        }

        // DATOS DE LOS BUNGALOWS
        private void CargarBungalows()
        {
            bungalows = new List<Bungalow>
            {
                new Bungalow
                {
                    Codigo = "B-01",
                    Nombre = "Bungalow Roble",
                    Tamano = 35,
                    CapacidadMaxima = 2,
                    PrecioNoche = 75,
                    EstanciaMinima = null,

                    Descripcion =
                        "Acogedor bungalow rodeado de naturaleza, " +
                        "ideal para una estancia tranquila en pareja. " +
                        "Dispone de cocina y zona de descanso.",

                    TieneMenaje = true,
                    TieneMicroondas = true,
                    TieneRopaCama = true,
                    TieneToallas = true,
                    TieneWifi = true,
                    TieneTerraza = false,
                    TieneAireAcondicionado = false,

                    Fotos = new List<string>
                    {
                        "/imagenes/roble1.jpg",
                        "/imagenes/roble2.jpg",
                        "/imagenes/roble3.jpg"
                    }
                },

                new Bungalow
                {
                    Codigo = "B-02",
                    Nombre = "Bungalow Encina",
                    Tamano = 55,
                    CapacidadMaxima = 4,
                    PrecioNoche = 110,
                    EstanciaMinima = 2,

                    Descripcion =
                        "Bungalow familiar con terraza y vistas " +
                        "a los jardines del complejo. Cuenta " +
                        "con dos dormitorios y cocina equipada.",

                    TieneMenaje = true,
                    TieneMicroondas = true,
                    TieneRopaCama = true,
                    TieneToallas = true,
                    TieneWifi = true,
                    TieneTerraza = true,
                    TieneAireAcondicionado = true,

                    Fotos = new List<string>
                    {
                        "/imagenes/encina1.jpg",
                        "/imagenes/encina2.jpg",
                        "/imagenes/encina3.jpg"
                    }
                },

                new Bungalow
                {
                    Codigo = "B-03",
                    Nombre = "Bungalow Pino",
                    Tamano = 70,
                    CapacidadMaxima = 6,
                    PrecioNoche = 140,
                    EstanciaMinima = 3,

                    Descripcion =
                        "Bungalow amplio y luminoso, ideal " +
                        "para familias. Dispone de tres " +
                        "dormitorios, terraza y salón.",

                    TieneMenaje = true,
                    TieneMicroondas = true,
                    TieneRopaCama = true,
                    TieneToallas = true,
                    TieneWifi = true,
                    TieneTerraza = true,
                    TieneAireAcondicionado = true,

                    Fotos = new List<string>
                    {
                        "/imagenes/pino1.jpg",
                        "/imagenes/pino2.jpg",
                        "/imagenes/pino3.jpg"
                    }
                }
            };
        }

        // MOSTRAR BUNGALOW SELECCIONADO
        private void lstBungalows_SelectionChanged(
            object sender, SelectionChangedEventArgs e)
        {
            Bungalow seleccionado =
                lstBungalows.SelectedItem as Bungalow;

            panelDetallesBungalow.DataContext = seleccionado;

            indiceFotoActual = 0;
            MostrarFotoActual();
        }

        // GALERÍA DE FOTOGRAFÍAS
        private void MostrarFotoActual()
        {
            Bungalow bungalow =
                lstBungalows.SelectedItem as Bungalow;

            imgBungalow.Source = null;

            if (bungalow == null ||
                bungalow.Fotos == null ||
                bungalow.Fotos.Count == 0)
            {
                txtSinFotos.Text =
                    "No hay fotografías disponibles";

                txtSinFotos.Visibility = Visibility.Visible;
                txtContadorFotos.Text = "0 de 0";

                btnFotoAnterior.IsEnabled = false;
                btnFotoSiguiente.IsEnabled = false;
                return;
            }

            int total = bungalow.Fotos.Count;

            if (indiceFotoActual >= total)
                indiceFotoActual = 0;

            string ruta = bungalow.Fotos[indiceFotoActual];

            try
            {
                BitmapImage imagen = new BitmapImage();
                imagen.BeginInit();
                imagen.UriSource = new Uri(
                    ruta, UriKind.RelativeOrAbsolute);
                imagen.CacheOption = BitmapCacheOption.OnLoad;
                imagen.EndInit();

                imgBungalow.Source = imagen;
                txtSinFotos.Visibility = Visibility.Collapsed;
            }
            catch (Exception)
            {
                txtSinFotos.Text =
                    "No se pudo cargar esta fotografía";
                txtSinFotos.Visibility = Visibility.Visible;
            }

            txtContadorFotos.Text =
                (indiceFotoActual + 1) + " de " + total;

            btnFotoAnterior.IsEnabled = total > 1;
            btnFotoSiguiente.IsEnabled = total > 1;
        }

        // FOTO ANTERIOR
        private void btnFotoAnterior_Click(
            object sender, RoutedEventArgs e)
        {
            Bungalow bungalow =
                lstBungalows.SelectedItem as Bungalow;

            if (bungalow == null ||
                bungalow.Fotos.Count == 0)
                return;

            indiceFotoActual--;

            if (indiceFotoActual < 0)
                indiceFotoActual = bungalow.Fotos.Count - 1;

            MostrarFotoActual();
        }

        // FOTO SIGUIENTE
        private void btnFotoSiguiente_Click(
            object sender, RoutedEventArgs e)
        {
            Bungalow bungalow =
                lstBungalows.SelectedItem as Bungalow;

            if (bungalow == null ||
                bungalow.Fotos.Count == 0)
                return;

            indiceFotoActual++;

            if (indiceFotoActual >= bungalow.Fotos.Count)
                indiceFotoActual = 0;

            MostrarFotoActual();
        }


        private void btnDisponibilidad_Click(
            object sender,
            RoutedEventArgs e)
        {
            ventana_disponibilidad ventana =
                new ventana_disponibilidad();

            ventana.Owner = this;
            ventana.ShowDialog();
        }

    }
}


