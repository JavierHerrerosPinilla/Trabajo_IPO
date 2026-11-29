
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Eventos
{
    public partial class ventana_actividades : Window
    {
        private List<Actividad> actividades = new List<Actividad>();

        private bool inicializando = true; 
        private int siguienteCodigoActividad = 6;
        public ventana_actividades()
        {
            InitializeComponent();

            CargarActividades();

            CargarFiltros();

            inicializando = false;

            ActualizarListado();
        }

        // CARGAR ACTIVIDADES DE EJEMPLO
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

        // CARGAR LOS DESPLEGABLES
        private void CargarFiltros()
        {
            cmbArea.Items.Clear();

            cmbArea.Items.Add("Todos");

            foreach (string area in actividades
                .Select(a => a.Area)
                .Distinct()
                .OrderBy(a => a))
            {
                cmbArea.Items.Add(area);
            }

            cmbDestinatarios.Items.Clear();

            cmbDestinatarios.Items.Add("Todos");
            cmbDestinatarios.Items.Add("Niños");
            cmbDestinatarios.Items.Add("Adultos");
            cmbDestinatarios.Items.Add("Ambos");

            cmbMonitor.Items.Clear();

            cmbMonitor.Items.Add("Todos");

            foreach (string monitor in actividades
                .SelectMany(a => a.Monitores)
                .Distinct()
                .OrderBy(m => m))
            {
                cmbMonitor.Items.Add(monitor);
            }

            cmbDia.Items.Clear();

            cmbDia.Items.Add("Todos");
            cmbDia.Items.Add("Lunes");
            cmbDia.Items.Add("Martes");
            cmbDia.Items.Add("Miércoles");
            cmbDia.Items.Add("Jueves");
            cmbDia.Items.Add("Viernes");
            cmbDia.Items.Add("Sábado");
            cmbDia.Items.Add("Domingo");

            cmbArea.SelectedIndex = 0;

            cmbDestinatarios.SelectedIndex = 0;

            cmbMonitor.SelectedIndex = 0;

            cmbDia.SelectedIndex = 0;
        }

        // OBTENER EL VALOR DE UN FILTRO
        private string ObtenerFiltro(ComboBox combo)
        {
            if (combo.SelectedItem == null)
                return "Todos";

            return combo.SelectedItem.ToString();
        }

        // ACTUALIZAR EL LISTADO
        private void ActualizarListado()
        {
            if (inicializando)
                return;

            string area = ObtenerFiltro(cmbArea);

            string destinatarios =
                ObtenerFiltro(cmbDestinatarios);

            string monitor =
                ObtenerFiltro(cmbMonitor);

            string dia =
                ObtenerFiltro(cmbDia);

            Actividad seleccionAnterior =
                dgActividades.SelectedItem as Actividad;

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
                     a.Monitores.Contains(monitor))

                    &&

                    (dia == "Todos" ||
                     a.Dias.Contains(dia))
                )
                .ToList();

            dgActividades.ItemsSource = filtradas;

            txtTotalActividades.Text =
                filtradas.Count == 1
                ? "1 actividad"
                : filtradas.Count + " actividades";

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

        // CAMBIO DE FILTROS
        private void Filtro_Changed(
            object sender,
            SelectionChangedEventArgs e)
        {
            if (inicializando)
                return;

            ActualizarListado();
        }

        // LIMPIAR FILTROS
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

        // SELECCIONAR UNA ACTIVIDAD
        private void dgActividades_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            if (inicializando)
                return;

            Actividad seleccionada =
                dgActividades.SelectedItem as Actividad;

            MostrarActividad(seleccionada);
        }

        // MOSTRAR LOS DETALLES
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

            panelDetalles.DataContext = actividad;

            scrollDetalles.Visibility =
                Visibility.Visible;

            txtSinSeleccion.Visibility =
                Visibility.Collapsed;

            scrollDetalles.ScrollToTop();

            btnEditarActividad.IsEnabled = true;

            btnBajaActividad.IsEnabled = true;
        }

        // NUEVA ACTIVIDAD

        private void btnNuevaActividad_Click(
            object sender, RoutedEventArgs e)
        {
            string codigoNuevo =
                "ACT-" + siguienteCodigoActividad.ToString("D2");

            ventana_formulario_actividad formulario =
                new ventana_formulario_actividad(codigoNuevo);

            formulario.Owner = this;

            if (formulario.ShowDialog() == true)
            {
                Actividad nuevaActividad =
                    formulario.ActividadGuardada;

                actividades.Add(nuevaActividad);

                siguienteCodigoActividad++;

                // Actualizar los filtros y el listado

                inicializando = true;

                CargarFiltros();

                inicializando = false;

                ActualizarListado();

                // Seleccionar la actividad recién creada

                dgActividades.SelectedItem = nuevaActividad;

                dgActividades.ScrollIntoView(nuevaActividad);

                MessageBox.Show(
                    "La actividad se ha añadido correctamente.",
                    "Nueva actividad",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }


        // EDITAR ACTIVIDAD

        private void btnEditarActividad_Click(
            object sender, RoutedEventArgs e)
        {
            Actividad actividadSeleccionada =
                dgActividades.SelectedItem as Actividad;

            if (actividadSeleccionada == null)
                return;

            ventana_formulario_actividad formulario =
                new ventana_formulario_actividad(
                    actividadSeleccionada.Codigo,
                    actividadSeleccionada);

            formulario.Owner = this;

            if (formulario.ShowDialog() == true)
            {
                Actividad actividadEditada =
                    formulario.ActividadGuardada;

                int posicion =
                    actividades.IndexOf(actividadSeleccionada);

                if (posicion < 0)
                    return;

                // Sustituir la actividad por la versión editada

                actividades[posicion] = actividadEditada;

                // Actualizar filtros y listado

                inicializando = true;

                CargarFiltros();

                inicializando = false;

                ActualizarListado();

                // Seleccionar la actividad modificada

                dgActividades.SelectedItem = actividadEditada;

                dgActividades.ScrollIntoView(actividadEditada);

                MessageBox.Show(
                    "La actividad se ha modificado correctamente.",
                    "Editar actividad",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }


        // DAR DE BAJA UNA ACTIVIDAD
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
                    "¿Estás seguro de que deseas dar de baja " +
                    "la actividad \"" +
                    seleccionada.Nombre + "\"?",
                    "Confirmar baja",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning,
                    MessageBoxResult.No);

            if (respuesta == MessageBoxResult.Yes)
            {
                actividades.Remove(seleccionada);

                inicializando = true;

                CargarFiltros();

                inicializando = false;

                ActualizarListado();

                MessageBox.Show(
                    "La actividad se ha dado de baja correctamente.",
                    "Actividad eliminada",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }

        // VOLVER AL MENÚ PRINCIPAL
        private void btnVolver_Click(
            object sender,
            RoutedEventArgs e)
        {
            Close();
        }
    }
}

