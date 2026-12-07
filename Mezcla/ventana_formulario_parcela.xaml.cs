
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Eventos
{
    public partial class ventana_formulario_parcela : Window
    {
        private List<Parcela> parcelasExistentes;

        private Parcela parcelaEditar;

        public Parcela ParcelaGuardada { get; private set; }

        public ventana_formulario_parcela(
            List<Parcela> parcelas,
            Parcela parcela = null)
        {
            InitializeComponent();

            parcelasExistentes = parcelas;
            parcelaEditar = parcela;

            // Inicialmente no hay ninguna opción seleccionada.

            cmbTipo.SelectedIndex = -1;
            cmbZona.SelectedIndex = -1;

            if (parcelaEditar != null)
            {
                Title = GestorIdiomas.ObtenerTexto("LocFormParcEditarTitulo");

                txtTitulo.Text = GestorIdiomas.ObtenerFormato("LocFormParcEditarFmt", parcelaEditar.Codigo);

                btnGuardar.Content = GestorIdiomas.ObtenerTexto("LocCfgGuardar");

                CargarDatos();
            }
        }

        // ==========================================
        // CARGAR DATOS PARA EDITAR
        // ==========================================

        private void CargarDatos()
        {
            txtCodigo.Text = parcelaEditar.Codigo;

            txtCodigo.IsReadOnly = true;

            SeleccionarOpcion(cmbTipo, parcelaEditar.Tipo);

            SeleccionarOpcion(cmbZona, parcelaEditar.Zona);

            txtTamano.Text =
                parcelaEditar.Tamano.ToString();

            txtPrecioBaja.Text =
                parcelaEditar.PrecioBaja.ToString("0.00");

            txtPrecioMedia.Text =
                parcelaEditar.PrecioMedia.ToString("0.00");

            txtPrecioAlta.Text =
                parcelaEditar.PrecioAlta.ToString("0.00");

            txtDistanciaAseos.Text =
                parcelaEditar.DistanciaAseos;

            txtDistanciaPiscina.Text =
                parcelaEditar.DistanciaPiscina;

            txtDistanciaBar.Text =
                parcelaEditar.DistanciaBar;

            txtDistanciaEntrada.Text =
                parcelaEditar.DistanciaEntrada;

            chkAgua.IsChecked =
                parcelaEditar.TieneAgua;

            chkLuz.IsChecked =
                parcelaEditar.TieneLuz;

            chkDesague.IsChecked =
                parcelaEditar.TieneDesague;

            chkSetos.IsChecked =
                parcelaEditar.TieneSetos;

            chkSombra.IsChecked =
                parcelaEditar.TieneSombra;
        }

        // ==========================================
        // SELECCIONAR OPCIÓN DE UN DESPLEGABLE
        // ==========================================

        private void SeleccionarOpcion(
            ComboBox combo,
            string valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
                return;

            foreach (ComboBoxItem item in combo.Items)
            {
                string cand = item.Tag != null ? item.Tag.ToString() : item.Content.ToString();
                if (string.Equals(
                    cand,
                    valor,
                    StringComparison.OrdinalIgnoreCase))
                {
                    combo.SelectedItem = item;

                    return;
                }
            }

            // Conserva los valores de parcelas antiguas
            // aunque no estén entre las opciones iniciales.

            ComboBoxItem nuevaOpcion = new ComboBoxItem
            {
                Content = valor
            };

            combo.Items.Add(nuevaOpcion);

            combo.SelectedItem = nuevaOpcion;
        }

        // ==========================================
        // MOSTRAR ERRORES
        // ==========================================

        private void MostrarError(
            string mensaje,
            Control campo)
        {
            txtError.Text = mensaje;

            txtError.Visibility = Visibility.Visible;

            if (campo != null)
            {
                campo.BringIntoView();

                campo.Focus();
            }
        }

        // ==========================================
        // GUARDAR PARCELA
        // ==========================================

        private void btnGuardar_Click(
            object sender,
            RoutedEventArgs e)
        {
            txtError.Visibility = Visibility.Collapsed;

            string codigo =
                txtCodigo.Text.Trim().ToUpperInvariant();

            // VALIDAR CÓDIGO

            if (string.IsNullOrWhiteSpace(codigo))
            {
                MostrarError(
                    GestorIdiomas.ObtenerTexto("LocFormParcErrCodigo"),
                    txtCodigo);

                return;
            }

            bool codigoRepetido = parcelasExistentes.Any(
                p => p != parcelaEditar &&
                string.Equals(
                    p.Codigo,
                    codigo,
                    StringComparison.OrdinalIgnoreCase));

            if (codigoRepetido)
            {
                MostrarError(
                    GestorIdiomas.ObtenerTexto("LocFormParcErrCodigoDup"),
                    txtCodigo);

                return;
            }

            // VALIDAR TIPO DE PARCELA

            ComboBoxItem tipoSeleccionado =
                cmbTipo.SelectedItem as ComboBoxItem;

            if (tipoSeleccionado == null)
            {
                MostrarError(
                    GestorIdiomas.ObtenerTexto("LocFormParcErrTipo"),
                    cmbTipo);

                return;
            }

            // VALIDAR SUPERFICIE

            int tamano;

            if (!int.TryParse(txtTamano.Text, out tamano)
                || tamano <= 0)
            {
                MostrarError(
                    GestorIdiomas.ObtenerTexto("LocFormBungErrSup"),
                    txtTamano);

                return;
            }

            // VALIDAR ZONA

            ComboBoxItem zonaSeleccionada =
                cmbZona.SelectedItem as ComboBoxItem;

            if (zonaSeleccionada == null)
            {
                MostrarError(
                    GestorIdiomas.ObtenerTexto("LocFormParcErrZona"),
                    cmbZona);

                return;
            }

            // VALIDAR PRECIOS

            decimal precioBaja;
            decimal precioMedia;
            decimal precioAlta;

            if (!decimal.TryParse(
                txtPrecioBaja.Text, out precioBaja)
                || precioBaja <= 0)
            {
                MostrarError(
                    GestorIdiomas.ObtenerTexto("LocFormParcErrBaja"),
                    txtPrecioBaja);

                return;
            }

            if (!decimal.TryParse(
                txtPrecioMedia.Text, out precioMedia)
                || precioMedia <= 0)
            {
                MostrarError(
                    GestorIdiomas.ObtenerTexto("LocFormParcErrMedia"),
                    txtPrecioMedia);

                return;
            }

            if (!decimal.TryParse(
                txtPrecioAlta.Text, out precioAlta)
                || precioAlta <= 0)
            {
                MostrarError(
                    GestorIdiomas.ObtenerTexto("LocFormParcErrAlta"),
                    txtPrecioAlta);

                return;
            }

            // ======================================
            // CREAR LA PARCELA
            // ======================================

            ParcelaGuardada = new Parcela
            {
                Codigo = codigo,

                Tipo = tipoSeleccionado.Tag != null
                    ? tipoSeleccionado.Tag.ToString()
                    : tipoSeleccionado.Content.ToString(),

                Tamano = tamano,

                Zona = zonaSeleccionada.Tag != null
                    ? zonaSeleccionada.Tag.ToString()
                    : zonaSeleccionada.Content.ToString(),

                PrecioBaja = precioBaja,

                PrecioMedia = precioMedia,

                PrecioAlta = precioAlta,

                DistanciaAseos =
                    txtDistanciaAseos.Text.Trim(),

                DistanciaPiscina =
                    txtDistanciaPiscina.Text.Trim(),

                DistanciaBar =
                    txtDistanciaBar.Text.Trim(),

                DistanciaEntrada =
                    txtDistanciaEntrada.Text.Trim(),

                TieneAgua =
                    chkAgua.IsChecked == true,

                TieneLuz =
                    chkLuz.IsChecked == true,

                TieneDesague =
                    chkDesague.IsChecked == true,

                TieneSetos =
                    chkSetos.IsChecked == true,

                TieneSombra =
                    chkSombra.IsChecked == true
            };

            DialogResult = true;
        }
    }
}
