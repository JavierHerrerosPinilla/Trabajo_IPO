
using System.Windows;

namespace Eventos
{
    public partial class ventana_principal : Window
    {
        public ventana_principal()
        {
            InitializeComponent();
        }

        // Abrir la ventana de gestión de parcelas
        private void btnReservas_Click(object sender, RoutedEventArgs e)
        {
            ventana_alojamientos ventana = new ventana_alojamientos();

            ventana.Owner = this;
            ventana.ShowDialog();
        }


        private void btnEmpleados_Click(object sender, RoutedEventArgs e)
        {
            ventana_guias ventana = new ventana_guias();

            ventana.Owner = this;
            ventana.ShowDialog();
        }

        private void btnActividades_Click(object sender, RoutedEventArgs e)
        {
            ventana_actividades ventana = new ventana_actividades();

            ventana.Owner = this;
            ventana.ShowDialog();
        }

    }
}

