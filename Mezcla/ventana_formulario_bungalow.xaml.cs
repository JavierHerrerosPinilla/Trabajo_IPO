
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using Microsoft.Win32;

namespace Eventos
{
    public partial class ventana_formulario_bungalow : Window
    {
        private List<Bungalow> bungalowsExistentes;

        private Bungalow bungalowEditar;

        private List<string> fotos = new List<string>();

        public Bungalow BungalowGuardado { get; private set; }

        public ventana_formulario_bungalow(
            List<Bungalow> bungalows,
            Bungalow bungalow = null)
        {
            InitializeComponent();

            bungalowsExistentes = bungalows;

            bungalowEditar = bungalow;

            if (bungalowEditar != null)
            {
                Title = GestorIdiomas.ObtenerTexto("LocFormBungEditarTitulo");

                txtTitulo.Text = GestorIdiomas.ObtenerFormato("LocFormBungEditarFmt", bungalowEditar.NombreVisible);

                btnGuardar.Content = GestorIdiomas.ObtenerTexto("LocCfgGuardar");

                CargarDatos();
            }

            ActualizarFotos();
        }

        // CARGAR DATOS DEL BUNGALOW

        private void CargarDatos()
        {
            txtCodigo.Text = bungalowEditar.Codigo;

            txtCodigo.IsReadOnly = true;

            txtNombre.Text = bungalowEditar.Nombre;

            txtTamano.Text =
                bungalowEditar.Tamano.ToString();

            txtCapacidad.Text =
                bungalowEditar.CapacidadMaxima.ToString();

            txtPrecioNoche.Text =
                bungalowEditar.PrecioNoche.ToString("0.00");

            txtEstanciaMinima.Text =
                bungalowEditar.EstanciaMinima.HasValue
                ? bungalowEditar.EstanciaMinima.Value.ToString()
                : "";

            txtDescripcion.Text =
                bungalowEditar.Descripcion;

            chkMenaje.IsChecked =
                bungalowEditar.TieneMenaje;

            chkMicroondas.IsChecked =
                bungalowEditar.TieneMicroondas;

            chkRopaCama.IsChecked =
                bungalowEditar.TieneRopaCama;

            chkToallas.IsChecked =
                bungalowEditar.TieneToallas;

            chkWifi.IsChecked =
                bungalowEditar.TieneWifi;

            chkTerraza.IsChecked =
                bungalowEditar.TieneTerraza;

            chkAireAcondicionado.IsChecked =
                bungalowEditar.TieneAireAcondicionado;

            if (bungalowEditar.Fotos != null)
            {
                fotos = new List<string>(
                    bungalowEditar.Fotos);
            }
        }

        // AÑADIR FOTOGRAFÍAS

        private void btnAnadirFotos_Click(
            object sender,
            RoutedEventArgs e)
        {
            OpenFileDialog dialogo = new OpenFileDialog();

            dialogo.Title = GestorIdiomas.ObtenerTexto("LocFormBungSelFotosTitulo");

            dialogo.Filter =
                GestorIdiomas.ObtenerTexto("LocComunImgFiltro");

            dialogo.Multiselect = true;

            if (dialogo.ShowDialog(this) == true)
            {
                foreach (string archivo in dialogo.FileNames)
                {
                    if (!fotos.Contains(
                        archivo,
                        StringComparer.OrdinalIgnoreCase))
                    {
                        fotos.Add(archivo);
                    }
                }

                ActualizarFotos();

                if (fotos.Count > 0)
                {
                    lstFotos.SelectedIndex =
                        fotos.Count - 1;
                }
            }
        }

        // QUITAR FOTOGRAFÍA

        private void btnQuitarFoto_Click(
            object sender,
            RoutedEventArgs e)
        {
            string seleccionada =
                lstFotos.SelectedItem as string;

            if (seleccionada == null)
                return;

            fotos.Remove(seleccionada);

            ActualizarFotos();
        }

        // ACTUALIZAR LISTADO DE FOTOGRAFÍAS

        private void ActualizarFotos()
        {
            lstFotos.ItemsSource = null;

            lstFotos.ItemsSource = fotos.ToList();

            txtNumeroFotos.Text =
                fotos.Count == 1
                ? GestorIdiomas.ObtenerTexto("LocFormBungUnaFoto")
                : GestorIdiomas.ObtenerFormato("LocFormBungVariasFotos", fotos.Count);

            if (fotos.Count > 0)
            {
                lstFotos.SelectedIndex = 0;
            }
            else
            {
                imgVistaPrevia.Source = null;

                txtSinFoto.Text =
                    GestorIdiomas.ObtenerTexto("LocAlojSinFotos");

                txtSinFoto.Visibility =
                    Visibility.Visible;

                btnQuitarFoto.IsEnabled = false;
            }
        }

        // PREVISUALIZAR FOTOGRAFÍA

        private void lstFotos_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            if (imgVistaPrevia == null ||
                txtSinFoto == null ||
                btnQuitarFoto == null)
            {
                return;
            }

            string ruta =
                lstFotos.SelectedItem as string;

            imgVistaPrevia.Source = null;

            btnQuitarFoto.IsEnabled = ruta != null;

            if (ruta == null)
            {
                txtSinFoto.Text =
                    GestorIdiomas.ObtenerTexto("LocFormBungSinFotoSel");

                txtSinFoto.Visibility =
                    Visibility.Visible;

                return;
            }

            try
            {
                BitmapImage imagen = new BitmapImage();

                imagen.BeginInit();

                if (ruta.StartsWith("/imagenes/"))
                {
                    imagen.UriSource = new Uri(
                        "pack://application:,,," + ruta,
                        UriKind.Absolute);
                }
                else
                {
                    imagen.UriSource = new Uri(
                        ruta,
                        UriKind.RelativeOrAbsolute);
                }

                imagen.CacheOption =
                    BitmapCacheOption.OnLoad;

                imagen.EndInit();

                imgVistaPrevia.Source = imagen;

                txtSinFoto.Visibility =
                    Visibility.Collapsed;
            }
            catch (Exception)
            {
                txtSinFoto.Text =
                    GestorIdiomas.ObtenerTexto("LocAlojFotoErrorCarga");

                txtSinFoto.Visibility =
                    Visibility.Visible;
            }
        }

        // MOSTRAR ERRORES

        private void MostrarError(
            string mensaje,
            Control campo)
        {
            txtError.Text = mensaje;

            txtError.Visibility = Visibility.Visible;

            if (campo != null)
            {
                campo.BringIntoView();
                campo.Focus();
            }
        }

        // GUARDAR BUNGALOW

        private void btnGuardar_Click(
            object sender,
            RoutedEventArgs e)
        {
            txtError.Visibility = Visibility.Collapsed;

            string codigo =
                txtCodigo.Text.Trim().ToUpperInvariant();

            if (string.IsNullOrWhiteSpace(codigo))
            {
                MostrarError(
                    GestorIdiomas.ObtenerTexto("LocFormBungErrCodigo"),
                    txtCodigo);

                return;
            }

            bool codigoRepetido = bungalowsExistentes.Any(
                b => b != bungalowEditar &&
                string.Equals(
                    b.Codigo,
                    codigo,
                    StringComparison.OrdinalIgnoreCase));

            if (codigoRepetido)
            {
                MostrarError(
                    GestorIdiomas.ObtenerTexto("LocFormBungErrCodigoDup"),
                    txtCodigo);

                return;
            }

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MostrarError(
                    GestorIdiomas.ObtenerTexto("LocFormBungErrNombre"),
                    txtNombre);

                return;
            }

            int tamano;

            if (!int.TryParse(txtTamano.Text, out tamano)
                || tamano <= 0)
            {
                MostrarError(
                    GestorIdiomas.ObtenerTexto("LocFormBungErrSup"),
                    txtTamano);

                return;
            }

            int capacidad;

            if (!int.TryParse(
                txtCapacidad.Text, out capacidad)
                || capacidad <= 0)
            {
                MostrarError(
                    GestorIdiomas.ObtenerTexto("LocFormBungErrCap"),
                    txtCapacidad);

                return;
            }

            decimal precio;

            if (!decimal.TryParse(
                txtPrecioNoche.Text, out precio)
                || precio <= 0)
            {
                MostrarError(
                    GestorIdiomas.ObtenerTexto("LocFormBungErrPrecio"),
                    txtPrecioNoche);

                return;
            }

            int? estanciaMinima = null;

            if (!string.IsNullOrWhiteSpace(
                txtEstanciaMinima.Text))
            {
                int noches;

                if (!int.TryParse(
                    txtEstanciaMinima.Text, out noches)
                    || noches <= 0)
                {
                    MostrarError(
                        GestorIdiomas.ObtenerTexto("LocFormBungErrEstancia"),
                        txtEstanciaMinima);

                    return;
                }

                estanciaMinima = noches;
            }

            // CREAR EL BUNGALOW

            BungalowGuardado = new Bungalow
            {
                Codigo = codigo,

                Nombre = txtNombre.Text.Trim(),

                Tamano = tamano,

                CapacidadMaxima = capacidad,

                PrecioNoche = precio,

                EstanciaMinima = estanciaMinima,

                Descripcion = txtDescripcion.Text.Trim(),

                TieneMenaje = chkMenaje.IsChecked == true,

                TieneMicroondas =
                    chkMicroondas.IsChecked == true,

                TieneRopaCama =
                    chkRopaCama.IsChecked == true,

                TieneToallas = chkToallas.IsChecked == true,

                TieneWifi = chkWifi.IsChecked == true,

                TieneTerraza = chkTerraza.IsChecked == true,

                TieneAireAcondicionado =
                    chkAireAcondicionado.IsChecked == true,

                Fotos = new List<string>(fotos)
            };

            DialogResult = true;

            Close();
        }
    }
}
