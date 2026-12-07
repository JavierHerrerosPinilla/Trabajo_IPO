using System;
using System.Windows;
using System.Windows.Media;

namespace Eventos
{
    public enum TipoFuente
    {
        SegoeUI = 0,
        Arial = 1,
        Verdana = 2,
        Tahoma = 3,
        TimesNewRoman = 4
    }

    /// <summary>
    /// Diccionario inicial cargado desde App.xaml para que ThemeFontFamily
    /// exista desde el arranque y en el diseñador de Visual Studio.
    /// </summary>
    public class RecursosFuente : ResourceDictionary
    {
        public RecursosFuente()
        {
            GestorFuente.RellenarDiccionario(this, TipoFuente.SegoeUI);
        }
    }

    public static class GestorFuente
    {
        public static TipoFuente FuenteActual { get; private set; } = TipoFuente.SegoeUI;

        public static event Action FuenteCambiada;

        public static string ObtenerNombre(TipoFuente fuente)
        {
            switch (fuente)
            {
                case TipoFuente.Arial:
                    return "Arial";
                case TipoFuente.Verdana:
                    return "Verdana";
                case TipoFuente.Tahoma:
                    return "Tahoma";
                case TipoFuente.TimesNewRoman:
                    return "Times New Roman";
                default:
                    return "Segoe UI";
            }
        }

        public static FontFamily ObtenerFontFamily(TipoFuente fuente)
        {
            return new FontFamily(ObtenerNombre(fuente));
        }

        public static void RellenarDiccionario(ResourceDictionary destino, TipoFuente fuente)
        {
            if (destino == null)
                return;

            destino["ThemeFontFamily"] = ObtenerFontFamily(fuente);
        }

        public static void AplicarFuente(TipoFuente fuente)
        {
            FuenteActual = fuente;

            if (Application.Current != null && Application.Current.Resources != null)
            {
                RellenarDiccionario(Application.Current.Resources, fuente);
            }

            FuenteCambiada?.Invoke();
        }
    }
}
