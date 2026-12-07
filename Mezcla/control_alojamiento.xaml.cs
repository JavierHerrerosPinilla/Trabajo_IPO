
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Eventos
{
    public partial class control_alojamientos : UserControl
    {
        private List<Parcela> parcelas;
        private List<Bungalow> bungalows;

        private int indiceFotoActual = 0;

        private bool inicializando = true;

        public control_alojamientos()
        {
            InitializeComponent();

            CargarParcelas();
            CargarBungalows();

            cmbTipoParcela.SelectedIndex = 0;

            inicializando = false;

            ActualizarListadoParcelas();
            ActualizarListadoBungalows();

            MostrarParcelas();

            Loaded += (s, e) =>
            {
                GestorTemas.TemaCambiado -= OnTemaCambiado;
                GestorTemas.TemaCambiado += OnTemaCambiado;
                GestorIdiomas.IdiomaCambiado -= OnIdiomaCambiado;
                GestorIdiomas.IdiomaCambiado += OnIdiomaCambiado;
                OnTemaCambiado();
                OnIdiomaCambiado();
            };
            Unloaded += (s, e) =>
            {
                GestorTemas.TemaCambiado -= OnTemaCambiado;
                GestorIdiomas.IdiomaCambiado -= OnIdiomaCambiado;
            };
        }

        private void OnIdiomaCambiado()
        {
            bool anterior = inicializando;
            inicializando = true;
            try
            {
                GestorIdiomas.RefrescarCombo(cmbTipoParcela);
            }
            finally
            {
                inicializando = anterior;
            }

            ActualizarListadoParcelas();
            ActualizarListadoBungalows();
        }

        private void OnTemaCambiado()
        {
            if (seccionParcelas != null && seccionParcelas.Visibility == Visibility.Visible)
                MostrarParcelas();
            else if (seccionBungalows != null)
                MostrarBungalows();

            MostrarFotoActual();
        }

        // ======================================
        // NAVEGACIÓN ENTRE SECCIONES
        // ======================================

        private void btnParcelas_Click(
            object sender, RoutedEventArgs e)
        {
            MostrarParcelas();
        }

        private void btnBungalows_Click(
            object sender, RoutedEventArgs e)
        {
            MostrarBungalows();
        }

        private void MostrarParcelas()
        {
            seccionParcelas.Visibility =
                Visibility.Visible;

            seccionBungalows.Visibility =
                Visibility.Collapsed;

            btnParcelas.Background =
                GestorTemas.ObtenerBrush("ThemeAccent");

            btnParcelas.Foreground =
                GestorTemas.ObtenerBrush("ThemeAccentFg");

            btnBungalows.Background =
                GestorTemas.ObtenerBrush("ThemeSurface");

            btnBungalows.Foreground =
                GestorTemas.ObtenerBrush("ThemeAccent");
        }

        private void MostrarBungalows()
        {
            seccionParcelas.Visibility =
                Visibility.Collapsed;

            seccionBungalows.Visibility =
                Visibility.Visible;

            btnBungalows.Background =
                GestorTemas.ObtenerBrush("ThemeAccent");

            btnBungalows.Foreground =
                GestorTemas.ObtenerBrush("ThemeAccentFg");

            btnParcelas.Background =
                GestorTemas.ObtenerBrush("ThemeSurface");

            btnParcelas.Foreground =
                GestorTemas.ObtenerBrush("ThemeAccent");
        }

        // ======================================
        // DATOS DE LAS PARCELAS
        // ======================================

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

        // ======================================
        // ACTUALIZAR LISTADO DE PARCELAS
        // ======================================

        private void ActualizarListadoParcelas()
        {
            if (inicializando || parcelas == null)
                return;

            Parcela seleccionada =
                lstParcelas.SelectedItem as Parcela;

            IEnumerable<Parcela> filtradas = parcelas;

            ComboBoxItem tipoSeleccionado =
                cmbTipoParcela.SelectedItem as ComboBoxItem;

            if (tipoSeleccionado != null)
            {
                string tipo = tipoSeleccionado.Tag != null
                    ? tipoSeleccionado.Tag.ToString()
                    : (tipoSeleccionado.Content != null ? tipoSeleccionado.Content.ToString() : "Todos");

                if (tipo != "Todos")
                {
                    filtradas = filtradas.Where(
                        p => p.Tipo == tipo);
                }
            }

            List<Parcela> resultado =
                filtradas.ToList();

            lstParcelas.ItemsSource = null;
            lstParcelas.ItemsSource = resultado;

            txtNumeroParcelas.Text =
                resultado.Count == 1
                ? GestorIdiomas.ObtenerTexto("LocAlojCountParcelasSingular")
                : GestorIdiomas.ObtenerFormato("LocAlojCountParcelasPlural", resultado.Count);

            if (seleccionada != null &&
                resultado.Contains(seleccionada))
            {
                lstParcelas.SelectedItem = seleccionada;
            }
            else if (resultado.Count > 0)
            {
                lstParcelas.SelectedIndex = 0;
            }

            MostrarParcela(
                lstParcelas.SelectedItem as Parcela);
        }

        // ======================================
        // FILTRAR PARCELAS
        // ======================================

        private void cmbTipoParcela_SelectionChanged(
            object sender, SelectionChangedEventArgs e)
        {
            if (!inicializando)
            {
                ActualizarListadoParcelas();
            }
        }

        // ======================================
        // SELECCIONAR PARCELA
        // ======================================

        private void lstParcelas_SelectionChanged(
            object sender, SelectionChangedEventArgs e)
        {
            if (inicializando)
                return;

            Parcela seleccionada =
                lstParcelas.SelectedItem as Parcela;

            MostrarParcela(seleccionada);
        }

        private void MostrarParcela(Parcela parcela)
        {
            panelDetalles.DataContext = null;
            panelDetalles.DataContext = parcela;

            bool haySeleccion = parcela != null;

            btnEditarParcela.IsEnabled = haySeleccion;

            btnEliminarParcela.IsEnabled = haySeleccion;

            panelSinParcela.Visibility =
                haySeleccion
                ? Visibility.Collapsed
                : Visibility.Visible;

            scrollDetallesParcela.Visibility =
                haySeleccion
                ? Visibility.Visible
                : Visibility.Collapsed;

            if (haySeleccion)
            {
                scrollDetallesParcela.ScrollToTop();
            }
        }

        // ======================================
        // NUEVA PARCELA
        // ======================================

        private void btnNuevaParcela_Click(
            object sender, RoutedEventArgs e)
        {
            ventana_formulario_parcela formulario =
                new ventana_formulario_parcela(parcelas);

            formulario.Owner = Window.GetWindow(this);

            if (formulario.ShowDialog() == true)
            {
                parcelas.Add(formulario.ParcelaGuardada);

                cmbTipoParcela.SelectedIndex = 0;

                ActualizarListadoParcelas();

                lstParcelas.SelectedItem =
                    formulario.ParcelaGuardada;

                lstParcelas.ScrollIntoView(
                    formulario.ParcelaGuardada);

                MessageBox.Show(
                    Window.GetWindow(this),
                    GestorIdiomas.ObtenerTexto("LocAlojParcelaAnadidaMsg"),
                    GestorIdiomas.ObtenerTexto("LocAlojParcelaGuardadaTitulo"),
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }

        // ======================================
        // EDITAR PARCELA
        // ======================================

        private void btnEditarParcela_Click(
            object sender, RoutedEventArgs e)
        {
            Parcela seleccionada =
                lstParcelas.SelectedItem as Parcela;

            if (seleccionada == null)
                return;

            ventana_formulario_parcela formulario =
                new ventana_formulario_parcela(
                    parcelas, seleccionada);

            formulario.Owner = Window.GetWindow(this);

            if (formulario.ShowDialog() == true)
            {
                int indice = parcelas.IndexOf(seleccionada);

                parcelas[indice] = formulario.ParcelaGuardada;

                cmbTipoParcela.SelectedIndex = 0;

                ActualizarListadoParcelas();

                lstParcelas.SelectedItem =
                    formulario.ParcelaGuardada;

                lstParcelas.ScrollIntoView(
                    formulario.ParcelaGuardada);

                MessageBox.Show(
                    Window.GetWindow(this),
                    GestorIdiomas.ObtenerTexto("LocAlojParcelaModificadaMsg"),
                    GestorIdiomas.ObtenerTexto("LocComunCambiosGuardadosTitulo"),
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }

        // ======================================
        // ELIMINAR PARCELA
        // ======================================

        private void btnEliminarParcela_Click(
            object sender, RoutedEventArgs e)
        {
            Parcela seleccionada =
                lstParcelas.SelectedItem as Parcela;

            if (seleccionada == null)
                return;

            MessageBoxResult respuesta = MessageBox.Show(
                Window.GetWindow(this),
                GestorIdiomas.ObtenerFormato("LocAlojParcelaEliminarMsg", seleccionada.Codigo),
                GestorIdiomas.ObtenerTexto("LocComunConfirmarElimTitulo"),
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning,
                MessageBoxResult.No);

            if (respuesta == MessageBoxResult.Yes)
            {
                parcelas.Remove(seleccionada);

                ActualizarListadoParcelas();

                MessageBox.Show(
                    Window.GetWindow(this),
                    GestorIdiomas.ObtenerTexto("LocAlojParcelaEliminadaMsg"),
                    GestorIdiomas.ObtenerTexto("LocAlojParcelaEliminadaTitulo"),
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }

        // ======================================
        // DATOS DE LOS BUNGALOWS
        // ======================================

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
                        "/imagenes/bungalow1.png",
                        "/imagenes/dormitorio1.png",
                        "/imagenes/baño1.png"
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
                        "/imagenes/bungalow2.png",
                        "/imagenes/dormitorio2.png",
                        "/imagenes/baño2.png"
                    }
                },

            };
        }

        // ======================================
        // ACTUALIZAR LISTADO DE BUNGALOWS
        // ======================================

        private void ActualizarListadoBungalows()
        {
            if (inicializando || bungalows == null)
                return;

            Bungalow seleccionado =
                lstBungalows.SelectedItem as Bungalow;

            lstBungalows.ItemsSource = null;

            lstBungalows.ItemsSource =
                bungalows.ToList();

            txtNumeroBungalows.Text =
                bungalows.Count == 1
                ? GestorIdiomas.ObtenerTexto("LocAlojCountBungalowsSingular")
                : GestorIdiomas.ObtenerFormato("LocAlojCountBungalowsPlural", bungalows.Count);

            if (seleccionado != null &&
                bungalows.Contains(seleccionado))
            {
                lstBungalows.SelectedItem = seleccionado;
            }
            else if (bungalows.Count > 0)
            {
                lstBungalows.SelectedIndex = 0;
            }

            MostrarBungalow(
                lstBungalows.SelectedItem as Bungalow);
        }

        // ======================================
        // SELECCIONAR BUNGALOW
        // ======================================

        private void lstBungalows_SelectionChanged(
            object sender, SelectionChangedEventArgs e)
        {
            if (inicializando)
                return;

            Bungalow seleccionado =
                lstBungalows.SelectedItem as Bungalow;

            MostrarBungalow(seleccionado);
        }

        private void MostrarBungalow(Bungalow bungalow)
        {
            panelDetallesBungalow.DataContext = null;
            panelDetallesBungalow.DataContext = bungalow;

            bool haySeleccion = bungalow != null;

            btnEditarBungalow.IsEnabled = haySeleccion;

            btnEliminarBungalow.IsEnabled = haySeleccion;

            panelSinBungalow.Visibility =
                haySeleccion
                ? Visibility.Collapsed
                : Visibility.Visible;

            scrollDetallesBungalow.Visibility =
                haySeleccion
                ? Visibility.Visible
                : Visibility.Collapsed;

            indiceFotoActual = 0;

            MostrarFotoActual();

            if (haySeleccion)
            {
                scrollDetallesBungalow.ScrollToTop();
            }
        }

        // ======================================
        // NUEVO BUNGALOW
        // ======================================

        private void btnNuevoBungalow_Click(
            object sender, RoutedEventArgs e)
        {
            ventana_formulario_bungalow formulario =
                new ventana_formulario_bungalow(bungalows);

            formulario.Owner = Window.GetWindow(this);

            if (formulario.ShowDialog() == true)
            {
                bungalows.Add(formulario.BungalowGuardado);

                ActualizarListadoBungalows();

                lstBungalows.SelectedItem =
                    formulario.BungalowGuardado;

                lstBungalows.ScrollIntoView(
                    formulario.BungalowGuardado);

                MessageBox.Show(
                    Window.GetWindow(this),
                    GestorIdiomas.ObtenerTexto("LocAlojBungalowAnadidoMsg"),
                    GestorIdiomas.ObtenerTexto("LocAlojBungalowGuardadoTitulo"),
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }

        // ======================================
        // EDITAR BUNGALOW
        // ======================================

        private void btnEditarBungalow_Click(
            object sender, RoutedEventArgs e)
        {
            Bungalow seleccionado =
                lstBungalows.SelectedItem as Bungalow;

            if (seleccionado == null)
                return;

            ventana_formulario_bungalow formulario =
                new ventana_formulario_bungalow(
                    bungalows, seleccionado);

            formulario.Owner = Window.GetWindow(this);

            if (formulario.ShowDialog() == true)
            {
                int indice = bungalows.IndexOf(seleccionado);

                bungalows[indice] = formulario.BungalowGuardado;

                ActualizarListadoBungalows();

                lstBungalows.SelectedItem =
                    formulario.BungalowGuardado;

                lstBungalows.ScrollIntoView(
                    formulario.BungalowGuardado);

                MessageBox.Show(
                    Window.GetWindow(this),
                    GestorIdiomas.ObtenerTexto("LocAlojBungalowModificadoMsg"),
                    GestorIdiomas.ObtenerTexto("LocComunCambiosGuardadosTitulo"),
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }

        // ======================================
        // ELIMINAR BUNGALOW
        // ======================================

        private void btnEliminarBungalow_Click(
            object sender, RoutedEventArgs e)
        {
            Bungalow seleccionado =
                lstBungalows.SelectedItem as Bungalow;

            if (seleccionado == null)
                return;

            MessageBoxResult respuesta = MessageBox.Show(
                Window.GetWindow(this),
                GestorIdiomas.ObtenerFormato("LocAlojBungalowEliminarMsg", seleccionado.NombreVisible, seleccionado.Codigo),
                GestorIdiomas.ObtenerTexto("LocComunConfirmarElimTitulo"),
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning,
                MessageBoxResult.No);

            if (respuesta == MessageBoxResult.Yes)
            {
                bungalows.Remove(seleccionado);

                ActualizarListadoBungalows();

                MessageBox.Show(
                    Window.GetWindow(this),
                    GestorIdiomas.ObtenerTexto("LocAlojBungalowEliminadoMsg"),
                    GestorIdiomas.ObtenerTexto("LocAlojBungalowEliminadoTitulo"),
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }

        // ======================================
        // GALERÍA DE FOTOGRAFÍAS
        // ======================================

        private void MostrarFotoActual()
        {
            Bungalow bungalow = lstBungalows.SelectedItem as Bungalow;

            imgBungalow.Source = null;

            panelMiniaturas.Children.Clear();

            // Comprobar si existen fotografías

            if (bungalow == null ||
                bungalow.Fotos == null ||
                bungalow.Fotos.Count == 0)
            {
                txtSinFotos.Text = GestorIdiomas.ObtenerTexto("LocAlojSinFotos");
                txtSinFotos.Visibility = Visibility.Visible;

                txtContadorFotos.Text = GestorIdiomas.ObtenerFormato("LocAlojContadorFotos", 0, 0);
                txtNombreFoto.Text = "";

                btnFotoAnterior.IsEnabled = false;
                btnFotoSiguiente.IsEnabled = false;
                btnAmpliarFoto.IsEnabled = false;

                return;
            }

            // Comprobar que el índice sea válido

            if (indiceFotoActual < 0 ||
                indiceFotoActual >= bungalow.Fotos.Count)
            {
                indiceFotoActual = 0;
            }

            // Cargar la fotografía principal

            BitmapImage imagen = CargarImagenGaleria(
                bungalow.Fotos[indiceFotoActual]);

            imgBungalow.Source = imagen;

            if (imagen != null)
            {
                txtSinFotos.Visibility = Visibility.Collapsed;
                btnAmpliarFoto.IsEnabled = true;
            }
            else
            {
                txtSinFotos.Text = GestorIdiomas.ObtenerTexto("LocAlojFotoErrorCarga");
                txtSinFotos.Visibility = Visibility.Visible;
                btnAmpliarFoto.IsEnabled = false;
            }

            // Actualizar contador

            txtContadorFotos.Text = GestorIdiomas.ObtenerFormato(
                "LocAlojContadorFotos",
                indiceFotoActual + 1,
                bungalow.Fotos.Count);

            // Actualizar nombre de la fotografía

            txtNombreFoto.Text =
                ObtenerNombreFoto(indiceFotoActual);

            // Activar o desactivar las flechas

            btnFotoAnterior.IsEnabled =
                bungalow.Fotos.Count > 1;

            btnFotoSiguiente.IsEnabled =
                bungalow.Fotos.Count > 1;

            // Generar las miniaturas

            ActualizarMiniaturas(bungalow);
        }

        private BitmapImage CargarImagenGaleria(string ruta)
        {
            if (string.IsNullOrWhiteSpace(ruta))
                return null;

            try
            {
                BitmapImage imagen = new BitmapImage();

                imagen.BeginInit();

                imagen.CacheOption = BitmapCacheOption.OnLoad;

                // Fotografías incluidas en el proyecto

                if (ruta.StartsWith("/imagenes/"))
                {
                    imagen.UriSource = new Uri(
                        "pack://application:,,," + ruta,
                        UriKind.Absolute);
                }
                else
                {
                    // Fotografías añadidas desde el ordenador

                    imagen.UriSource = new Uri(
                        ruta,
                        UriKind.RelativeOrAbsolute);
                }

                imagen.EndInit();

                imagen.Freeze();

                return imagen;
            }
            catch (Exception)
            {
                return null;
            }
        }

        private string ObtenerNombreFoto(int indice)
        {
            switch (indice)
            {
                case 0:
                    return GestorIdiomas.ObtenerTexto("LocAlojFotoExterior");

                case 1:
                    return GestorIdiomas.ObtenerTexto("LocAlojFotoDormitorio");

                case 2:
                    return GestorIdiomas.ObtenerTexto("LocAlojFotoBano");

                default:
                    return GestorIdiomas.ObtenerFormato("LocAlojFotoNumero", indice + 1);
            }
        }

        private void ActualizarMiniaturas(Bungalow bungalow)
        {
            panelMiniaturas.Children.Clear();

            if (bungalow == null || bungalow.Fotos == null)
                return;

            for (int i = 0; i < bungalow.Fotos.Count; i++)
            {
                bool seleccionada = i == indiceFotoActual;

                // Botón de la miniatura

                Button botonMiniatura = new Button
                {
                    Width = 125,
                    Margin = new Thickness(5),
                    Padding = new Thickness(4),

                    Background = GestorTemas.ObtenerBrush("ThemeSurface"),

                    BorderBrush = seleccionada
                        ? GestorTemas.ObtenerBrush("ThemeAccent")
                        : GestorTemas.ObtenerBrush("ThemeBorder"),

                    BorderThickness = seleccionada
                        ? new Thickness(2)
                        : new Thickness(1),

                    Cursor = Cursors.Hand,

                    Tag = i,

                    ToolTip = GestorIdiomas.ObtenerFormato("LocAlojVerFoto", ObtenerNombreFoto(i))
                };

                System.Windows.Automation.AutomationProperties.SetName(
                    botonMiniatura,
                    GestorIdiomas.ObtenerFormato("LocAlojVerFoto", ObtenerNombreFoto(i)));

                // Contenido de la miniatura

                StackPanel contenido = new StackPanel();

                // Imagen

                Image imagenMiniatura = new Image
                {
                    Height = 75,

                    Stretch = Stretch.Uniform,

                    Source = CargarImagenGaleria(
                        bungalow.Fotos[i])
                };

                // Nombre de la estancia

                TextBlock nombreMiniatura = new TextBlock
                {
                    Text = ObtenerNombreFoto(i),

                    Foreground = GestorTemas.ObtenerBrush("ThemeTextPrimary"),

                    FontWeight = seleccionada
                        ? FontWeights.SemiBold
                        : FontWeights.Normal,

                    HorizontalAlignment =
                        HorizontalAlignment.Center,

                    Margin = new Thickness(0, 6, 0, 2)
                };
                nombreMiniatura.SetResourceReference(TextBlock.FontSizeProperty, "FontSize12");

                contenido.Children.Add(imagenMiniatura);

                contenido.Children.Add(nombreMiniatura);

                botonMiniatura.Content = contenido;

                // Evento al pulsar una miniatura

                botonMiniatura.Click += Miniatura_Click;

                // Añadir al panel

                panelMiniaturas.Children.Add(botonMiniatura);
            }
        }

        private void Miniatura_Click(
            object sender,
            RoutedEventArgs e)
        {
            Button boton = sender as Button;

            if (boton == null)
                return;

            indiceFotoActual = (int)boton.Tag;

            MostrarFotoActual();

            // Recuperar el foco de teclado

            if (indiceFotoActual < panelMiniaturas.Children.Count)
            {
                Button miniatura =
                    panelMiniaturas.Children[indiceFotoActual]
                    as Button;

                if (miniatura != null)
                    miniatura.Focus();
            }
        }

        // ======================================
        // FOTOGRAFÍA ANTERIOR
        // ======================================

        private void btnFotoAnterior_Click(
            object sender, RoutedEventArgs e)
        {
            Bungalow bungalow =
                lstBungalows.SelectedItem as Bungalow;

            if (bungalow == null ||
                bungalow.Fotos == null ||
                bungalow.Fotos.Count == 0)
                return;

            indiceFotoActual--;

            if (indiceFotoActual < 0)
            {
                indiceFotoActual =
                    bungalow.Fotos.Count - 1;
            }

            MostrarFotoActual();
        }

        // ======================================
        // FOTOGRAFÍA SIGUIENTE
        // ======================================

        private void btnFotoSiguiente_Click(
            object sender, RoutedEventArgs e)
        {
            Bungalow bungalow =
                lstBungalows.SelectedItem as Bungalow;

            if (bungalow == null ||
                bungalow.Fotos == null ||
                bungalow.Fotos.Count == 0)
                return;

            indiceFotoActual++;

            if (indiceFotoActual >= bungalow.Fotos.Count)
            {
                indiceFotoActual = 0;
            }

            MostrarFotoActual();
        }

        private void btnAmpliarFoto_Click(
    object sender, RoutedEventArgs e)
        {
            if (imgBungalow.Source == null)
                return;

            Bungalow bungalow =
                lstBungalows.SelectedItem as Bungalow;

            if (bungalow == null)
                return;

            Window ventanaFoto = new Window
            {
                Title = bungalow.NombreVisible + " - " +
                        ObtenerNombreFoto(indiceFotoActual),

                Width = 1000,
                Height = 750,
                MinWidth = 500,
                MinHeight = 400,

                WindowStartupLocation =
                    WindowStartupLocation.CenterOwner,

                Owner = Window.GetWindow(this),

                Background = GestorTemas.ObtenerBrush("ThemeAppBg")
            };
            ventanaFoto.SetResourceReference(Control.FontFamilyProperty, "ThemeFontFamily");
            ventanaFoto.SetResourceReference(Control.FontSizeProperty, "FontSizeBase");

            DockPanel panel = new DockPanel
            {
                Margin = new Thickness(20)
            };

            // Título

            TextBlock titulo = new TextBlock
            {
                Text = bungalow.NombreVisible + " · " +
                       ObtenerNombreFoto(indiceFotoActual),

                FontWeight = FontWeights.Bold,

                Foreground = GestorTemas.ObtenerBrush("ThemeTextPrimary"),

                Margin = new Thickness(0, 0, 0, 15)
            };
            titulo.SetResourceReference(TextBlock.FontSizeProperty, "FontSize23");

            DockPanel.SetDock(titulo, Dock.Top);
            panel.Children.Add(titulo);

            // Botón para cerrar

            Button btnCerrar = new Button
            {
                Content = GestorIdiomas.ObtenerTexto("LocAlojCerrarFoto"),

                Background = GestorTemas.ObtenerBrush("ThemeAccent"),

                Foreground = GestorTemas.ObtenerBrush("ThemeAccentFg"),
                FontWeight = FontWeights.SemiBold,

                Padding = new Thickness(20, 10, 20, 10),
                Margin = new Thickness(0, 15, 0, 0),

                BorderThickness = new Thickness(0),

                HorizontalAlignment =
                    HorizontalAlignment.Center,

                IsCancel = true
            };
            btnCerrar.SetResourceReference(Control.FontSizeProperty, "FontSize14");

            DockPanel.SetDock(btnCerrar, Dock.Bottom);
            panel.Children.Add(btnCerrar);

            // Fotografía ampliada

            Image imagenAmpliada = new Image
            {
                Source = imgBungalow.Source,
                Stretch = Stretch.Uniform
            };

            panel.Children.Add(imagenAmpliada);

            ventanaFoto.Content = panel;
            ventanaFoto.ShowDialog();
        }

    }
}
