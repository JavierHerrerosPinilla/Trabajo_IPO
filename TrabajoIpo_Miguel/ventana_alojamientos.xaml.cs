
using System.Windows;

namespace Eventos
{
    public partial class ventana_alojamientos : Window
    {
        public ventana_alojamientos()
        {
            InitializeComponent();
        }

        // Abrir parcelas y bungalows
        private void btnAlojamientos_Click(object sender, RoutedEventArgs e)
        {
            ventana_parcelas ventana = new ventana_parcelas();

            ventana.Owner = this;
            ventana.ShowDialog();
        }

        // Abrir calendario de disponibilidad
        private void btnDisponibilidad_Click(object sender, RoutedEventArgs e)
        {
            ventana_disponibilidad ventana = new ventana_disponibilidad();

            ventana.Owner = this;
            ventana.ShowDialog();
        }

        // Abrir gestión de reservas
        private void btnReservas_Click(object sender, RoutedEventArgs e)
        {
            ventana_reservas ventana = new ventana_reservas();

            ventana.Owner = this;
            ventana.ShowDialog();
        }

        // Volver al menú principal
        private void btnVolver_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
