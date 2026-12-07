using System;
using System.IO;
using System.Windows.Media.Imaging;

namespace Eventos
{
    public static class GestorSesion
    {
        public static string NombreCompleto { get; private set; }

        public static string Usuario { get; private set; } = "admin";

        public static string Contrasena { get; private set; } = "ipo1";

        public static DateTime? UltimoAcceso { get; private set; }

        public static string RutaFotoPerfil { get; private set; }

        public static string NombreMostrar
        {
            get
            {
                return string.IsNullOrWhiteSpace(NombreCompleto)
                    ? GestorIdiomas.ObtenerTexto("LocShellRolAdmin")
                    : NombreCompleto;
            }
        }

        public static event Action PerfilCambiado;

        public static void ActualizarPerfil(string nombreCompleto, string usuario)
        {
            NombreCompleto = nombreCompleto != null ? nombreCompleto.Trim() : null;
            if (!string.IsNullOrWhiteSpace(usuario))
            {
                Usuario = usuario.Trim();
            }

            PerfilCambiado?.Invoke();
        }

        public static void CambiarContrasena(string nuevaContrasena)
        {
            if (!string.IsNullOrEmpty(nuevaContrasena))
            {
                Contrasena = nuevaContrasena;
                PerfilCambiado?.Invoke();
            }
        }

        public static void ActualizarFoto(string rutaFoto)
        {
            RutaFotoPerfil = string.IsNullOrWhiteSpace(rutaFoto) ? null : rutaFoto.Trim();
            PerfilCambiado?.Invoke();
        }

        public static void RegistrarAcceso()
        {
            UltimoAcceso = DateTime.Now;
            PerfilCambiado?.Invoke();
        }

        public static void CargarDesdeConfiguracion(
            string nombreCompleto,
            string usuario,
            string contrasena,
            string rutaFotoPerfil,
            DateTime? ultimoAcceso)
        {
            NombreCompleto = string.IsNullOrWhiteSpace(nombreCompleto) ? null : nombreCompleto.Trim();
            Usuario = string.IsNullOrWhiteSpace(usuario) ? "admin" : usuario.Trim();
            Contrasena = string.IsNullOrEmpty(contrasena) ? "ipo1" : contrasena;
            RutaFotoPerfil = string.IsNullOrWhiteSpace(rutaFotoPerfil) ? null : rutaFotoPerfil.Trim();
            UltimoAcceso = ultimoAcceso;

            PerfilCambiado?.Invoke();
        }

        public static string ObtenerUltimoAccesoVisible()
        {
            if (UltimoAcceso.HasValue)
            {
                return UltimoAcceso.Value.ToString("g", GestorIdiomas.CulturaActual);
            }

            return GestorIdiomas.ObtenerTexto("LocCfgPendienteRegistrar");
        }

        public static BitmapImage CargarImagenPerfil()
        {
            if (string.IsNullOrWhiteSpace(RutaFotoPerfil) || !File.Exists(RutaFotoPerfil))
                return null;

            try
            {
                BitmapImage imagen = new BitmapImage();
                imagen.BeginInit();
                imagen.CacheOption = BitmapCacheOption.OnLoad;
                imagen.UriSource = new Uri(RutaFotoPerfil, UriKind.Absolute);
                imagen.EndInit();
                imagen.Freeze();
                return imagen;
            }
            catch
            {
                return null;
            }
        }
    }
}
