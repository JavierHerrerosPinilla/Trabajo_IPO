
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Eventos
{
    public partial class control_reservas : UserControl
    {
        private List<Reserva> reservas = new List<Reserva>();

        private bool inicializando = true;

        public control_reservas()
        {
            InitializeComponent();

            CargarReservasEjemplo();

            cmbAlojamiento.SelectedIndex = 0;

            inicializando = false;

            ActualizarListado();
            ActualizarBotones();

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
            if (colId != null) colId.Header = GestorIdiomas.ObtenerTexto("LocResColId");
            if (colCliente != null) colCliente.Header = GestorIdiomas.ObtenerTexto("LocResColCliente");
            if (colAlojamiento != null) colAlojamiento.Header = GestorIdiomas.ObtenerTexto("LocResColAlojamiento");
            if (colEntrada != null) colEntrada.Header = GestorIdiomas.ObtenerTexto("LocResColEntrada");
            if (colSalida != null) colSalida.Header = GestorIdiomas.ObtenerTexto("LocResColSalida");
            if (colOcupantes != null) colOcupantes.Header = GestorIdiomas.ObtenerTexto("LocResColOcupantes");
            if (colEstado != null) colEstado.Header = GestorIdiomas.ObtenerTexto("LocResColEstado");

            bool anterior = inicializando;
            inicializando = true;
            try
            {
                GestorIdiomas.RefrescarCombo(cmbAlojamiento);
            }
            finally
            {
                inicializando = anterior;
            }

            ActualizarListado();
        }

        // ======================================
        // CARGAR RESERVAS DE EJEMPLO
        // ======================================

        private void CargarReservasEjemplo()
        {
            reservas.Add(new Reserva
            {
                Id = "R-012",
                Cliente = "Marta López",
                Alojamiento = "B-01",
                Entrada = new DateTime(2027, 7, 12),
                Salida = new DateTime(2027, 7, 19),
                Ocupantes = 2,
                Estado = "Confirmada"
            });

            reservas.Add(new Reserva
            {
                Id = "R-013",
                Cliente = "Pedro Sanz",
                Alojamiento = "P-02",
                Entrada = new DateTime(2027, 7, 3),
                Salida = new DateTime(2027, 7, 10),
                Ocupantes = 3,
                Estado = "Finalizada"
            });

            reservas.Add(new Reserva
            {
                Id = "R-014",
                Cliente = "Laura Gil",
                Alojamiento = "P-01",
                Entrada = new DateTime(2027, 7, 20),
                Salida = new DateTime(2027, 7, 27),
                Ocupantes = 4,
                Estado = "Confirmada"
            });

            reservas.Add(new Reserva
            {
                Id = "R-015",
                Cliente = "Jorge Ríos",
                Alojamiento = "B-02",
                Entrada = new DateTime(2027, 8, 2),
                Salida = new DateTime(2027, 8, 7),
                Ocupantes = 4,
                Estado = "Confirmada"
            });

            reservas.Add(new Reserva
            {
                Id = "R-016",
                Cliente = "Sonia Vera",
                Alojamiento = "M-01",
                Entrada = new DateTime(2027, 8, 10),
                Salida = new DateTime(2027, 8, 15),
                Ocupantes = 2,
                Estado = "Cancelada"
            });
        }

        // ======================================
        // ACTUALIZAR LISTADO Y APLICAR FILTROS
        // ======================================

        private void ActualizarListado()
        {
            if (inicializando)
                return;

            IEnumerable<Reserva> filtradas = reservas;

            Reserva seleccionada =
                dgReservas.SelectedItem as Reserva;

            if (dpDesde.SelectedDate.HasValue)
            {
                DateTime desde =
                    dpDesde.SelectedDate.Value.Date;

                filtradas = filtradas.Where(
                    r => r.Salida.Date > desde);
            }

            if (dpHasta.SelectedDate.HasValue)
            {
                DateTime hasta =
                    dpHasta.SelectedDate.Value.Date;

                filtradas = filtradas.Where(
                    r => r.Entrada.Date <= hasta);
            }

            ComboBoxItem seleccionado =
                cmbAlojamiento.SelectedItem as ComboBoxItem;

            if (seleccionado != null)
            {
                string alojamiento = seleccionado.Tag != null
                    ? seleccionado.Tag.ToString()
                    : (seleccionado.Content != null ? seleccionado.Content.ToString() : "Todos");

                if (alojamiento != "Todos")
                {
                    filtradas = filtradas.Where(
                        r => r.Alojamiento == alojamiento);
                }
            }

            string busqueda =
                txtBuscarCliente.Text.Trim();

            if (!string.IsNullOrWhiteSpace(busqueda))
            {
                filtradas = filtradas.Where(
                    r => r.Cliente.IndexOf(
                        busqueda,
                        StringComparison.OrdinalIgnoreCase) >= 0);
            }

            List<Reserva> resultado = filtradas.ToList();

            dgReservas.ItemsSource = null;
            dgReservas.ItemsSource = resultado;

            // Mantener la selección si sigue visible

            if (seleccionada != null &&
                resultado.Contains(seleccionada))
            {
                dgReservas.SelectedItem = seleccionada;
            }

            txtNumeroReservas.Text =
                resultado.Count == 1
                ? GestorIdiomas.ObtenerTexto("LocResCountSingular")
                : GestorIdiomas.ObtenerFormato("LocResCountPlural", resultado.Count);

            ActualizarBotones();
        }

        // ======================================
        // ACTUALIZAR ESTADO DE LOS BOTONES
        // ======================================

        private void ActualizarBotones()
        {
            Reserva reserva =
                dgReservas.SelectedItem as Reserva;

            bool reservaEditable =
                reserva != null &&
                reserva.Estado != "Cancelada" &&
                reserva.Estado != "Finalizada";

            btnEditarReserva.IsEnabled = reservaEditable;

            btnCancelarReserva.IsEnabled = reservaEditable;
        }

        // ======================================
        // CAMBIO DE FILTROS
        // ======================================

        private void Filtro_Changed(
            object sender,
            EventArgs e)
        {
            if (!inicializando)
            {
                ActualizarListado();
            }
        }

        // ======================================
        // SELECCIÓN DE UNA RESERVA
        // ======================================

        private void dgReservas_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            if (!inicializando)
            {
                ActualizarBotones();
            }
        }

        // ======================================
        // LIMPIAR FILTROS
        // ======================================

        private void btnLimpiarFiltros_Click(
            object sender,
            RoutedEventArgs e)
        {
            inicializando = true;

            dpDesde.SelectedDate = null;

            dpHasta.SelectedDate = null;

            cmbAlojamiento.SelectedIndex = 0;

            txtBuscarCliente.Clear();

            inicializando = false;

            ActualizarListado();
        }

        // ======================================
        // NUEVA RESERVA
        // ======================================

        private void btnNuevaReserva_Click(
            object sender,
            RoutedEventArgs e)
        {
            AbrirFormularioNuevaReserva();
        }

        public void PrepararReservaDesdeDisponibilidad(
            string codigoAlojamiento,
            DateTime fechaEntrada,
            bool abrirFormulario = true)
        {
            inicializando = true;
            try
            {
                dpDesde.SelectedDate = fechaEntrada.Date;
                dpHasta.SelectedDate = null;
                txtBuscarCliente.Clear();

                bool encontrado = false;
                if (!string.IsNullOrWhiteSpace(codigoAlojamiento))
                {
                    foreach (ComboBoxItem item in cmbAlojamiento.Items)
                    {
                        string valor = item.Tag != null
                            ? item.Tag.ToString()
                            : (item.Content != null ? item.Content.ToString() : "");

                        if (valor == codigoAlojamiento)
                        {
                            cmbAlojamiento.SelectedItem = item;
                            encontrado = true;
                            break;
                        }
                    }
                }

                if (!encontrado)
                {
                    cmbAlojamiento.SelectedIndex = 0;
                }
            }
            finally
            {
                inicializando = false;
            }

            ActualizarListado();

            if (abrirFormulario)
            {
                string codigo = codigoAlojamiento;
                DateTime entrada = fechaEntrada.Date;
                Dispatcher.BeginInvoke(
                    new Action(() => AbrirFormularioNuevaReserva(codigo, entrada)),
                    System.Windows.Threading.DispatcherPriority.Loaded);
            }
        }

        private void AbrirFormularioNuevaReserva(
            string alojamientoInicial = null,
            DateTime? fechaEntradaInicial = null)
        {
            ventana_formulario_reserva formulario =
                new ventana_formulario_reserva(reservas, null, alojamientoInicial, fechaEntradaInicial);

            formulario.Owner = Window.GetWindow(this);

            if (formulario.ShowDialog() == true)
            {
                reservas.Add(formulario.ReservaGuardada);

                btnLimpiarFiltros_Click(null, null);

                dgReservas.SelectedItem =
                    formulario.ReservaGuardada;

                dgReservas.ScrollIntoView(
                    formulario.ReservaGuardada);

                MessageBox.Show(
                    Window.GetWindow(this),
                    GestorIdiomas.ObtenerTexto("LocResCreadaMsg"),
                    GestorIdiomas.ObtenerTexto("LocResGuardadaTitulo"),
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }

        // ======================================
        // EDITAR RESERVA
        // ======================================

        private void btnEditarReserva_Click(
            object sender,
            RoutedEventArgs e)
        {
            Reserva seleccionada =
                dgReservas.SelectedItem as Reserva;

            if (seleccionada == null)
                return;

            if (seleccionada.Estado == "Cancelada" ||
                seleccionada.Estado == "Finalizada")
            {
                MessageBox.Show(
                    Window.GetWindow(this),
                    GestorIdiomas.ObtenerTexto("LocResNoEditableMsg"),
                    GestorIdiomas.ObtenerTexto("LocResNoEditableTitulo"),
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            ventana_formulario_reserva formulario =
                new ventana_formulario_reserva(
                    reservas, seleccionada);

            formulario.Owner = Window.GetWindow(this);

            if (formulario.ShowDialog() == true)
            {
                Reserva modificada =
                    formulario.ReservaGuardada;

                seleccionada.Cliente =
                    modificada.Cliente;

                seleccionada.Telefono =
                    modificada.Telefono;

                seleccionada.Email =
                    modificada.Email;

                seleccionada.Alojamiento =
                    modificada.Alojamiento;

                seleccionada.Entrada =
                    modificada.Entrada;

                seleccionada.Salida =
                    modificada.Salida;

                seleccionada.Ocupantes =
                    modificada.Ocupantes;

                seleccionada.HoraEntrada =
                    modificada.HoraEntrada;

                seleccionada.HoraSalida =
                    modificada.HoraSalida;

                seleccionada.SolicitudesEspeciales =
                    modificada.SolicitudesEspeciales;

                seleccionada.Observaciones =
                    modificada.Observaciones;

                ActualizarListado();

                MessageBox.Show(
                    Window.GetWindow(this),
                    GestorIdiomas.ObtenerTexto("LocResModificadaMsg"),
                    GestorIdiomas.ObtenerTexto("LocComunCambiosGuardadosTitulo"),
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }

        // ======================================
        // CANCELAR RESERVA
        // ======================================

        private void btnCancelarReserva_Click(
            object sender,
            RoutedEventArgs e)
        {
            Reserva reserva =
                dgReservas.SelectedItem as Reserva;

            if (reserva == null ||
                reserva.Estado == "Cancelada" ||
                reserva.Estado == "Finalizada")
            {
                return;
            }

            MessageBoxResult respuesta = MessageBox.Show(
                Window.GetWindow(this),
                GestorIdiomas.ObtenerFormato("LocResMsgConfirmarCancel", reserva.Id + " (" + reserva.Cliente + ")"),
                GestorIdiomas.ObtenerTexto("LocResCancelar"),
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning,
                MessageBoxResult.No);

            if (respuesta == MessageBoxResult.Yes)
            {
                reserva.Estado = "Cancelada";

                ActualizarListado();

                MessageBox.Show(
                    Window.GetWindow(this),
                    GestorIdiomas.ObtenerTexto("LocResCanceladaMsg"),
                    GestorIdiomas.ObtenerTexto("LocResCanceladaTitulo"),
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }
    }
}
