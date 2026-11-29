
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Eventos
{
    public partial class ventana_reservas : Window
    {
        private List<Reserva> reservas = new List<Reserva>();

        public ventana_reservas()
        {
            InitializeComponent();

            CargarReservasEjemplo();

            cmbAlojamiento.SelectedIndex = 0;

            ActualizarListado();
            ActualizarBotones();
        }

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

        private void ActualizarListado()
        {
            IEnumerable<Reserva> filtradas = reservas;

            if (dpDesde.SelectedDate.HasValue)
            {
                DateTime desde = dpDesde.SelectedDate.Value.Date;

                filtradas = filtradas.Where(
                    r => r.Salida.Date > desde);
            }

            if (dpHasta.SelectedDate.HasValue)
            {
                DateTime hasta = dpHasta.SelectedDate.Value.Date;

                filtradas = filtradas.Where(
                    r => r.Entrada.Date <= hasta);
            }

            ComboBoxItem seleccionado =
                cmbAlojamiento.SelectedItem as ComboBoxItem;

            if (seleccionado != null)
            {
                string alojamiento =
                    seleccionado.Content.ToString();

                if (alojamiento != "Todos")
                {
                    filtradas = filtradas.Where(
                        r => r.Alojamiento == alojamiento);
                }
            }

            string busqueda = txtBuscarCliente.Text.Trim();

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

            txtNumeroReservas.Text =
                resultado.Count == 1
                ? "1 reserva"
                : resultado.Count + " reservas";

            ActualizarBotones();
        }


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


        private void Filtro_Changed(
            object sender,
            EventArgs e)
        {
            if (dgReservas != null &&
                txtBuscarCliente != null &&
                cmbAlojamiento != null)
            {
                ActualizarListado();
            }
        }

        private void dgReservas_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            if (btnEditarReserva != null &&
                btnCancelarReserva != null)
            {
                ActualizarBotones();
            }
        }

        private void btnLimpiarFiltros_Click(
            object sender,
            RoutedEventArgs e)
        {
            dpDesde.SelectedDate = null;
            dpHasta.SelectedDate = null;
            cmbAlojamiento.SelectedIndex = 0;
            txtBuscarCliente.Clear();

            ActualizarListado();
        }


        private void btnNuevaReserva_Click(
            object sender,
            RoutedEventArgs e)
        {
            ventana_formulario_reserva formulario =
                new ventana_formulario_reserva(reservas);

            formulario.Owner = this;

            if (formulario.ShowDialog() == true)
            {
                reservas.Add(formulario.ReservaGuardada);

                ActualizarListado();

                MessageBox.Show(
                    "La reserva se ha creado correctamente.",
                    "Reserva guardada",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }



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
                    "No se puede editar una reserva cancelada o finalizada.",
                    "Reserva no editable",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            ventana_formulario_reserva formulario =
                new ventana_formulario_reserva(
                    reservas, seleccionada);

            formulario.Owner = this;

            if (formulario.ShowDialog() == true)
            {
                Reserva modificada = formulario.ReservaGuardada;

                seleccionada.Cliente = modificada.Cliente;
                seleccionada.Telefono = modificada.Telefono;
                seleccionada.Email = modificada.Email;
                seleccionada.Alojamiento = modificada.Alojamiento;
                seleccionada.Entrada = modificada.Entrada;
                seleccionada.Salida = modificada.Salida;
                seleccionada.Ocupantes = modificada.Ocupantes;
                seleccionada.HoraEntrada = modificada.HoraEntrada;
                seleccionada.HoraSalida = modificada.HoraSalida;

                seleccionada.SolicitudesEspeciales =
                    modificada.SolicitudesEspeciales;

                seleccionada.Observaciones =
                    modificada.Observaciones;

                ActualizarListado();

                MessageBox.Show(
                    "La reserva se ha modificado correctamente.",
                    "Cambios guardados",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }


        private void btnCancelarReserva_Click(
            object sender,
            RoutedEventArgs e)
        {
            Reserva reserva =
                dgReservas.SelectedItem as Reserva;

            if (reserva == null)
                return;

            MessageBoxResult respuesta = MessageBox.Show(
                "¿Seguro que deseas cancelar la reserva "
                + reserva.Id + " de " + reserva.Cliente + "?",
                "Confirmar cancelación",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (respuesta == MessageBoxResult.Yes)
            {
                reserva.Estado = "Cancelada";
                ActualizarListado();

                MessageBox.Show(
                    "La reserva se ha cancelado correctamente.",
                    "Reserva cancelada",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }

        private void btnVolver_Click(
            object sender,
            RoutedEventArgs e)
        {
            Close();
        }
    }

}

