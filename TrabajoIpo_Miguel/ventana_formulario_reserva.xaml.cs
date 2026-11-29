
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

        // Constructor para crear una reserva
        public ventana_formulario_reserva(
            List<Reserva> reservas,
            Reserva reservaEditar = null)
        {
            InitializeComponent();

            reservasExistentes = reservas;
            reservaOriginal = reservaEditar;

            CargarHoras();

            if (reservaOriginal != null)
            {
                txtTitulo.Text = "EDITAR RESERVA";
                btnGuardar.Content = "Guardar cambios";
                CargarDatosReserva();
            }
            else
            {
                txtTitulo.Text = "NUEVA RESERVA";
                btnGuardar.Content = "Guardar reserva";
            }
        }

        private void CargarHoras()
        {
            cmbHoraEntrada.Items.Add("Sin especificar");
            cmbHoraSalida.Items.Add("Sin especificar");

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

            cmbHoraEntrada.SelectedItem =
                string.IsNullOrWhiteSpace(reservaOriginal.HoraEntrada)
                ? "Sin especificar"
                : reservaOriginal.HoraEntrada;

            cmbHoraSalida.SelectedItem =
                string.IsNullOrWhiteSpace(reservaOriginal.HoraSalida)
                ? "Sin especificar"
                : reservaOriginal.HoraSalida;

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
                        "Bungalow Roble: máximo 2 personas.";
                    break;

                case "B-02":
                    txtAyudaCapacidad.Text =
                        "Bungalow Encina: máximo 4 personas. " +
                        "Estancia mínima de 2 noches.";
                    break;

                case "B-03":
                    txtAyudaCapacidad.Text =
                        "Bungalow Pino: máximo 6 personas. " +
                        "Estancia mínima de 3 noches.";
                    break;

                default:
                    txtAyudaCapacidad.Text =
                        "Selecciona el número de ocupantes " +
                        "de la parcela.";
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
            string hora = combo.SelectedItem as string;

            return hora == "Sin especificar"
                ? ""
                : hora ?? "";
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
                    "Completa todos los campos obligatorios (*).",
                    "Datos incompletos",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            if (!EmailValido(email))
            {
                MessageBox.Show(
                    "Introduce un correo electrónico válido.",
                    "Email incorrecto",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(txtOcupantes.Text, out int ocupantes)
                || ocupantes <= 0)
            {
                MessageBox.Show(
                    "El número de ocupantes debe ser " +
                    "un número entero mayor que cero.",
                    "Ocupantes incorrectos",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            if (ocupantes > ObtenerCapacidadMaxima(alojamiento))
            {
                MessageBox.Show(
                    "El alojamiento seleccionado no admite " +
                    "ese número de ocupantes.",
                    "Capacidad superada",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            DateTime entrada = dpEntrada.SelectedDate.Value.Date;
            DateTime salida = dpSalida.SelectedDate.Value.Date;

            if (salida <= entrada)
            {
                MessageBox.Show(
                    "La fecha de salida debe ser posterior " +
                    "a la fecha de entrada.",
                    "Fechas incorrectas",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            int noches = (salida - entrada).Days;

            if (noches < ObtenerEstanciaMinima(alojamiento))
            {
                MessageBox.Show(
                    "Este bungalow requiere una estancia " +
                    "mínima de " +
                    ObtenerEstanciaMinima(alojamiento) +
                    " noches.",
                    "Estancia mínima",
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
                    "Ya existe una reserva para este " +
                    "alojamiento en las fechas seleccionadas.",
                    "Alojamiento no disponible",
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

