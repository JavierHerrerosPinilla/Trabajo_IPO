using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Eventos
{
    public partial class control_actividades : UserControl
    {
        private List<Actividad> actividades =
            new List<Actividad>();

        private bool inicializando = true;

        private int siguienteCodigoActividad = 6;

        public control_actividades()
        {
            InitializeComponent();

            CargarActividades();

            CargarFiltros();

            inicializando = false;

            ActualizarListado();

            Loaded += (s, e) =>
            {
                GestorIdiomas.IdiomaCambiado -= OnIdiomaCambiado;
                GestorIdiomas.IdiomaCambiado += OnIdiomaCambiado;
                OnIdiomaCambiado();
            };
            Unloaded += (s, e) => GestorIdiomas.IdiomaCambiado -= OnIdiomaCambiado;
        }

        private void OnIdiomaCambiado()
        {
            int idxArea = cmbArea != null ? cmbArea.SelectedIndex : 0;
            int idxDest = cmbDestinatarios != null ? cmbDestinatarios.SelectedIndex : 0;
            int idxMon = cmbMonitor != null ? cmbMonitor.SelectedIndex : 0;
            int idxDia = cmbDia != null ? cmbDia.SelectedIndex : 0;

            bool anterior = inicializando;
            inicializando = true;
            try
            {
                CargarFiltros();
                if (cmbArea != null && idxArea >= 0 && idxArea < cmbArea.Items.Count) cmbArea.SelectedIndex = idxArea;
                if (cmbDestinatarios != null && idxDest >= 0 && idxDest < cmbDestinatarios.Items.Count) cmbDestinatarios.SelectedIndex = idxDest;
                if (cmbMonitor != null && idxMon >= 0 && idxMon < cmbMonitor.Items.Count) cmbMonitor.SelectedIndex = idxMon;
                if (cmbDia != null && idxDia >= 0 && idxDia < cmbDia.Items.Count) cmbDia.SelectedIndex = idxDia;
            }
            finally
            {
                inicializando = anterior;
            }

            ActualizarListado();
        }

        // ==========================================
        // CARGAR ACTIVIDADES DE EJEMPLO
        // ==========================================

        private void CargarActividades()
        {
            actividades.Add(new Actividad
            {
                Codigo = "ACT-01",

                Nombre = "Ruta a caballo",

                Descripcion =
                    "Recorrido guiado a caballo por los caminos " +
                    "y paisajes naturales del complejo rural.",

                Area = "Zona ecuestre",

                Monitores = new List<string>
                {
                    "Carlos Romero",
                    "Elena García"
                },

                Dias = new List<string>
                {
                    "Lunes",
                    "Miércoles"
                },

                HoraInicio = "10:00",

                HoraFin = "12:00",

                CupoMinimo = 4,

                CupoMaximo = 10,

                Destinatarios = "Ambos",

                PrecioHora = 15m,

                PrecioMes = null,

                Materiales =
                    "Casco y material de equitación."
            });

            actividades.Add(new Actividad
            {
                Codigo = "ACT-02",

                Nombre = "Senderismo",

                Descripcion =
                    "Ruta guiada para conocer la flora, " +
                    "la fauna y los paisajes del entorno.",

                Area = "Zona natural",

                Monitores = new List<string>
                {
                    "Laura Martínez"
                },

                Dias = new List<string>
                {
                    "Martes",
                    "Jueves"
                },

                HoraInicio = "09:00",

                HoraFin = "11:00",

                CupoMinimo = 4,

                CupoMaximo = 15,

                Destinatarios = "Ambos",

                PrecioHora = 8m,

                PrecioMes = null,

                Materiales =
                    "Calzado adecuado, agua y mochila."
            });

            actividades.Add(new Actividad
            {
                Codigo = "ACT-03",

                Nombre = "Aquagym",

                Descripcion =
                    "Actividad dirigida de ejercicio físico " +
                    "en la piscina del complejo.",

                Area = "Piscina",

                Monitores = new List<string>
                {
                    "Elena García"
                },

                Dias = new List<string>
                {
                    "Lunes",
                    "Viernes"
                },

                HoraInicio = "11:00",

                HoraFin = "12:00",

                CupoMinimo = 5,

                CupoMaximo = 20,

                Destinatarios = "Adultos",

                PrecioHora = 6m,

                PrecioMes = 40m,

                Materiales =
                    "Bañador, toalla y material acuático."
            });

            actividades.Add(new Actividad
            {
                Codigo = "ACT-04",

                Nombre = "Taller de manualidades",

                Descripcion =
                    "Taller creativo para niños con diferentes " +
                    "materiales y actividades artísticas.",

                Area = "Zona infantil",

                Monitores = new List<string>
                {
                    "Carlos Romero"
                },

                Dias = new List<string>
                {
                    "Miércoles",
                    "Viernes"
                },

                HoraInicio = "16:00",

                HoraFin = "17:30",

                CupoMinimo = 3,

                CupoMaximo = 12,

                Destinatarios = "Niños",

                PrecioHora = 5m,

                PrecioMes = 30m,

                Materiales =
                    "Papel, pinturas, pinceles y " +
                    "materiales de manualidades."
            });

            actividades.Add(new Actividad
            {
                Codigo = "ACT-05",

                Nombre = "Ruta en bicicleta",

                Descripcion =
                    "Recorrido guiado en bicicleta por " +
                    "el entorno natural del complejo.",

                Area = "Zona natural",

                Monitores = new List<string>
                {
                    "David Sánchez"
                },

                Dias = new List<string>
                {
                    "Sábado"
                },

                HoraInicio = "10:00",

                HoraFin = "12:00",

                CupoMinimo = 4,

                CupoMaximo = 12,

                Destinatarios = "Ambos",

                PrecioHora = 10m,

                PrecioMes = null,

                Materiales =
                    "Bicicleta, casco y agua."
            });
        }

        // ==========================================
        // CARGAR LOS DESPLEGABLES
        // ==========================================

        private void CargarFiltros()
        {
            // FILTRO POR ÁREA

            cmbArea.Items.Clear();

            cmbArea.Items.Add(new ComboBoxItem
            {
                Content = GestorIdiomas.ObtenerTexto("LocComunTodos"),
                Tag = "Todos"
            });

            foreach (string area in actividades
                .Select(a => a.Area)
                .Distinct()
                .OrderBy(a => a))
            {
                cmbArea.Items.Add(new ComboBoxItem
                {
                    Content = GestorIdiomas.TraducirDato(area),
                    Tag = area
                });
            }

            // FILTRO POR DESTINATARIOS

            cmbDestinatarios.Items.Clear();

            cmbDestinatarios.Items.Add(new ComboBoxItem { Content = GestorIdiomas.ObtenerTexto("LocComunTodos"), Tag = "Todos" });
            cmbDestinatarios.Items.Add(new ComboBoxItem { Content = GestorIdiomas.ObtenerTexto("LocFormActNinos"), Tag = "Niños" });
            cmbDestinatarios.Items.Add(new ComboBoxItem { Content = GestorIdiomas.ObtenerTexto("LocFormActAdultos"), Tag = "Adultos" });
            cmbDestinatarios.Items.Add(new ComboBoxItem { Content = GestorIdiomas.ObtenerTexto("LocFormActAmbos"), Tag = "Ambos" });

            // FILTRO POR MONITOR

            cmbMonitor.Items.Clear();

            cmbMonitor.Items.Add(new ComboBoxItem
            {
                Content = GestorIdiomas.ObtenerTexto("LocComunTodos"),
                Tag = "Todos"
            });

            foreach (string monitor in actividades
                .SelectMany(a =>
                    a.Monitores ?? new List<string>())
                .Distinct()
                .OrderBy(m => m))
            {
                cmbMonitor.Items.Add(monitor);
            }

            // FILTRO POR DÍA

            cmbDia.Items.Clear();

            cmbDia.Items.Add(new ComboBoxItem { Content = GestorIdiomas.ObtenerTexto("LocComunTodos"), Tag = "Todos" });
            cmbDia.Items.Add(new ComboBoxItem { Content = GestorIdiomas.ObtenerTexto("LocDiaLun"), Tag = "Lunes" });
            cmbDia.Items.Add(new ComboBoxItem { Content = GestorIdiomas.ObtenerTexto("LocDiaMar"), Tag = "Martes" });
            cmbDia.Items.Add(new ComboBoxItem { Content = GestorIdiomas.ObtenerTexto("LocDiaMie"), Tag = "Miércoles" });
            cmbDia.Items.Add(new ComboBoxItem { Content = GestorIdiomas.ObtenerTexto("LocDiaJue"), Tag = "Jueves" });
            cmbDia.Items.Add(new ComboBoxItem { Content = GestorIdiomas.ObtenerTexto("LocDiaVie"), Tag = "Viernes" });
            cmbDia.Items.Add(new ComboBoxItem { Content = GestorIdiomas.ObtenerTexto("LocDiaSab"), Tag = "Sábado" });
            cmbDia.Items.Add(new ComboBoxItem { Content = GestorIdiomas.ObtenerTexto("LocDiaDom"), Tag = "Domingo" });

            cmbArea.SelectedIndex = 0;

            cmbDestinatarios.SelectedIndex = 0;

            cmbMonitor.SelectedIndex = 0;

            cmbDia.SelectedIndex = 0;
        }

        // ==========================================
        // OBTENER EL VALOR DE UN FILTRO
        // ==========================================

        private string ObtenerFiltro(ComboBox combo)
        {
            if (combo == null ||
                combo.SelectedItem == null)
            {
                return "Todos";
            }

            ComboBoxItem item = combo.SelectedItem as ComboBoxItem;
            if (item != null)
            {
                return item.Tag != null
                    ? item.Tag.ToString()
                    : (item.Content != null ? item.Content.ToString() : "Todos");
            }

            return combo.SelectedItem.ToString();
        }

        // ==========================================
        // ACTUALIZAR EL LISTADO
        // ==========================================

        private void ActualizarListado()
        {
            if (inicializando ||
                dgActividades == null ||
                txtTotalActividades == null)
            {
                return;
            }

            string area =
                ObtenerFiltro(cmbArea);

            string destinatarios =
                ObtenerFiltro(cmbDestinatarios);

            string monitor =
                ObtenerFiltro(cmbMonitor);

            string dia =
                ObtenerFiltro(cmbDia);

            Actividad seleccionAnterior =
                dgActividades.SelectedItem as Actividad;

            // APLICAR LOS FILTROS

            List<Actividad> filtradas = actividades
                .Where(a =>

                    (area == "Todos" ||
                     a.Area == area)

                    &&

                    (destinatarios == "Todos" ||
                     a.Destinatarios == destinatarios ||
                     (a.Destinatarios == "Ambos" &&
                      destinatarios != "Ambos"))

                    &&

                    (monitor == "Todos" ||
                     (a.Monitores != null &&
                      a.Monitores.Contains(monitor)))

                    &&

                    (dia == "Todos" ||
                     (a.Dias != null &&
                      a.Dias.Contains(dia)))
                )
                .ToList();

            // ACTUALIZAR LAS TARJETAS

            dgActividades.ItemsSource = null;

            dgActividades.ItemsSource = filtradas;

            // ACTUALIZAR EL CONTADOR

            txtTotalActividades.Text =
                filtradas.Count == 1
                ? GestorIdiomas.ObtenerTexto("LocActCountSingular")
                : GestorIdiomas.ObtenerFormato("LocActCountPlural", filtradas.Count);

            // MANTENER LA SELECCIÓN ANTERIOR

            if (filtradas.Count > 0)
            {
                if (seleccionAnterior != null &&
                    filtradas.Contains(seleccionAnterior))
                {
                    dgActividades.SelectedItem =
                        seleccionAnterior;
                }
                else
                {
                    dgActividades.SelectedIndex = 0;
                }
            }
            else
            {
                MostrarActividad(null);
            }
        }

        // ==========================================
        // CAMBIO DE FILTROS
        // ==========================================

        private void Filtro_Changed(
            object sender,
            SelectionChangedEventArgs e)
        {
            if (inicializando)
                return;

            ActualizarListado();
        }

        // ==========================================
        // LIMPIAR FILTROS
        // ==========================================

        private void btnLimpiarFiltros_Click(
            object sender,
            RoutedEventArgs e)
        {
            inicializando = true;

            cmbArea.SelectedIndex = 0;

            cmbDestinatarios.SelectedIndex = 0;

            cmbMonitor.SelectedIndex = 0;

            cmbDia.SelectedIndex = 0;

            inicializando = false;

            ActualizarListado();
        }

        // ==========================================
        // SELECCIONAR UNA ACTIVIDAD
        // ==========================================

        private void dgActividades_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            if (inicializando ||
                panelDetalles == null ||
                scrollDetalles == null ||
                txtSinSeleccion == null ||
                btnEditarActividad == null ||
                btnBajaActividad == null)
            {
                return;
            }

            Actividad seleccionada =
                dgActividades.SelectedItem as Actividad;

            MostrarActividad(seleccionada);
        }

        // ==========================================
        // MOSTRAR LA FICHA DE LA ACTIVIDAD
        // ==========================================

        private void MostrarActividad(Actividad actividad)
        {
            if (actividad == null)
            {
                panelDetalles.DataContext = null;

                scrollDetalles.Visibility =
                    Visibility.Collapsed;

                txtSinSeleccion.Visibility =
                    Visibility.Visible;

                btnEditarActividad.IsEnabled = false;

                btnBajaActividad.IsEnabled = false;

                return;
            }

            panelDetalles.DataContext = null;
            panelDetalles.DataContext = actividad;

            scrollDetalles.Visibility =
                Visibility.Visible;

            txtSinSeleccion.Visibility =
                Visibility.Collapsed;

            scrollDetalles.ScrollToTop();

            btnEditarActividad.IsEnabled = true;

            btnBajaActividad.IsEnabled = true;
        }

        // ==========================================
        // NUEVA ACTIVIDAD
        // ==========================================

        private void btnNuevaActividad_Click(
            object sender,
            RoutedEventArgs e)
        {
            string codigoNuevo =
                "ACT-" +
                siguienteCodigoActividad.ToString("D2");

            ventana_formulario_actividad formulario =
                new ventana_formulario_actividad(
                    codigoNuevo);

            formulario.Owner =
                Window.GetWindow(this);

            if (formulario.ShowDialog() == true)
            {
                Actividad nuevaActividad =
                    formulario.ActividadGuardada;

                if (nuevaActividad == null)
                    return;

                actividades.Add(nuevaActividad);

                siguienteCodigoActividad++;

                // ACTUALIZAR LOS FILTROS

                inicializando = true;

                CargarFiltros();

                inicializando = false;

                ActualizarListado();

                // SELECCIONAR LA NUEVA ACTIVIDAD

                dgActividades.SelectedItem =
                    nuevaActividad;

                dgActividades.ScrollIntoView(
                    nuevaActividad);

                MessageBox.Show(
                    Window.GetWindow(this),
                    GestorIdiomas.ObtenerTexto("LocActAnadidaMsg"),
                    GestorIdiomas.ObtenerTexto("LocActAnadidaTitulo"),
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }

        // ==========================================
        // EDITAR ACTIVIDAD
        // ==========================================

        private void btnEditarActividad_Click(
            object sender,
            RoutedEventArgs e)
        {
            Actividad actividadSeleccionada =
                dgActividades.SelectedItem as Actividad;

            if (actividadSeleccionada == null)
                return;

            ventana_formulario_actividad formulario =
                new ventana_formulario_actividad(
                    actividadSeleccionada.Codigo,
                    actividadSeleccionada);

            formulario.Owner =
                Window.GetWindow(this);

            if (formulario.ShowDialog() == true)
            {
                Actividad actividadEditada =
                    formulario.ActividadGuardada;

                if (actividadEditada == null)
                    return;

                int posicion =
                    actividades.IndexOf(
                        actividadSeleccionada);

                if (posicion < 0)
                    return;

                // SUSTITUIR LA ACTIVIDAD EDITADA

                actividades[posicion] =
                    actividadEditada;

                // ACTUALIZAR FILTROS Y LISTADO

                inicializando = true;

                CargarFiltros();

                inicializando = false;

                ActualizarListado();

                // SELECCIONAR LA ACTIVIDAD MODIFICADA

                dgActividades.SelectedItem =
                    actividadEditada;

                dgActividades.ScrollIntoView(
                    actividadEditada);

                MostrarActividad(actividadEditada);

                MessageBox.Show(
                    Window.GetWindow(this),
                    GestorIdiomas.ObtenerTexto("LocActModificadaMsg"),
                    GestorIdiomas.ObtenerTexto("LocActEditar"),
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }

        // ==========================================
        // ELIMINAR ACTIVIDAD
        // ==========================================

        private void btnBajaActividad_Click(
            object sender,
            RoutedEventArgs e)
        {
            Actividad seleccionada =
                dgActividades.SelectedItem as Actividad;

            if (seleccionada == null)
                return;

            MessageBoxResult respuesta =
                MessageBox.Show(
                    Window.GetWindow(this),
                    GestorIdiomas.ObtenerFormato("LocActEliminarMsg", seleccionada.Nombre),
                    GestorIdiomas.ObtenerTexto("LocComunConfirmarElimTitulo"),
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning,
                    MessageBoxResult.No);

            if (respuesta == MessageBoxResult.Yes)
            {
                actividades.Remove(seleccionada);

                // ACTUALIZAR LOS FILTROS

                inicializando = true;

                CargarFiltros();

                inicializando = false;

                ActualizarListado();

                MessageBox.Show(
                    Window.GetWindow(this),
                    GestorIdiomas.ObtenerTexto("LocActEliminadaMsg"),
                    GestorIdiomas.ObtenerTexto("LocActEliminadaTitulo"),
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }
    }
}