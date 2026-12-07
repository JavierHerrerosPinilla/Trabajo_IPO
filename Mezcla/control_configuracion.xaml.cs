using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using Microsoft.Win32;

namespace Eventos
{
    public partial class control_configuracion : UserControl
    {
        private bool inicializando = true;

        public control_configuracion()
        {
            InitializeComponent();

            cmbTamanoTexto.SelectedIndex = (int)GestorTamanoTexto.TamanoActual;
            cmbTipoLetra.SelectedIndex = (int)GestorFuente.FuenteActual;
            cmbTema.SelectedIndex = (int)GestorTemas.TemaActual;
            cmbIdioma.SelectedIndex = (int)GestorIdiomas.IdiomaActual;
            ActualizarDescripcionTema(GestorTemas.TemaActual);
            ActualizarDatosPerfil();
            inicializando = false;

            Loaded += (s, e) =>
            {
                GestorIdiomas.IdiomaCambiado -= OnIdiomaCambiado;
                GestorIdiomas.IdiomaCambiado += OnIdiomaCambiado;
                GestorTemas.TemaCambiado -= OnAparienciaCambiada;
                GestorTemas.TemaCambiado += OnAparienciaCambiada;
                GestorTamanoTexto.TamanoCambiado -= OnAparienciaCambiada;
                GestorTamanoTexto.TamanoCambiado += OnAparienciaCambiada;
                GestorFuente.FuenteCambiada -= OnAparienciaCambiada;
                GestorFuente.FuenteCambiada += OnAparienciaCambiada;
                GestorSesion.PerfilCambiado -= OnPerfilCambiado;
                GestorSesion.PerfilCambiado += OnPerfilCambiado;
                OnIdiomaCambiado();
                SincronizarSelectores();
                ActualizarDatosPerfil();
            };
            Unloaded += (s, e) =>
            {
                GestorIdiomas.IdiomaCambiado -= OnIdiomaCambiado;
                GestorTemas.TemaCambiado -= OnAparienciaCambiada;
                GestorTamanoTexto.TamanoCambiado -= OnAparienciaCambiada;
                GestorFuente.FuenteCambiada -= OnAparienciaCambiada;
                GestorSesion.PerfilCambiado -= OnPerfilCambiado;
            };
        }

        private void OnAparienciaCambiada()
        {
            SincronizarSelectores();
            ActualizarDescripcionTema(GestorTemas.TemaActual);
        }

        private void SincronizarSelectores()
        {
            bool anterior = inicializando;
            inicializando = true;
            try
            {
                if (cmbTamanoTexto != null && cmbTamanoTexto.SelectedIndex != (int)GestorTamanoTexto.TamanoActual)
                    cmbTamanoTexto.SelectedIndex = (int)GestorTamanoTexto.TamanoActual;
                if (cmbTipoLetra != null && cmbTipoLetra.SelectedIndex != (int)GestorFuente.FuenteActual)
                    cmbTipoLetra.SelectedIndex = (int)GestorFuente.FuenteActual;
                if (cmbTema != null && cmbTema.SelectedIndex != (int)GestorTemas.TemaActual)
                    cmbTema.SelectedIndex = (int)GestorTemas.TemaActual;
                if (cmbIdioma != null && cmbIdioma.SelectedIndex != (int)GestorIdiomas.IdiomaActual)
                    cmbIdioma.SelectedIndex = (int)GestorIdiomas.IdiomaActual;
            }
            finally
            {
                inicializando = anterior;
            }
        }

        private void OnPerfilCambiado()
        {
            ActualizarDatosPerfil();
        }

        private void ActualizarDatosPerfil()
        {
            if (txtNombrePerfil != null)
                txtNombrePerfil.Text = GestorSesion.NombreMostrar;

            if (txtNombreCompleto != null)
                txtNombreCompleto.Text = GestorSesion.NombreMostrar;

            if (txtUsuarioPerfil != null)
                txtUsuarioPerfil.Text = GestorSesion.Usuario;

            if (txtUltimoAcceso != null)
                txtUltimoAcceso.Text = GestorSesion.ObtenerUltimoAccesoVisible();

            if (txtMascaraContrasena != null)
            {
                int len = string.IsNullOrEmpty(GestorSesion.Contrasena)
                    ? 8
                    : Math.Max(6, GestorSesion.Contrasena.Length);
                txtMascaraContrasena.Text = new string('●', len);
            }

            if (fotoPerfil != null && imagenPerfil != null && iconoPerfil != null)
            {
                BitmapImage img = GestorSesion.CargarImagenPerfil();
                if (img != null)
                {
                    imagenPerfil.ImageSource = img;
                    fotoPerfil.Visibility = Visibility.Visible;
                    iconoPerfil.Visibility = Visibility.Collapsed;
                    if (btnQuitarFoto != null)
                        btnQuitarFoto.Visibility = Visibility.Visible;
                }
                else
                {
                    imagenPerfil.ImageSource = null;
                    fotoPerfil.Visibility = Visibility.Collapsed;
                    iconoPerfil.Visibility = Visibility.Visible;
                    if (btnQuitarFoto != null)
                        btnQuitarFoto.Visibility = Visibility.Collapsed;
                }
            }
        }

        private void OnIdiomaCambiado()
        {
            bool anterior = inicializando;
            inicializando = true;
            try
            {
                GestorIdiomas.RefrescarCombo(cmbTamanoTexto);
                if (cmbTamanoTexto != null && cmbTamanoTexto.SelectedIndex != (int)GestorTamanoTexto.TamanoActual)
                {
                    cmbTamanoTexto.SelectedIndex = (int)GestorTamanoTexto.TamanoActual;
                }
                if (cmbTipoLetra != null && cmbTipoLetra.SelectedIndex != (int)GestorFuente.FuenteActual)
                {
                    cmbTipoLetra.SelectedIndex = (int)GestorFuente.FuenteActual;
                }
                GestorIdiomas.RefrescarCombo(cmbTema);
                if (cmbTema != null && cmbTema.SelectedIndex != (int)GestorTemas.TemaActual)
                {
                    cmbTema.SelectedIndex = (int)GestorTemas.TemaActual;
                }
                if (cmbIdioma != null && cmbIdioma.SelectedIndex != (int)GestorIdiomas.IdiomaActual)
                {
                    cmbIdioma.SelectedIndex = (int)GestorIdiomas.IdiomaActual;
                }
            }
            finally
            {
                inicializando = anterior;
            }

            ActualizarDescripcionTema(GestorTemas.TemaActual);
            ActualizarDatosPerfil();
        }

        // ==========================================
        // CAMBIO DE TAMAÑO DE TEXTO EN TIEMPO REAL
        // ==========================================

        private void cmbTamanoTexto_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            if (inicializando || cmbTamanoTexto == null || cmbTamanoTexto.SelectedIndex < 0)
                return;

            TipoTamanoTexto tamanoSeleccionado = Enum.IsDefined(typeof(TipoTamanoTexto), cmbTamanoTexto.SelectedIndex)
                ? (TipoTamanoTexto)cmbTamanoTexto.SelectedIndex
                : TipoTamanoTexto.Normal;

            GestorTamanoTexto.AplicarTamano(tamanoSeleccionado);

            if (txtEstadoConfiguracion != null)
            {
                txtEstadoConfiguracion.Text = GestorIdiomas.ObtenerFormato(
                    "LocCfgEstadoTamanoAplicado",
                    GestorTamanoTexto.ObtenerNombre(tamanoSeleccionado));
            }
        }

        // ==========================================
        // CAMBIO DE TIPO DE LETRA EN TIEMPO REAL
        // ==========================================

        private void cmbTipoLetra_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            if (inicializando || cmbTipoLetra == null || cmbTipoLetra.SelectedIndex < 0)
                return;

            TipoFuente fuenteSeleccionada = Enum.IsDefined(typeof(TipoFuente), cmbTipoLetra.SelectedIndex)
                ? (TipoFuente)cmbTipoLetra.SelectedIndex
                : TipoFuente.SegoeUI;

            GestorFuente.AplicarFuente(fuenteSeleccionada);

            if (txtEstadoConfiguracion != null)
            {
                txtEstadoConfiguracion.Text = GestorIdiomas.ObtenerFormato(
                    "LocCfgEstadoFuenteAplicada",
                    GestorFuente.ObtenerNombre(fuenteSeleccionada));
            }
        }

        // ==========================================
        // CAMBIO DE TEMA EN TIEMPO REAL
        // ==========================================

        private void cmbTema_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            if (inicializando || cmbTema == null || cmbTema.SelectedIndex < 0)
                return;

            TipoTema temaSeleccionado = Enum.IsDefined(typeof(TipoTema), cmbTema.SelectedIndex)
                ? (TipoTema)cmbTema.SelectedIndex
                : TipoTema.Original;

            GestorTemas.AplicarTema(temaSeleccionado);
            ActualizarDescripcionTema(temaSeleccionado);

            if (txtEstadoConfiguracion != null)
            {
                txtEstadoConfiguracion.Text = GestorIdiomas.ObtenerFormato(
                    "LocCfgEstadoTemaAplicado",
                    GestorTemas.ObtenerNombre(temaSeleccionado));
            }
        }

        // ==========================================
        // CAMBIO DE IDIOMA EN TIEMPO REAL
        // ==========================================

        private void cmbIdioma_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            if (inicializando || cmbIdioma == null || cmbIdioma.SelectedIndex < 0)
                return;

            TipoIdioma idiomaSeleccionado = Enum.IsDefined(typeof(TipoIdioma), cmbIdioma.SelectedIndex)
                ? (TipoIdioma)cmbIdioma.SelectedIndex
                : TipoIdioma.Espanol;

            GestorIdiomas.AplicarIdioma(idiomaSeleccionado);

            if (txtEstadoConfiguracion != null)
            {
                txtEstadoConfiguracion.Text = GestorIdiomas.ObtenerFormato(
                    "LocCfgEstadoIdiomaAplicado",
                    GestorIdiomas.ObtenerNombreIdioma(idiomaSeleccionado));
            }
        }

        private void ActualizarDescripcionTema(TipoTema tema)
        {
            if (txtDescripcionTema != null)
            {
                txtDescripcionTema.Text = GestorTemas.ObtenerDescripcion(tema);
            }
        }

        // ==========================================
        // EDITAR PERFIL
        // ==========================================

        private void btnEditarPerfil_Click(
            object sender,
            RoutedEventArgs e)
        {
            ventana_editar_perfil dialogo = new ventana_editar_perfil();
            dialogo.Owner = Window.GetWindow(this);

            if (dialogo.ShowDialog() == true)
            {
                ActualizarDatosPerfil();

                if (txtEstadoConfiguracion != null)
                {
                    txtEstadoConfiguracion.Text = GestorIdiomas.ObtenerFormato(
                        "LocCfgEstadoPerfilActualizado",
                        GestorSesion.NombreMostrar);
                }

                MessageBox.Show(
                    Window.GetWindow(this),
                    GestorIdiomas.ObtenerTexto("LocPerfilMsgOk"),
                    GestorIdiomas.ObtenerTexto("LocPerfilVentana"),
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }

        // ==========================================
        // CAMBIAR Y QUITAR FOTOGRAFÍA
        // ==========================================

        private void btnCambiarFoto_Click(
            object sender,
            RoutedEventArgs e)
        {
            OpenFileDialog dialogo = new OpenFileDialog
            {
                Title = GestorIdiomas.ObtenerTexto("LocCfgSelFotoTitulo"),
                Filter = GestorIdiomas.ObtenerTexto("LocComunImgFiltro"),
                Multiselect = false
            };

            if (dialogo.ShowDialog(Window.GetWindow(this)) == true)
            {
                try
                {
                    BitmapImage prueba = new BitmapImage();
                    prueba.BeginInit();
                    prueba.CacheOption = BitmapCacheOption.OnLoad;
                    prueba.UriSource = new Uri(dialogo.FileName, UriKind.Absolute);
                    prueba.EndInit();
                    prueba.Freeze();

                    GestorSesion.ActualizarFoto(dialogo.FileName);
                    ActualizarDatosPerfil();

                    if (txtEstadoConfiguracion != null)
                    {
                        txtEstadoConfiguracion.Text =
                            GestorIdiomas.ObtenerTexto("LocCfgEstadoFotoActualizada");
                    }
                }
                catch (Exception)
                {
                    MessageBox.Show(
                        Window.GetWindow(this),
                        GestorIdiomas.ObtenerTexto("LocAlojFotoErrorCarga"),
                        GestorIdiomas.ObtenerTexto("LocCfgCambiarFoto"),
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                }
            }
        }

        private void btnQuitarFoto_Click(
            object sender,
            RoutedEventArgs e)
        {
            GestorSesion.ActualizarFoto(null);
            ActualizarDatosPerfil();

            if (txtEstadoConfiguracion != null)
            {
                txtEstadoConfiguracion.Text =
                    GestorIdiomas.ObtenerTexto("LocCfgEstadoFotoQuitada");
            }
        }

        // ==========================================
        // CAMBIAR CONTRASEÑA
        // ==========================================

        private void btnCambiarContrasena_Click(
            object sender,
            RoutedEventArgs e)
        {
            ventana_cambiar_contrasena dialogo = new ventana_cambiar_contrasena();
            dialogo.Owner = Window.GetWindow(this);

            if (dialogo.ShowDialog() == true)
            {
                ActualizarDatosPerfil();

                if (txtEstadoConfiguracion != null)
                {
                    txtEstadoConfiguracion.Text =
                        GestorIdiomas.ObtenerTexto("LocCfgEstadoPassActualizada");
                }

                MessageBox.Show(
                    Window.GetWindow(this),
                    GestorIdiomas.ObtenerTexto("LocPassMsgOk"),
                    GestorIdiomas.ObtenerTexto("LocPassVentana"),
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }

        // ==========================================
        // RESTAURAR VALORES PREDETERMINADOS
        // ==========================================

        private void btnRestaurarValores_Click(
            object sender,
            RoutedEventArgs e)
        {
            MessageBoxResult respuesta = MessageBox.Show(
                Window.GetWindow(this),
                GestorIdiomas.ObtenerTexto("LocCfgRestaurarPregunta"),
                GestorIdiomas.ObtenerTexto("LocCfgRestaurar"),
                MessageBoxButton.YesNo,
                MessageBoxImage.Question,
                MessageBoxResult.No);

            if (respuesta == MessageBoxResult.Yes)
            {
                GestorConfiguracion.RestaurarPreferenciasSinCuenta();

                bool anterior = inicializando;
                inicializando = true;
                try
                {
                    cmbTamanoTexto.SelectedIndex = 1;
                    cmbTipoLetra.SelectedIndex = 0;
                    cmbTema.SelectedIndex = 0;
                    cmbIdioma.SelectedIndex = 0;
                    GestorIdiomas.RefrescarCombo(cmbTamanoTexto);
                    GestorIdiomas.RefrescarCombo(cmbTema);
                    cmbTamanoTexto.SelectedIndex = 1;
                    cmbTema.SelectedIndex = 0;
                }
                finally
                {
                    inicializando = anterior;
                }

                ActualizarDescripcionTema(TipoTema.Original);
                ActualizarDatosPerfil();

                txtEstadoConfiguracion.Text =
                    GestorIdiomas.ObtenerTexto("LocCfgEstadoRestaurado");
            }
        }

        // ==========================================
        // GUARDAR CAMBIOS
        // ==========================================

        private void btnGuardarCambios_Click(
            object sender,
            RoutedEventArgs e)
        {
            TipoTamanoTexto tamano = Enum.IsDefined(typeof(TipoTamanoTexto), cmbTamanoTexto.SelectedIndex)
                ? (TipoTamanoTexto)cmbTamanoTexto.SelectedIndex
                : TipoTamanoTexto.Normal;

            TipoFuente fuente = Enum.IsDefined(typeof(TipoFuente), cmbTipoLetra.SelectedIndex)
                ? (TipoFuente)cmbTipoLetra.SelectedIndex
                : TipoFuente.SegoeUI;

            TipoTema tema = Enum.IsDefined(typeof(TipoTema), cmbTema.SelectedIndex)
                ? (TipoTema)cmbTema.SelectedIndex
                : TipoTema.Original;

            TipoIdioma idioma = Enum.IsDefined(typeof(TipoIdioma), cmbIdioma.SelectedIndex)
                ? (TipoIdioma)cmbIdioma.SelectedIndex
                : TipoIdioma.Espanol;

            GestorTamanoTexto.AplicarTamano(tamano);
            GestorFuente.AplicarFuente(fuente);
            GestorTemas.AplicarTema(tema);
            GestorIdiomas.AplicarIdioma(idioma);

            try
            {
                GestorConfiguracion.Guardar();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    Window.GetWindow(this),
                    GestorIdiomas.ObtenerFormato("LocCfgErrGuardar", ex.Message),
                    GestorIdiomas.ObtenerTexto("LocCfgGuardar"),
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            string nombreTamano = GestorTamanoTexto.ObtenerNombre(tamano);
            string nombreFuente = GestorFuente.ObtenerNombre(fuente);
            string nombreTema = GestorTemas.ObtenerNombre(tema);
            string nombreIdioma = GestorIdiomas.ObtenerNombreIdioma(idioma);

            txtEstadoConfiguracion.Text = GestorIdiomas.ObtenerFormato(
                "LocCfgEstadoGuardado",
                nombreTema,
                nombreIdioma,
                nombreTamano,
                nombreFuente);

            MessageBox.Show(
                Window.GetWindow(this),
                GestorIdiomas.ObtenerFormato("LocCfgMsgGuardado", nombreTema, nombreIdioma, nombreTamano, nombreFuente),
                GestorIdiomas.ObtenerTexto("LocCfgGuardar"),
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }
}
