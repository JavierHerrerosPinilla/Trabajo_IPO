
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Eventos
{
    public partial class ventana_formulario_actividad : Window
    {
        private string codigoActividad;

        public Actividad ActividadGuardada { get; private set; }

        public ventana_formulario_actividad(
            string codigoNuevo,
            Actividad actividadEditar = null)
        {
            InitializeComponent();

            CargarAreas();
            CargarMonitores();

            if (actividadEditar == null)
            {
                codigoActividad = codigoNuevo;

                txtTitulo.Text = GestorIdiomas.ObtenerTexto("LocFormActCabecera");
                btnGuardar.Content = GestorIdiomas.ObtenerTexto("LocFormActGuardar");
            }
            else
            {
                codigoActividad = actividadEditar.Codigo;

                txtTitulo.Text = GestorIdiomas.ObtenerTexto("LocFormActCabeceraEditar");
                btnGuardar.Content = GestorIdiomas.ObtenerTexto("LocCfgGuardar");

                CargarDatosActividad(actividadEditar);
            }

            txtNombre.Focus();
        }

        // CARGAR ÁREAS

        private void CargarAreas()
        {
            cmbArea.Items.Add("Zona natural");
            cmbArea.Items.Add("Zona ecuestre");
            cmbArea.Items.Add("Zona infantil");
            cmbArea.Items.Add("Zona deportiva");
            cmbArea.Items.Add("Piscina");
            cmbArea.Items.Add("Zona de ocio");
            cmbArea.Items.Add("Otras zonas");
        }

        // CARGAR MONITORES

        private void CargarMonitores()
        {
            List<string> monitores = new List<string>
            {
                "Carlos Romero",
                "Elena García",
                "David Sánchez",
                "Laura Martínez"
            };

            foreach (string monitor in monitores)
            {
                CheckBox checkBox = new CheckBox();

                checkBox.Content = monitor;

                panelMonitores.Children.Add(checkBox);
            }
        }

        // CARGAR DATOS AL EDITAR

        private void CargarDatosActividad(Actividad actividad)
        {
            txtNombre.Text = actividad.Nombre;
            txtDescripcion.Text = actividad.Descripcion;
            cmbArea.Text = actividad.Area;

            txtHoraInicio.Text = actividad.HoraInicio;
            txtHoraFin.Text = actividad.HoraFin;

            txtCupoMinimo.Text = actividad.CupoMinimo.ToString();
            txtCupoMaximo.Text = actividad.CupoMaximo.ToString();

            txtMateriales.Text = actividad.Materiales;

            // Seleccionar monitores

            foreach (string monitor in actividad.Monitores)
            {
                bool existe = panelMonitores.Children
                    .OfType<CheckBox>()
                    .Any(c => c.Content.ToString() == monitor);

                if (!existe)
                {
                    CheckBox nuevo = new CheckBox();
                    nuevo.Content = monitor;

                    panelMonitores.Children.Add(nuevo);
                }
            }

            foreach (CheckBox checkBox in
                     panelMonitores.Children.OfType<CheckBox>())
            {
                checkBox.IsChecked = actividad.Monitores.Contains(
                    checkBox.Content.ToString());
            }

            // Seleccionar días

            foreach (CheckBox checkBox in
                     panelDias.Children.OfType<CheckBox>())
            {
                string dia = checkBox.Tag != null
                    ? checkBox.Tag.ToString()
                    : checkBox.Content.ToString();
                checkBox.IsChecked = actividad.Dias.Contains(dia);
            }

            // Seleccionar destinatarios

            rbNinos.IsChecked =
                actividad.Destinatarios == "Niños";

            rbAdultos.IsChecked =
                actividad.Destinatarios == "Adultos";

            rbAmbos.IsChecked =
                actividad.Destinatarios == "Ambos";

            // Cargar precios

            txtPrecioHora.Text = actividad.PrecioHora.HasValue
                ? actividad.PrecioHora.Value.ToString("0.##")
                : "";

            txtPrecioMes.Text = actividad.PrecioMes.HasValue
                ? actividad.PrecioMes.Value.ToString("0.##")
                : "";
        }

        // OBTENER MONITORES SELECCIONADOS

        private List<string> ObtenerMonitores()
        {
            return panelMonitores.Children
                .OfType<CheckBox>()
                .Where(c => c.IsChecked == true)
                .Select(c => c.Content.ToString())
                .ToList();
        }

        // OBTENER DÍAS SELECCIONADOS

        private List<string> ObtenerDias()
        {
            return panelDias.Children
                .OfType<CheckBox>()
                .Where(c => c.IsChecked == true)
                .Select(c => c.Tag != null ? c.Tag.ToString() : c.Content.ToString())
                .ToList();
        }

        // OBTENER DESTINATARIOS

        private string ObtenerDestinatarios()
        {
            if (rbNinos.IsChecked == true)
                return "Niños";

            if (rbAdultos.IsChecked == true)
                return "Adultos";

            if (rbAmbos.IsChecked == true)
                return "Ambos";

            return "";
        }

        // MOSTRAR MENSAJE DE VALIDACIÓN

        private void MostrarAviso(string mensaje)
        {
            MessageBox.Show(
                this,
                mensaje,
                GestorIdiomas.ObtenerTexto("LocFormActAvisoTitulo"),
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
        }

        // GUARDAR ACTIVIDAD

        private void btnGuardar_Click(
            object sender, RoutedEventArgs e)
        {
            // Comprobar campos obligatorios

            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtDescripcion.Text) ||
                string.IsNullOrWhiteSpace(cmbArea.Text))
            {
                MostrarAviso(GestorIdiomas.ObtenerTexto("LocFormActErrNombreArea"));

                return;
            }

            List<string> monitores = ObtenerMonitores();
            List<string> dias = ObtenerDias();

            if (monitores.Count == 0)
            {
                MostrarAviso(GestorIdiomas.ObtenerTexto("LocFormActErrMonitor"));

                return;
            }

            if (dias.Count == 0)
            {
                MostrarAviso(GestorIdiomas.ObtenerTexto("LocFormActErrDia"));

                return;
            }

            // Comprobar horario

            DateTime horaInicio;
            DateTime horaFin;

            if (!DateTime.TryParseExact(
                    txtHoraInicio.Text.Trim(),
                    "HH:mm",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out horaInicio) ||

                !DateTime.TryParseExact(
                    txtHoraFin.Text.Trim(),
                    "HH:mm",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out horaFin))
            {
                MostrarAviso(GestorIdiomas.ObtenerTexto("LocFormActErrHoraFmt"));

                return;
            }

            if (horaFin.TimeOfDay <= horaInicio.TimeOfDay)
            {
                MostrarAviso(GestorIdiomas.ObtenerTexto("LocFormActErrHoraOrden"));

                return;
            }

            // Comprobar cupos

            int cupoMinimo;
            int cupoMaximo;

            if (!int.TryParse(txtCupoMinimo.Text, out cupoMinimo) ||
                !int.TryParse(txtCupoMaximo.Text, out cupoMaximo) ||
                cupoMinimo <= 0 ||
                cupoMaximo <= 0)
            {
                MostrarAviso(GestorIdiomas.ObtenerTexto("LocFormActErrCupos"));

                return;
            }

            if (cupoMaximo < cupoMinimo)
            {
                MostrarAviso(GestorIdiomas.ObtenerTexto("LocFormActErrCupoMaxMin"));

                return;
            }

            // Comprobar destinatarios

            string destinatarios = ObtenerDestinatarios();

            if (destinatarios == "")
            {
                MostrarAviso(GestorIdiomas.ObtenerTexto("LocFormActErrDest"));

                return;
            }

            // Comprobar precios

            decimal? precioHora = null;
            decimal? precioMes = null;

            decimal valor;

            if (!string.IsNullOrWhiteSpace(txtPrecioHora.Text))
            {
                if (!decimal.TryParse(txtPrecioHora.Text, out valor)
                    || valor < 0)
                {
                    MostrarAviso(GestorIdiomas.ObtenerTexto("LocFormActErrPrecioHora"));

                    return;
                }

                precioHora = valor;
            }

            if (!string.IsNullOrWhiteSpace(txtPrecioMes.Text))
            {
                if (!decimal.TryParse(txtPrecioMes.Text, out valor)
                    || valor < 0)
                {
                    MostrarAviso(GestorIdiomas.ObtenerTexto("LocFormActErrPrecioMes"));

                    return;
                }

                precioMes = valor;
            }

            if (!precioHora.HasValue && !precioMes.HasValue)
            {
                MostrarAviso(GestorIdiomas.ObtenerTexto("LocFormActAvisoPrecio"));

                return;
            }

            // Crear la actividad con los datos introducidos

            ActividadGuardada = new Actividad
            {
                Codigo = codigoActividad,
                Nombre = txtNombre.Text.Trim(),
                Descripcion = txtDescripcion.Text.Trim(),
                Area = cmbArea.Text.Trim(),

                Monitores = monitores,
                Dias = dias,

                HoraInicio = horaInicio.ToString("HH:mm"),
                HoraFin = horaFin.ToString("HH:mm"),

                CupoMinimo = cupoMinimo,
                CupoMaximo = cupoMaximo,

                Destinatarios = destinatarios,

                PrecioHora = precioHora,
                PrecioMes = precioMes,

                Materiales = txtMateriales.Text.Trim()
            };

            DialogResult = true;
        }

        // CANCELAR

        private void btnCancelar_Click(
            object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}

