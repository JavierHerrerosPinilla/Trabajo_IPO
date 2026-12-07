
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Windows;
using System.Windows.Controls;

namespace Eventos
{
    public partial class ventana_formulario_reserva : Window
    {
        private Reserva reservaOriginal;
        private List<Reserva> reservasExistentes;

        public Reserva ReservaGuardada { get; private set; }

        // Constructor para crear o editar una reserva
        public ventana_formulario_reserva(
            List<Reserva> reservas,
            Reserva reservaEditar = null,
            string alojamientoInicial = null,
            DateTime? fechaEntradaInicial = null)
        {
            InitializeComponent();

            reservasExistentes = reservas;
            reservaOriginal = reservaEditar;

            CargarHoras();

            if (reservaOriginal != null)
            {
                txtTitulo.Text = GestorIdiomas.ObtenerTexto("LocFormResCabeceraEditar");
                btnGuardar.Content = GestorIdiomas.ObtenerTexto("LocCfgGuardar");
                CargarDatosReserva();
            }
            else
            {
                txtTitulo.Text = GestorIdiomas.ObtenerTexto("LocFormResCabecera");
                btnGuardar.Content = GestorIdiomas.ObtenerTexto("LocFormResGuardar");
                AplicarValoresIniciales(alojamientoInicial, fechaEntradaInicial);
            }
        }

        private void AplicarValoresIniciales(string alojamientoInicial, DateTime? fechaEntradaInicial)
        {
            if (!string.IsNullOrWhiteSpace(alojamientoInicial))
            {
                foreach (ComboBoxItem item in cmbAlojamiento.Items)
                {
                    if (item.Content != null && item.Content.ToString() == alojamientoInicial)
                    {
                        cmbAlojamiento.SelectedItem = item;
                        break;
                    }
                }
            }

            if (fechaEntradaInicial.HasValue)
            {
                DateTime entrada = fechaEntradaInicial.Value.Date;
                int nochesSugeridas = 1;
                if (alojamientoInicial == "B-02") nochesSugeridas = 2;
                else if (alojamientoInicial == "B-03") nochesSugeridas = 3;

                dpEntrada.SelectedDate = entrada;
                dpSalida.SelectedDate = entrada.AddDays(nochesSugeridas);
            }
        }

        private void CargarHoras()
        {
            string sinEsp = GestorIdiomas.ObtenerTexto("LocFormResSinEspecificar");
            cmbHoraEntrada.Items.Add(sinEsp);
            cmbHoraSalida.Items.Add(sinEsp);

            for (int hora = 0; hora < 24; hora++)
            {
                foreach (int minutos in new[] { 0, 30 })
                {
                    string texto =
                        hora.ToString("00") + ":" +
                        minutos.ToString("00");

                    cmbHoraEntrada.Items.Add(texto);
                    cmbHoraSalida.Items.Add(texto);
                }
            }

            cmbHoraEntrada.SelectedIndex = 0;
            cmbHoraSalida.SelectedIndex = 0;
        }

        private void CargarDatosReserva()
        {
            txtNombre.Text = reservaOriginal.Cliente;
            txtTelefono.Text = reservaOriginal.Telefono;
            txtEmail.Text = reservaOriginal.Email;

            foreach (ComboBoxItem item in cmbAlojamiento.Items)
            {
                if (item.Content.ToString() ==
                    reservaOriginal.Alojamiento)
                {
                    cmbAlojamiento.SelectedItem = item;
                    break;
                }
            }

            txtOcupantes.Text =
                reservaOriginal.Ocupantes.ToString();

            dpEntrada.SelectedDate = reservaOriginal.Entrada;
            dpSalida.SelectedDate = reservaOriginal.Salida;

            if (string.IsNullOrWhiteSpace(reservaOriginal.HoraEntrada))
                cmbHoraEntrada.SelectedIndex = 0;
            else
                cmbHoraEntrada.SelectedItem = reservaOriginal.HoraEntrada;

            if (string.IsNullOrWhiteSpace(reservaOriginal.HoraSalida))
                cmbHoraSalida.SelectedIndex = 0;
            else
                cmbHoraSalida.SelectedItem = reservaOriginal.HoraSalida;

            List<string> solicitudes =
                (reservaOriginal.SolicitudesEspeciales ?? "")
                .Split(new[] { " | " },
                       StringSplitOptions.RemoveEmptyEntries)
                .ToList();

            chkCercaAseos.IsChecked =
                solicitudes.Contains("Cerca de los aseos");

            chkZonaTranquila.IsChecked =
                solicitudes.Contains("Zona tranquila");

            chkSombra.IsChecked =
                solicitudes.Contains("Zona de sombra");

            chkAccesibilidad.IsChecked =
                solicitudes.Contains("Necesidades de accesibilidad");

            chkCuna.IsChecked =
                solicitudes.Contains("Cuna infantil");

            txtObservaciones.Text =
                reservaOriginal.Observaciones ?? "";
        }

        private void cmbAlojamiento_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            if (txtAyudaCapacidad == null)
                return;

            string codigo = ObtenerAlojamiento();

            switch (codigo)
            {
                case "B-01":
                    txtAyudaCapacidad.Text =
                        GestorIdiomas.ObtenerTexto("LocFormResAyudaB1");
                    break;

                case "B-02":
                    txtAyudaCapacidad.Text =
                        GestorIdiomas.ObtenerTexto("LocFormResAyudaB2");
                    break;

                case "B-03":
                    txtAyudaCapacidad.Text =
                        GestorIdiomas.ObtenerTexto("LocFormResAyudaB3");
                    break;

                default:
                    txtAyudaCapacidad.Text =
                        GestorIdiomas.ObtenerTexto("LocFormResAyudaParcela");
                    break;
            }
        }

        private string ObtenerAlojamiento()
        {
            ComboBoxItem item =
                cmbAlojamiento.SelectedItem as ComboBoxItem;

            return item == null
                ? ""
                : item.Content.ToString();
        }

        private string ObtenerHora(ComboBox combo)
        {
            if (combo == null || combo.SelectedIndex <= 0)
                return "";

            return (combo.SelectedItem as string) ?? "";
        }

        private string ObtenerSolicitudes()
        {
            List<string> solicitudes = new List<string>();

            if (chkCercaAseos.IsChecked == true)
                solicitudes.Add("Cerca de los aseos");

            if (chkZonaTranquila.IsChecked == true)
                solicitudes.Add("Zona tranquila");

            if (chkSombra.IsChecked == true)
                solicitudes.Add("Zona de sombra");

            if (chkAccesibilidad.IsChecked == true)
                solicitudes.Add("Necesidades de accesibilidad");

            if (chkCuna.IsChecked == true)
                solicitudes.Add("Cuna infantil");

            return string.Join(" | ", solicitudes);
        }

        private int ObtenerCapacidadMaxima(string codigo)
        {
            switch (codigo)
            {
                case "B-01": return 2;
                case "B-02": return 4;
                case "B-03": return 6;
                default: return int.MaxValue;
            }
        }

        private int ObtenerEstanciaMinima(string codigo)
        {
            switch (codigo)
            {
                case "B-02": return 2;
                case "B-03": return 3;
                default: return 1;
            }
        }

        private bool EmailValido(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return true;

            try
            {
                MailAddress direccion = new MailAddress(email);
                return direccion.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private void btnGuardar_Click(
            object sender,
            RoutedEventArgs e)
        {
            string nombre = txtNombre.Text.Trim();
            string telefono = txtTelefono.Text.Trim();
            string email = txtEmail.Text.Trim();
            string alojamiento = ObtenerAlojamiento();

            if (string.IsNullOrWhiteSpace(nombre) ||
                string.IsNullOrWhiteSpace(telefono) ||
                string.IsNullOrWhiteSpace(alojamiento) ||
                !dpEntrada.SelectedDate.HasValue ||
                !dpSalida.SelectedDate.HasValue ||
                string.IsNullOrWhiteSpace(txtOcupantes.Text))
            {
                MessageBox.Show(
                    GestorIdiomas.ObtenerTexto("LocFormEmpErrCampos"),
                    GestorIdiomas.ObtenerTexto("LocComunDatosIncompletosTitulo"),
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            if (!EmailValido(email))
            {
                MessageBox.Show(
                    GestorIdiomas.ObtenerTexto("LocFormResErrEmailMsg"),
                    GestorIdiomas.ObtenerTexto("LocFormResErrEmailTitulo"),
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(txtOcupantes.Text, out int ocupantes)
                || ocupantes <= 0)
            {
                MessageBox.Show(
                    GestorIdiomas.ObtenerTexto("LocFormResErrOcupMsg"),
                    GestorIdiomas.ObtenerTexto("LocFormResErrOcupTitulo"),
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            if (ocupantes > ObtenerCapacidadMaxima(alojamiento))
            {
                MessageBox.Show(
                    GestorIdiomas.ObtenerTexto("LocFormResErrCapMsg"),
                    GestorIdiomas.ObtenerTexto("LocFormResErrCapTitulo"),
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            DateTime entrada = dpEntrada.SelectedDate.Value.Date;
            DateTime salida = dpSalida.SelectedDate.Value.Date;

            if (salida <= entrada)
            {
                MessageBox.Show(
                    GestorIdiomas.ObtenerTexto("LocFormResErrFechasMsg"),
                    GestorIdiomas.ObtenerTexto("LocFormResErrFechasTitulo"),
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            int noches = (salida - entrada).Days;

            if (noches < ObtenerEstanciaMinima(alojamiento))
            {
                MessageBox.Show(
                    GestorIdiomas.ObtenerFormato("LocFormResErrEstMinMsg", ObtenerEstanciaMinima(alojamiento)),
                    GestorIdiomas.ObtenerTexto("LocFormResErrEstMinTitulo"),
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            // Comprobar que no haya otra reserva activa
            // que coincida en alojamiento y fechas.
            bool solapamiento = reservasExistentes.Any(r =>
                r != reservaOriginal &&
                r.Alojamiento == alojamiento &&
                r.Estado != "Cancelada" &&
                entrada < r.Salida &&
                salida > r.Entrada);

            if (solapamiento)
            {
                MessageBox.Show(
                    GestorIdiomas.ObtenerTexto("LocFormResErrNoDispMsg"),
                    GestorIdiomas.ObtenerTexto("LocFormResErrNoDispTitulo"),
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            // Crear un objeto con los datos del formulario
            Reserva resultado = new Reserva
            {
                Id = reservaOriginal == null
                    ? GenerarNuevoId()
                    : reservaOriginal.Id,

                Cliente = nombre,
                Telefono = telefono,
                Email = email,
                Alojamiento = alojamiento,
                Entrada = entrada,
                Salida = salida,
                Ocupantes = ocupantes,
                HoraEntrada = ObtenerHora(cmbHoraEntrada),
                HoraSalida = ObtenerHora(cmbHoraSalida),
                SolicitudesEspeciales = ObtenerSolicitudes(),
                Observaciones = txtObservaciones.Text.Trim(),

                Estado = reservaOriginal == null
                    ? "Confirmada"
                    : reservaOriginal.Estado
            };

            ReservaGuardada = resultado;

            DialogResult = true;
            Close();
        }

        private string GenerarNuevoId()
        {
            int mayor = 0;

            foreach (Reserva reserva in reservasExistentes)
            {
                if (reserva.Id == null ||
                    !reserva.Id.StartsWith("R-"))
                    continue;

                if (int.TryParse(reserva.Id.Substring(2),
                                 out int numero))
                {
                    if (numero > mayor)
                        mayor = numero;
                }
            }

            return "R-" + (mayor + 1).ToString("000");
        }

        private void btnCancelar_Click(
            object sender,
            RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}

