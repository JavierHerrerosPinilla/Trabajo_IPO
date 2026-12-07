using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml.Serialization;

namespace Eventos
{
    public class DatosConfiguracion
    {
        public int Tema { get; set; }
        public int Idioma { get; set; }
        public int TamanoTexto { get; set; }
        public int Fuente { get; set; }

        public string NombreCompleto { get; set; }
        public string Usuario { get; set; }
        public string Contrasena { get; set; }
        public string RutaFotoPerfil { get; set; }
        public string UltimoAccesoIso { get; set; }
    }

    public static class GestorConfiguracion
    {
        public static string RutaArchivoPorDefecto
        {
            get
            {
                return Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "ValleVerde",
                    "configuracion.xml");
            }
        }

        private static string ResolverRuta(string rutaPersonalizada)
        {
            return string.IsNullOrWhiteSpace(rutaPersonalizada)
                ? RutaArchivoPorDefecto
                : rutaPersonalizada;
        }

        public static void Guardar(string rutaPersonalizada = null)
        {
            string ruta = ResolverRuta(rutaPersonalizada);
            string carpeta = Path.GetDirectoryName(ruta);
            if (!string.IsNullOrEmpty(carpeta) && !Directory.Exists(carpeta))
            {
                Directory.CreateDirectory(carpeta);
            }

            DatosConfiguracion datos = new DatosConfiguracion
            {
                Tema = (int)GestorTemas.TemaActual,
                Idioma = (int)GestorIdiomas.IdiomaActual,
                TamanoTexto = (int)GestorTamanoTexto.TamanoActual,
                Fuente = (int)GestorFuente.FuenteActual,
                NombreCompleto = GestorSesion.NombreCompleto,
                Usuario = GestorSesion.Usuario,
                Contrasena = GestorSesion.Contrasena,
                RutaFotoPerfil = GestorSesion.RutaFotoPerfil,
                UltimoAccesoIso = GestorSesion.UltimoAcceso.HasValue
                    ? GestorSesion.UltimoAcceso.Value.ToString("o", CultureInfo.InvariantCulture)
                    : null
            };

            Serializar(ruta, datos);
        }

        public static bool CargarYAplicar(string rutaPersonalizada = null)
        {
            string ruta = ResolverRuta(rutaPersonalizada);
            DatosConfiguracion datos = Deserializar(ruta);
            if (datos == null)
                return false;

            TipoIdioma idioma = Enum.IsDefined(typeof(TipoIdioma), datos.Idioma)
                ? (TipoIdioma)datos.Idioma
                : TipoIdioma.Espanol;

            TipoTema tema = Enum.IsDefined(typeof(TipoTema), datos.Tema)
                ? (TipoTema)datos.Tema
                : TipoTema.Original;

            TipoTamanoTexto tamano = Enum.IsDefined(typeof(TipoTamanoTexto), datos.TamanoTexto)
                ? (TipoTamanoTexto)datos.TamanoTexto
                : TipoTamanoTexto.Normal;

            TipoFuente fuente = Enum.IsDefined(typeof(TipoFuente), datos.Fuente)
                ? (TipoFuente)datos.Fuente
                : TipoFuente.SegoeUI;

            DateTime? ultimoAcceso = null;
            if (!string.IsNullOrWhiteSpace(datos.UltimoAccesoIso))
            {
                DateTime parsed;
                if (DateTime.TryParse(
                    datos.UltimoAccesoIso,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.RoundtripKind,
                    out parsed))
                {
                    ultimoAcceso = parsed;
                }
            }

            GestorIdiomas.AplicarIdioma(idioma);
            GestorTemas.AplicarTema(tema);
            GestorTamanoTexto.AplicarTamano(tamano);
            GestorFuente.AplicarFuente(fuente);

            GestorSesion.CargarDesdeConfiguracion(
                datos.NombreCompleto,
                datos.Usuario,
                datos.Contrasena,
                datos.RutaFotoPerfil,
                ultimoAcceso);

            return true;
        }

        public static void RestaurarPreferenciasSinCuenta(string rutaPersonalizada = null)
        {
            // Restaurar únicamente apariencia e idioma; no modificar perfil, foto ni contraseña
            GestorTamanoTexto.AplicarTamano(TipoTamanoTexto.Normal);
            GestorFuente.AplicarFuente(TipoFuente.SegoeUI);
            GestorTemas.AplicarTema(TipoTema.Original);
            GestorIdiomas.AplicarIdioma(TipoIdioma.Espanol);

            string ruta = ResolverRuta(rutaPersonalizada);
            DatosConfiguracion existentes = Deserializar(ruta);
            if (existentes != null)
            {
                existentes.Tema = (int)TipoTema.Original;
                existentes.Idioma = (int)TipoIdioma.Espanol;
                existentes.TamanoTexto = (int)TipoTamanoTexto.Normal;
                existentes.Fuente = (int)TipoFuente.SegoeUI;

                try
                {
                    Serializar(ruta, existentes);
                }
                catch
                {
                    // Ignorar si no es posible actualizar el archivo en disco
                }
            }
        }

        private static void Serializar(string ruta, DatosConfiguracion datos)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(DatosConfiguracion));
            using (StreamWriter writer = new StreamWriter(ruta, false, new UTF8Encoding(false)))
            {
                serializer.Serialize(writer, datos);
            }
        }

        private static DatosConfiguracion Deserializar(string ruta)
        {
            if (string.IsNullOrWhiteSpace(ruta) || !File.Exists(ruta))
                return null;

            try
            {
                XmlSerializer serializer = new XmlSerializer(typeof(DatosConfiguracion));
                using (StreamReader reader = new StreamReader(ruta, Encoding.UTF8))
                {
                    return serializer.Deserialize(reader) as DatosConfiguracion;
                }
            }
            catch
            {
                return null;
            }
        }
    }
}
