
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Eventos
{
    public partial class ventana_guias : Window
    {
        private List<Empleado> empleados = new List<Empleado>();
        private int siguienteCodigoEmpleado = 5;

        public ventana_guias()
        {
            InitializeComponent();

            CargarEmpleados();

            cmbFuncion.SelectedIndex = 0;
            cmbIdioma.SelectedIndex = 0;
            cmbDisponibilidad.SelectedIndex = 0;

            ActualizarListado();
        }

        // Cargar empleados de ejemplo
        private void CargarEmpleados()
        {
            empleados.Add(new Empleado
            {
                Codigo = "E-01",
                Nombre = "Laura",
                Apellidos = "Martínez",
                Funcion = "Guía",
                Telefono = "600 000 001",
                Email = "laura@example.com",
                Idiomas = "Español, Inglés, Francés",
                Formacion = "Técnico Superior en Guía, " +
                            "Información y Asistencias Turísticas",
                Disponibilidad = "Disponible",
                Restricciones = "Sin restricciones",
                Foto = ""
            });

            empleados.Add(new Empleado
            {
                Codigo = "E-02",
                Nombre = "Carlos",
                Apellidos = "Romero",
                Funcion = "Monitor",
                Telefono = "600 000 002",
                Email = "carlos@example.com",
                Idiomas = "Español, Inglés",
                Formacion = "Técnico Superior en Enseñanza " +
                            "y Animación Sociodeportiva",
                Disponibilidad = "Disponibilidad parcial",
                Restricciones = "Solo disponible en turno de mañana",
                Foto = ""
            });

            empleados.Add(new Empleado
            {
                Codigo = "E-03",
                Nombre = "Elena",
                Apellidos = "García",
                Funcion = "Monitor",
                Telefono = "600 000 003",
                Email = "elena@example.com",
                Idiomas = "Español, Alemán",
                Formacion = "Monitora de ocio y tiempo libre",
                Disponibilidad = "Disponible",
                Restricciones = "Sin restricciones",
                Foto = ""
            });

            empleados.Add(new Empleado
            {
                Codigo = "E-04",
                Nombre = "David",
                Apellidos = "Sánchez",
                Funcion = "Guía",
                Telefono = "600 000 004",
                Email = "david@example.com",
                Idiomas = "Español, Inglés",
                Formacion = "Guía de turismo y educación ambiental",
                Disponibilidad = "Disponibilidad parcial",
                Restricciones = "No disponible durante el mes de julio",
                Foto = ""
            });
        }

        // Obtener el valor seleccionado de un filtro
        private string ObtenerFiltro(ComboBox combo)
        {
            ComboBoxItem seleccionado =
                combo.SelectedItem as ComboBoxItem;

            if (seleccionado == null)
                return "Todos";

            return seleccionado.Content.ToString();
        }

        // Actualizar el listado según los filtros
        private void ActualizarListado()
        {
            IEnumerable<Empleado> filtrados = empleados;

            string funcion = ObtenerFiltro(cmbFuncion);
            string idioma = ObtenerFiltro(cmbIdioma);
            string disponibilidad =
                ObtenerFiltro(cmbDisponibilidad);

            // Filtrar por función
            if (funcion != "Todos")
            {
                filtrados = filtrados.Where(
                    e => e.Funcion == funcion);
            }

            // Filtrar por idioma
            if (idioma != "Todos")
            {
                filtrados = filtrados.Where(e =>
                    e.Idiomas.Split(',')
                    .Any(i => string.Equals(
                        i.Trim(),
                        idioma,
                        StringComparison.OrdinalIgnoreCase)));
            }

            // Filtrar por disponibilidad
            if (disponibilidad != "Todos")
            {
                filtrados = filtrados.Where(
                    e => e.Disponibilidad == disponibilidad);
            }

            List<Empleado> resultado = filtrados.ToList();

            dgEmpleados.ItemsSource = null;
            dgEmpleados.ItemsSource = resultado;

            txtNumeroEmpleados.Text =
                resultado.Count == 1
                ? "1 empleado"
                : resultado.Count + " empleados";

            // Seleccionar el primer empleado
            if (resultado.Count > 0)
            {
                dgEmpleados.SelectedIndex = 0;
            }
            else
            {
                MostrarEmpleado(null);
            }
        }

        // Cuando cambia algún filtro
        private void Filtro_Changed(
            object sender,
            SelectionChangedEventArgs e)
        {
            if (dgEmpleados == null ||
                cmbFuncion == null ||
                cmbIdioma == null ||
                cmbDisponibilidad == null ||
                txtNumeroEmpleados == null)
            {
                return;
            }

            ActualizarListado();
        }

        // Limpiar todos los filtros
        private void btnLimpiarFiltros_Click(
            object sender,
            RoutedEventArgs e)
        {
            cmbFuncion.SelectedIndex = 0;
            cmbIdioma.SelectedIndex = 0;
            cmbDisponibilidad.SelectedIndex = 0;

            ActualizarListado();
        }

        // Cuando seleccionamos un empleado
        private void dgEmpleados_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            if (panelDetalles == null ||
                txtSinSeleccion == null)
            {
                return;
            }

            Empleado seleccionado =
                dgEmpleados.SelectedItem as Empleado;

            MostrarEmpleado(seleccionado);
        }

        // Mostrar la ficha del empleado
        private void MostrarEmpleado(Empleado empleado)
        {
            bool haySeleccion = empleado != null;

            btnEditarEmpleado.IsEnabled = haySeleccion;
            btnBajaEmpleado.IsEnabled = haySeleccion;

            if (!haySeleccion)
            {
                panelDetalles.DataContext = null;
                panelDetalles.Visibility = Visibility.Collapsed;

                txtSinSeleccion.Visibility = Visibility.Visible;

                return;
            }

            panelDetalles.Visibility = Visibility.Visible;
            txtSinSeleccion.Visibility = Visibility.Collapsed;

            panelDetalles.DataContext = empleado;

            MostrarFoto(empleado);

            // Color según la disponibilidad
            switch (empleado.Disponibilidad)
            {
                case "Disponible":

                    txtEstadoEmpleado.Foreground =
                        new SolidColorBrush(
                            Color.FromRgb(56, 102, 65));

                    break;

                case "Disponibilidad parcial":

                    txtEstadoEmpleado.Foreground =
                        new SolidColorBrush(
                            Color.FromRgb(170, 95, 20));

                    break;

                case "No disponible":

                    txtEstadoEmpleado.Foreground =
                        new SolidColorBrush(
                            Color.FromRgb(170, 45, 45));

                    break;

                default:

                    txtEstadoEmpleado.Foreground =
                        Brushes.Gray;

                    break;
            }
        }

        // Mostrar la fotografía
        private void MostrarFoto(Empleado empleado)
        {
            imgEmpleado.Source = null;
            imgEmpleado.Visibility = Visibility.Collapsed;

            panelSinFoto.Visibility = Visibility.Visible;

            if (string.IsNullOrWhiteSpace(empleado.Foto))
                return;

            try
            {
                BitmapImage imagen = new BitmapImage();

                imagen.BeginInit();

                imagen.UriSource = new Uri(
                    empleado.Foto,
                    UriKind.RelativeOrAbsolute);

                imagen.CacheOption = BitmapCacheOption.OnLoad;

                imagen.EndInit();

                imgEmpleado.Source = imagen;

                imgEmpleado.Visibility = Visibility.Visible;

                panelSinFoto.Visibility = Visibility.Collapsed;
            }
            catch
            {
                imgEmpleado.Source = null;

                imgEmpleado.Visibility = Visibility.Collapsed;

                panelSinFoto.Visibility = Visibility.Visible;
            }
        }

        // Nuevo empleado

        private void btnNuevoEmpleado_Click(
            object sender,
            RoutedEventArgs e)
        {
            string codigo =
                "E-" + siguienteCodigoEmpleado.ToString("00");

            ventana_formulario_empleado formulario =
                new ventana_formulario_empleado(codigo);

            formulario.Owner = this;

            if (formulario.ShowDialog() == true)
            {
                empleados.Add(formulario.EmpleadoGuardado);

                siguienteCodigoEmpleado++;

                // Limpiar los filtros para mostrar el nuevo empleado
                cmbFuncion.SelectedIndex = 0;
                cmbIdioma.SelectedIndex = 0;
                cmbDisponibilidad.SelectedIndex = 0;

                ActualizarListado();

                // Seleccionar el empleado que acabamos de añadir
                dgEmpleados.SelectedItem =
                    formulario.EmpleadoGuardado;

                dgEmpleados.ScrollIntoView(
                    formulario.EmpleadoGuardado);

                MessageBox.Show(
                    "El empleado se ha añadido correctamente.",
                    "Empleado guardado",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }


        // Editar empleado

        private void btnEditarEmpleado_Click(
            object sender,
            RoutedEventArgs e)
        {
            Empleado seleccionado =
                dgEmpleados.SelectedItem as Empleado;

            if (seleccionado == null)
                return;

            ventana_formulario_empleado formulario =
                new ventana_formulario_empleado(
                    seleccionado.Codigo,
                    seleccionado);

            formulario.Owner = this;

            if (formulario.ShowDialog() == true)
            {
                Empleado modificado =
                    formulario.EmpleadoGuardado;

                seleccionado.Nombre = modificado.Nombre;

                seleccionado.Apellidos = modificado.Apellidos;

                seleccionado.Funcion = modificado.Funcion;

                seleccionado.Telefono = modificado.Telefono;

                seleccionado.Email = modificado.Email;

                seleccionado.Idiomas = modificado.Idiomas;

                seleccionado.Formacion = modificado.Formacion;

                seleccionado.Disponibilidad =
                    modificado.Disponibilidad;

                seleccionado.Restricciones =
                    modificado.Restricciones;

                seleccionado.Foto = modificado.Foto;

                // Limpiar filtros para mostrar los cambios
                cmbFuncion.SelectedIndex = 0;
                cmbIdioma.SelectedIndex = 0;
                cmbDisponibilidad.SelectedIndex = 0;

                ActualizarListado();

                dgEmpleados.SelectedItem = seleccionado;

                dgEmpleados.ScrollIntoView(seleccionado);

                MostrarEmpleado(seleccionado);

                MessageBox.Show(
                    "Los datos del empleado se han modificado correctamente.",
                    "Cambios guardados",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }


        // Dar de baja a un empleado
        private void btnBajaEmpleado_Click(
            object sender,
            RoutedEventArgs e)
        {
            Empleado seleccionado =
                dgEmpleados.SelectedItem as Empleado;

            if (seleccionado == null)
                return;

            MessageBoxResult respuesta = MessageBox.Show(
                "¿Seguro que deseas dar de baja a " +
                seleccionado.NombreCompleto + "?",
                "Confirmar baja",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (respuesta == MessageBoxResult.Yes)
            {
                empleados.Remove(seleccionado);

                ActualizarListado();

                MessageBox.Show(
                    "El empleado se ha dado de baja correctamente.",
                    "Empleado eliminado",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }

        // Volver al menú principal
        private void btnVolver_Click(
            object sender,
            RoutedEventArgs e)
        {
            Close();
        }
    }
}

