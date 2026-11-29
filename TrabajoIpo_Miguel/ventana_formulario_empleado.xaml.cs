
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using Microsoft.Win32;

namespace Eventos
{
    public partial class ventana_formulario_empleado : Window
    {
        private Empleado empleadoOriginal;

        private string codigoEmpleado;

        private string rutaFoto = "";

        public Empleado EmpleadoGuardado { get; private set; }

        // Constructor para añadir o editar empleados
        public ventana_formulario_empleado(
            string codigoNuevo,
            Empleado empleadoEditar = null)
        {
            InitializeComponent();

            codigoEmpleado = codigoNuevo;
            empleadoOriginal = empleadoEditar;

            if (empleadoOriginal != null)
            {
                txtTitulo.Text = "EDITAR EMPLEADO";

                btnGuardar.Content = "Guardar cambios";

                CargarDatosEmpleado();
            }
            else
            {
                txtTitulo.Text = "NUEVO EMPLEADO";

                btnGuardar.Content = "Guardar empleado";
            }
        }

        // Cargar los datos del empleado seleccionado
        private void CargarDatosEmpleado()
        {
            txtNombre.Text = empleadoOriginal.Nombre;
            txtApellidos.Text = empleadoOriginal.Apellidos;

            txtTelefono.Text = empleadoOriginal.Telefono;
            txtEmail.Text = empleadoOriginal.Email;

            txtFormacion.Text = empleadoOriginal.Formacion;

            txtRestricciones.Text =
                empleadoOriginal.Restricciones == "Sin restricciones"
                ? ""
                : empleadoOriginal.Restricciones;

            SeleccionarCombo(
                cmbFuncion,
                empleadoOriginal.Funcion);

            SeleccionarCombo(
                cmbDisponibilidad,
                empleadoOriginal.Disponibilidad);

            CargarIdiomas();

            rutaFoto = empleadoOriginal.Foto ?? "";

            MostrarFoto();
        }

        // Seleccionar un elemento de un ComboBox
        private void SeleccionarCombo(
            ComboBox combo,
            string valor)
        {
            foreach (ComboBoxItem item in combo.Items)
            {
                if (item.Content.ToString() == valor)
                {
                    combo.SelectedItem = item;
                    break;
                }
            }
        }

        // Obtener el valor seleccionado
        private string ObtenerCombo(ComboBox combo)
        {
            ComboBoxItem item =
                combo.SelectedItem as ComboBoxItem;

            if (item == null)
                return "";

            return item.Content.ToString();
        }

        // Cargar los idiomas al editar
        private void CargarIdiomas()
        {
            List<string> idiomas =
                (empleadoOriginal.Idiomas ?? "")
                .Split(',')
                .Select(i => i.Trim())
                .Where(i => i != "")
                .ToList();

            chkEspanol.IsChecked =
                idiomas.Contains("Español");

            chkIngles.IsChecked =
                idiomas.Contains("Inglés");

            chkFrances.IsChecked =
                idiomas.Contains("Francés");

            chkAleman.IsChecked =
                idiomas.Contains("Alemán");

            chkItaliano.IsChecked =
                idiomas.Contains("Italiano");

            chkPortugues.IsChecked =
                idiomas.Contains("Portugués");

            string[] idiomasPrincipales =
            {
                "Español",
                "Inglés",
                "Francés",
                "Alemán",
                "Italiano",
                "Portugués"
            };

            List<string> otrosIdiomas = idiomas
                .Where(i => !idiomasPrincipales.Contains(i))
                .ToList();

            txtOtrosIdiomas.Text =
                string.Join(", ", otrosIdiomas);
        }

        // Obtener todos los idiomas seleccionados
        private string ObtenerIdiomas()
        {
            List<string> idiomas = new List<string>();

            if (chkEspanol.IsChecked == true)
                idiomas.Add("Español");

            if (chkIngles.IsChecked == true)
                idiomas.Add("Inglés");

            if (chkFrances.IsChecked == true)
                idiomas.Add("Francés");

            if (chkAleman.IsChecked == true)
                idiomas.Add("Alemán");

            if (chkItaliano.IsChecked == true)
                idiomas.Add("Italiano");

            if (chkPortugues.IsChecked == true)
                idiomas.Add("Portugués");

            // Añadir otros idiomas escritos manualmente
            if (!string.IsNullOrWhiteSpace(
                txtOtrosIdiomas.Text))
            {
                string[] otros =
                    txtOtrosIdiomas.Text.Split(',');

                foreach (string idioma in otros)
                {
                    string texto = idioma.Trim();

                    if (!string.IsNullOrWhiteSpace(texto))
                    {
                        idiomas.Add(texto);
                    }
                }
            }

            return string.Join(
                ", ",
                idiomas.Distinct(
                    StringComparer.OrdinalIgnoreCase));
        }

        // Seleccionar una fotografía del ordenador
        private void btnSeleccionarFoto_Click(
            object sender,
            RoutedEventArgs e)
        {
            OpenFileDialog dialogo = new OpenFileDialog();

            dialogo.Title = "Seleccionar fotografía del empleado";

            dialogo.Filter =
                "Archivos de imagen|*.jpg;*.jpeg;*.png;*.bmp";

            dialogo.Multiselect = false;

            if (dialogo.ShowDialog() == true)
            {
                string fotoAnterior = rutaFoto;

                rutaFoto = dialogo.FileName;

                if (!MostrarFoto())
                {
                    rutaFoto = fotoAnterior;

                    MostrarFoto();

                    MessageBox.Show(
                        "No se ha podido cargar la fotografía.",
                        "Error de imagen",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                }
            }
        }

        // Mostrar la fotografía seleccionada
        private bool MostrarFoto()
        {
            imgEmpleado.Source = null;

            imgEmpleado.Visibility = Visibility.Collapsed;

            panelSinFoto.Visibility = Visibility.Visible;

            btnQuitarFoto.IsEnabled =
                !string.IsNullOrWhiteSpace(rutaFoto);

            if (string.IsNullOrWhiteSpace(rutaFoto))
                return true;

            try
            {
                BitmapImage imagen = new BitmapImage();

                imagen.BeginInit();

                imagen.UriSource = new Uri(
                    rutaFoto,
                    UriKind.RelativeOrAbsolute);

                imagen.CacheOption =
                    BitmapCacheOption.OnLoad;

                imagen.EndInit();

                imgEmpleado.Source = imagen;

                imgEmpleado.Visibility = Visibility.Visible;

                panelSinFoto.Visibility = Visibility.Collapsed;

                return true;
            }
            catch
            {
                imgEmpleado.Source = null;

                imgEmpleado.Visibility = Visibility.Collapsed;

                panelSinFoto.Visibility = Visibility.Visible;

                return false;
            }
        }

        // Quitar la fotografía
        private void btnQuitarFoto_Click(
            object sender,
            RoutedEventArgs e)
        {
            rutaFoto = "";

            MostrarFoto();
        }

        // Guardar el empleado
        private void btnGuardar_Click(
            object sender,
            RoutedEventArgs e)
        {
            string nombre = txtNombre.Text.Trim();

            string apellidos = txtApellidos.Text.Trim();

            string telefono = txtTelefono.Text.Trim();

            string email = txtEmail.Text.Trim();

            string funcion = ObtenerCombo(cmbFuncion);

            string idiomas = ObtenerIdiomas();

            string formacion = txtFormacion.Text.Trim();

            string disponibilidad =
                ObtenerCombo(cmbDisponibilidad);

            string restricciones =
                txtRestricciones.Text.Trim();

            // Comprobar los campos obligatorios
            if (string.IsNullOrWhiteSpace(nombre) ||
                string.IsNullOrWhiteSpace(apellidos) ||
                string.IsNullOrWhiteSpace(telefono) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(funcion) ||
                string.IsNullOrWhiteSpace(idiomas) ||
                string.IsNullOrWhiteSpace(formacion) ||
                string.IsNullOrWhiteSpace(disponibilidad))
            {
                MessageBox.Show(
                    "Completa todos los campos obligatorios (*).",
                    "Datos incompletos",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            // Si no hay restricciones
            if (string.IsNullOrWhiteSpace(restricciones))
            {
                restricciones = "Sin restricciones";
            }

            // Crear el empleado con los datos del formulario
            EmpleadoGuardado = new Empleado
            {
                Codigo = empleadoOriginal == null
                    ? codigoEmpleado
                    : empleadoOriginal.Codigo,

                Nombre = nombre,

                Apellidos = apellidos,

                Funcion = funcion,

                Telefono = telefono,

                Email = email,

                Idiomas = idiomas,

                Formacion = formacion,

                Disponibilidad = disponibilidad,

                Restricciones = restricciones,

                Foto = rutaFoto
            };

            DialogResult = true;
        }

        // Cancelar sin guardar cambios
        private void btnCancelar_Click(
            object sender,
            RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}

