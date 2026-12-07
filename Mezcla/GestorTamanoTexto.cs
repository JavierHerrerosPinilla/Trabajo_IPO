using System;
using System.Windows;

namespace Eventos
{
    public enum TipoTamanoTexto
    {
        Pequeno = 0,
        Normal = 1,
        Grande = 2
    }

    /// <summary>
    /// Diccionario inicial cargado desde App.xaml para que todas las claves FontSize*
    /// existan desde el arranque y en el diseñador de Visual Studio.
    /// </summary>
    public class RecursosTamanoTexto : ResourceDictionary
    {
        public RecursosTamanoTexto()
        {
            GestorTamanoTexto.RellenarDiccionario(this, TipoTamanoTexto.Normal);
        }
    }

    public static class GestorTamanoTexto
    {
        private static readonly double[] BasesFontSize = new[]
        {
            12.0, 13.0, 14.0, 15.0, 16.0, 17.0, 18.0, 19.0,
            20.0, 21.0, 23.0, 24.0, 25.0, 26.0, 27.0, 28.0, 30.0
        };

        public static TipoTamanoTexto TamanoActual { get; private set; } = TipoTamanoTexto.Normal;

        public static double FactorActual
        {
            get { return ObtenerFactor(TamanoActual); }
        }

        public static event Action TamanoCambiado;

        public static double ObtenerFactor(TipoTamanoTexto tamano)
        {
            switch (tamano)
            {
                case TipoTamanoTexto.Pequeno:
                    return 0.85;
                case TipoTamanoTexto.Grande:
                    return 1.20;
                default:
                    return 1.00;
            }
        }

        public static double CalcularEscala(double baseSize, double factor)
        {
            return Math.Max(9.0, Math.Round(baseSize * factor * 2.0) / 2.0);
        }

        public static double ObtenerTamano(double baseSize)
        {
            return CalcularEscala(baseSize, FactorActual);
        }

        public static void RellenarDiccionario(ResourceDictionary destino, TipoTamanoTexto tamano)
        {
            if (destino == null)
                return;

            double factor = ObtenerFactor(tamano);

            destino["FontSizeBase"] = CalcularEscala(12.0, factor);
            foreach (double baseSize in BasesFontSize)
            {
                string clave = "FontSize" + ((int)baseSize);
                destino[clave] = CalcularEscala(baseSize, factor);
            }

            destino["FontLineHeight24"] = CalcularEscala(24.0, factor);
        }

        public static void AplicarTamano(TipoTamanoTexto tamano)
        {
            TamanoActual = tamano;

            if (Application.Current != null && Application.Current.Resources != null)
            {
                RellenarDiccionario(Application.Current.Resources, tamano);
            }

            TamanoCambiado?.Invoke();
        }

        public static string ObtenerNombre(TipoTamanoTexto tamano)
        {
            switch (tamano)
            {
                case TipoTamanoTexto.Pequeno:
                    return GestorIdiomas.ObtenerTexto("LocCfgTamanoPequeno");
                case TipoTamanoTexto.Grande:
                    return GestorIdiomas.ObtenerTexto("LocCfgTamanoGrande");
                default:
                    return GestorIdiomas.ObtenerTexto("LocCfgTamanoNormal");
            }
        }
    }
}
