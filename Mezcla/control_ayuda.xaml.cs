using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Eventos
{
    public partial class control_ayuda : UserControl
    {
        private class TemaAyuda
        {
            public string Id { get; set; }
            public string Icono { get; set; }
            public string ClaveTitulo { get; set; }
            public string ClaveResumen { get; set; }
            public string ClaveContenido { get; set; }
            public string ClaveConsejo { get; set; }

            public string TituloVisible
            {
                get { return GestorIdiomas.ObtenerTexto(ClaveTitulo); }
            }

            public string ResumenVisible
            {
                get { return GestorIdiomas.ObtenerTexto(ClaveResumen); }
            }

            public string ContenidoVisible
            {
                get { return GestorIdiomas.ObtenerTexto(ClaveContenido); }
            }

            public string ConsejoVisible
            {
                get { return GestorIdiomas.ObtenerTexto(ClaveConsejo); }
            }
        }

        private readonly List<TemaAyuda> temas = new List<TemaAyuda>();
        private bool inicializando = true;

        public control_ayuda()
        {
            InitializeComponent();

            CargarTemas();
            inicializando = false;

            ActualizarListadoTemas();

            Loaded += (s, e) =>
            {
                GestorIdiomas.IdiomaCambiado -= OnIdiomaCambiado;
                GestorIdiomas.IdiomaCambiado += OnIdiomaCambiado;
                OnIdiomaCambiado();
            };
            Unloaded += (s, e) =>
            {
                GestorIdiomas.IdiomaCambiado -= OnIdiomaCambiado;
            };
        }

        private void CargarTemas()
        {
            temas.Clear();
            temas.Add(CrearTema("T1", "\uE80F", "LocAyudaT1"));
            temas.Add(CrearTema("T2", "\uE787", "LocAyudaT2"));
            temas.Add(CrearTema("T3", "\uE825", "LocAyudaT3"));
            temas.Add(CrearTema("T4", "\uE787", "LocAyudaT4"));
            temas.Add(CrearTema("T5", "\uE716", "LocAyudaT5"));
            temas.Add(CrearTema("T6", "\uE805", "LocAyudaT6"));
            temas.Add(CrearTema("T7", "\uE713", "LocAyudaT7"));
            temas.Add(CrearTema("T8", "\uE897", "LocAyudaT8"));
        }

        private static TemaAyuda CrearTema(string id, string icono, string prefijo)
        {
            return new TemaAyuda
            {
                Id = id,
                Icono = icono,
                ClaveTitulo = prefijo + "Titulo",
                ClaveResumen = prefijo + "Resumen",
                ClaveContenido = prefijo + "Contenido",
                ClaveConsejo = prefijo + "Consejo"
            };
        }

        private void OnIdiomaCambiado()
        {
            ActualizarListadoTemas();
        }

        private void ActualizarListadoTemas()
        {
            if (inicializando)
                return;

            TemaAyuda seleccionado = lstTemas.SelectedItem as TemaAyuda;
            string filtro = txtBuscarAyuda != null ? txtBuscarAyuda.Text.Trim() : string.Empty;

            IEnumerable<TemaAyuda> filtrados = temas;
            if (!string.IsNullOrEmpty(filtro))
            {
                filtrados = filtrados.Where(t =>
                    Contiene(t.TituloVisible, filtro) ||
                    Contiene(t.ResumenVisible, filtro) ||
                    Contiene(t.ContenidoVisible, filtro) ||
                    Contiene(t.ConsejoVisible, filtro));
            }

            List<TemaAyuda> resultado = filtrados.ToList();

            lstTemas.ItemsSource = null;
            lstTemas.ItemsSource = resultado;

            txtNumeroTemas.Text = resultado.Count == 1
                ? GestorIdiomas.ObtenerTexto("LocAyudaCountSingular")
                : GestorIdiomas.ObtenerFormato("LocAyudaCountPlural", resultado.Count);

            txtSinResultados.Visibility = resultado.Count == 0
                ? Visibility.Visible
                : Visibility.Collapsed;

            if (seleccionado != null && resultado.Contains(seleccionado))
            {
                lstTemas.SelectedItem = seleccionado;
            }
            else if (resultado.Count > 0)
            {
                lstTemas.SelectedIndex = 0;
            }

            MostrarTema(lstTemas.SelectedItem as TemaAyuda);
        }

        private static bool Contiene(string texto, string filtro)
        {
            return !string.IsNullOrEmpty(texto) &&
                   texto.IndexOf(filtro, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private void MostrarTema(TemaAyuda tema)
        {
            panelDetalleAyuda.DataContext = null;
            panelDetalleAyuda.DataContext = tema;

            bool haySeleccion = tema != null;
            panelSinTema.Visibility = haySeleccion ? Visibility.Collapsed : Visibility.Visible;
            scrollDetalleAyuda.Visibility = haySeleccion ? Visibility.Visible : Visibility.Collapsed;

            if (haySeleccion)
            {
                scrollDetalleAyuda.ScrollToTop();
            }
        }

        private void txtBuscarAyuda_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!inicializando)
            {
                ActualizarListadoTemas();
            }
        }

        private void btnLimpiarBusqueda_Click(object sender, RoutedEventArgs e)
        {
            txtBuscarAyuda.Text = string.Empty;
            txtBuscarAyuda.Focus();
        }

        private void lstTemas_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!inicializando)
            {
                MostrarTema(lstTemas.SelectedItem as TemaAyuda);
            }
        }
    }
}
