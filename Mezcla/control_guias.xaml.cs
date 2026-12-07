using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Eventos
{
    public partial class control_guias : UserControl
    {
        private List<Empleado> empleados =
            new List<Empleado>();

        private int siguienteCodigoEmpleado = 5;

        private bool inicializando = true;

        public control_guias()
        {
            InitializeComponent();

            CargarEmpleados();

            cmbFuncion.SelectedIndex = 0;
            cmbIdioma.SelectedIndex = 0;
            cmbDisponibilidad.SelectedIndex = 0;

            inicializando = false;

            ActualizarListado();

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
                GestorIdiomas.RefrescarCombo(cmbFuncion);
                GestorIdiomas.RefrescarCombo(cmbIdioma);
                GestorIdiomas.RefrescarCombo(cmbDisponibilidad);
            }
            finally
            {
                inicializando = anterior;
            }

            ActualizarListado();
        }

        private void OnTemaCambiado()
        {
            if (dgEmpleados != null)
                MostrarEmpleado(dgEmpleados.SelectedItem as Empleado);
        }

        // ==========================================
        // CARGAR EMPLEADOS DE EJEMPLO
        // ==========================================

        private void CargarEmpleados()
        {
            empleados = new List<Empleado>
            {
                new Empleado
                {
                    Codigo = "E-01",
                    Nombre = "Laura",
                    Apellidos = "Martínez",
                    Funcion = "Guía",
                    Telefono = "600000001",
                    Email = "laura@example.com",
                    Idiomas = "Español, Inglés, Francés",
                    Formacion = "Técnico Superior en Guía, Información y Asistencias Turísticas",
                    Disponibilidad = "Disponible",
                    Restricciones = "Sin restricciones",
                    Foto = ""
                },

                new Empleado
                {
                    Codigo = "E-02",
                    Nombre = "Carlos",
                    Apellidos = "Romero",
                    Funcion = "Monitor",
                    Telefono = "600000002",
                    Email = "carlos@example.com",
                    Idiomas = "Español, Inglés",
                    Formacion = "Monitor de ocio y tiempo libre",
                    Disponibilidad = "Disponibilidad parcial",
                    Restricciones = "Disponible por las mañanas",
                    Foto = ""
                },

                new Empleado
                {
                    Codigo = "E-03",
                    Nombre = "Elena",
                    Apellidos = "García",
                    Funcion = "Monitor",
                    Telefono = "600000003",
                    Email = "elena@example.com",
                    Idiomas = "Español, Inglés, Alemán",
                    Formacion = "Técnico Superior en Enseñanza y Animación Sociodeportiva",
                    Disponibilidad = "Disponible",
                    Restricciones = "Sin restricciones",
                    Foto = ""
                },

                new Empleado
                {
                    Codigo = "E-04",
                    Nombre = "David",
                    Apellidos = "Sánchez",
                    Funcion = "Guía",
                    Telefono = "600000004",
                    Email = "david@example.com",
                    Idiomas = "Español, Francés, Italiano",
                    Formacion = "Guía de actividades en el medio natural",
                    Disponibilidad = "Disponibilidad parcial",
                    Restricciones = "No disponible los domingos",
                    Foto = ""
                }
            };
        }

        // ==========================================
        // OBTENER VALOR DE UN FILTRO
        // ==========================================

        private string ObtenerFiltro(ComboBox combo)
        {
            if (combo == null)
                return "Todos";

            ComboBoxItem seleccionado =
                combo.SelectedItem as ComboBoxItem;

            if (seleccionado == null)
                return "Todos";

            return seleccionado.Tag != null
                ? seleccionado.Tag.ToString()
                : (seleccionado.Content != null ? seleccionado.Content.ToString() : "Todos");
        }

        // ==========================================
        // ACTUALIZAR LISTADO DE EMPLEADOS
        // ==========================================

        private void ActualizarListado()
        {
            if (inicializando ||
                dgEmpleados == null ||
                txtNumeroEmpleados == null)
            {
                return;
            }

            Empleado seleccionAnterior =
                dgEmpleados.SelectedItem as Empleado;

            IEnumerable<Empleado> filtrados =
                empleados;

            string funcion =
                ObtenerFiltro(cmbFuncion);

            string idioma =
                ObtenerFiltro(cmbIdioma);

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
                    (e.Idiomas ?? "").Split(',')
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

            List<Empleado> resultado =
                filtrados.ToList();

            dgEmpleados.ItemsSource = null;

            dgEmpleados.ItemsSource = resultado;

            txtNumeroEmpleados.Text =
                resultado.Count == 1
                ? GestorIdiomas.ObtenerTexto("LocGuiasCountSingular")
                : GestorIdiomas.ObtenerFormato("LocGuiasCountPlural", resultado.Count);

            // Mantener la selección anterior si existe

            if (seleccionAnterior != null &&
                resultado.Contains(seleccionAnterior))
            {
                dgEmpleados.SelectedItem =
                    seleccionAnterior;
            }
            else if (resultado.Count > 0)
            {
                dgEmpleados.SelectedIndex = 0;
            }
            else
            {
                MostrarEmpleado(null);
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
            LimpiarFiltros();

            ActualizarListado();
        }

        private void LimpiarFiltros()
        {
            inicializando = true;

            cmbFuncion.SelectedIndex = 0;
            cmbIdioma.SelectedIndex = 0;
            cmbDisponibilidad.SelectedIndex = 0;

            inicializando = false;
        }

        // ==========================================
        // SELECCIONAR EMPLEADO
        // ==========================================

        private void dgEmpleados_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            if (inicializando ||
                panelDetalles == null ||
                txtSinSeleccion == null ||
                btnEditarEmpleado == null ||
                btnBajaEmpleado == null)
            {
                return;
            }

            Empleado seleccionado =
                dgEmpleados.SelectedItem as Empleado;

            MostrarEmpleado(seleccionado);
        }

        // ==========================================
        // MOSTRAR FICHA DEL EMPLEADO
        // ==========================================

        private void MostrarEmpleado(Empleado empleado)
        {
            bool haySeleccion = empleado != null;

            btnEditarEmpleado.IsEnabled =
                haySeleccion;

            btnBajaEmpleado.IsEnabled =
                haySeleccion;

            if (!haySeleccion)
            {
                panelDetalles.DataContext = null;

                panelDetalles.Visibility =
                    Visibility.Collapsed;

                txtSinSeleccion.Visibility =
                    Visibility.Visible;

                return;
            }

            panelDetalles.Visibility =
                Visibility.Visible;

            txtSinSeleccion.Visibility =
                Visibility.Collapsed;

            panelDetalles.DataContext = null;
            panelDetalles.DataContext = empleado;

            string dispTraducida = GestorIdiomas.TraducirDisponibilidadGuia(empleado.Disponibilidad);
            txtEstadoEmpleado.Text = dispTraducida;
            if (txtEstadoDetalleEmpleado != null)
                txtEstadoDetalleEmpleado.Text = dispTraducida;

            MostrarFoto(empleado);

            // Color según la disponibilidad

            switch (empleado.Disponibilidad)
            {
                case "Disponible":

                    txtEstadoEmpleado.Foreground =
                        GestorTemas.ObtenerBrush("ThemeGuiaDisponible");

                    break;

                case "Disponibilidad parcial":

                    txtEstadoEmpleado.Foreground =
                        GestorTemas.ObtenerBrush("ThemeGuiaParcial");

                    break;

                case "No disponible":

                    txtEstadoEmpleado.Foreground =
                        GestorTemas.ObtenerBrush("ThemeGuiaNoDisponible");

                    break;

                default:

                    txtEstadoEmpleado.Foreground =
                        GestorTemas.ObtenerBrush("ThemeTextSecondary");

                    break;
            }
        }

        // ==========================================
        // MOSTRAR FOTOGRAFÍA
        // ==========================================

        private void MostrarFoto(Empleado empleado)
        {
            imgEmpleado.Source = null;

            imgEmpleado.Visibility =
                Visibility.Collapsed;

            panelSinFoto.Visibility =
                Visibility.Visible;

            if (string.IsNullOrWhiteSpace(empleado.Foto))
                return;

            try
            {
                BitmapImage imagen =
                    new BitmapImage();

                imagen.BeginInit();

                if (empleado.Foto.StartsWith("/imagenes/"))
                {
                    imagen.UriSource = new Uri(
                        "pack://application:,,," + empleado.Foto,
                        UriKind.Absolute);
                }
                else
                {
                    imagen.UriSource = new Uri(
                        empleado.Foto,
                        UriKind.RelativeOrAbsolute);
                }

                imagen.CacheOption =
                    BitmapCacheOption.OnLoad;

                imagen.EndInit();

                imgEmpleado.Source = imagen;

                imgEmpleado.Visibility =
                    Visibility.Visible;

                panelSinFoto.Visibility =
                    Visibility.Collapsed;
            }
            catch (Exception)
            {
                imgEmpleado.Source = null;

                imgEmpleado.Visibility =
                    Visibility.Collapsed;

                panelSinFoto.Visibility =
                    Visibility.Visible;
            }
        }

        // ==========================================
        // NUEVO EMPLEADO
        // ==========================================

        private void btnNuevoEmpleado_Click(
            object sender,
            RoutedEventArgs e)
        {
            string codigo =
                "E-" + siguienteCodigoEmpleado.ToString("00");

            ventana_formulario_empleado formulario =
                new ventana_formulario_empleado(codigo);

            formulario.Owner =
                Window.GetWindow(this);

            if (formulario.ShowDialog() == true)
            {
                empleados.Add(
                    formulario.EmpleadoGuardado);

                siguienteCodigoEmpleado++;

                LimpiarFiltros();

                ActualizarListado();

                dgEmpleados.SelectedItem =
                    formulario.EmpleadoGuardado;

                dgEmpleados.ScrollIntoView(
                    formulario.EmpleadoGuardado);

                MessageBox.Show(
                    Window.GetWindow(this),
                    GestorIdiomas.ObtenerTexto("LocGuiasAnadidoMsg"),
                    GestorIdiomas.ObtenerTexto("LocGuiasGuardadoTitulo"),
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }

        // ==========================================
        // EDITAR EMPLEADO
        // ==========================================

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

            formulario.Owner =
                Window.GetWindow(this);

            if (formulario.ShowDialog() == true)
            {
                Empleado modificado =
                    formulario.EmpleadoGuardado;

                seleccionado.Nombre =
                    modificado.Nombre;

                seleccionado.Apellidos =
                    modificado.Apellidos;

                seleccionado.Funcion =
                    modificado.Funcion;

                seleccionado.Telefono =
                    modificado.Telefono;

                seleccionado.Email =
                    modificado.Email;

                seleccionado.Idiomas =
                    modificado.Idiomas;

                seleccionado.Formacion =
                    modificado.Formacion;

                seleccionado.Disponibilidad =
                    modificado.Disponibilidad;

                seleccionado.Restricciones =
                    modificado.Restricciones;

                seleccionado.Foto =
                    modificado.Foto;

                LimpiarFiltros();

                ActualizarListado();

                dgEmpleados.SelectedItem =
                    seleccionado;

                dgEmpleados.ScrollIntoView(
                    seleccionado);

                MostrarEmpleado(seleccionado);

                MessageBox.Show(
                    Window.GetWindow(this),
                    GestorIdiomas.ObtenerTexto("LocGuiasModificadoMsg"),
                    GestorIdiomas.ObtenerTexto("LocComunCambiosGuardadosTitulo"),
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }

        // ==========================================
        // ELIMINAR EMPLEADO
        // ==========================================

        private void btnBajaEmpleado_Click(
            object sender,
            RoutedEventArgs e)
        {
            Empleado seleccionado =
                dgEmpleados.SelectedItem as Empleado;

            if (seleccionado == null)
                return;

            MessageBoxResult respuesta =
                MessageBox.Show(
                    Window.GetWindow(this),
                    GestorIdiomas.ObtenerFormato("LocGuiasEliminarMsg", seleccionado.NombreCompleto),
                    GestorIdiomas.ObtenerTexto("LocComunConfirmarElimTitulo"),
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning,
                    MessageBoxResult.No);

            if (respuesta == MessageBoxResult.Yes)
            {
                empleados.Remove(seleccionado);

                ActualizarListado();

                MessageBox.Show(
                    Window.GetWindow(this),
                    GestorIdiomas.ObtenerTexto("LocGuiasEliminadoMsg"),
                    GestorIdiomas.ObtenerTexto("LocGuiasEliminadoTitulo"),
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }
    }
}