using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;

namespace Eventos
{
    public enum TipoTema
    {
        Original = 0,
        Oscuro = 1,
        AltoContraste = 2,
        DaltonismoDeuteranopia = 3,
        DaltonismoTritanopia = 4
    }

    public static class GestorTemas
    {
        public static TipoTema TemaActual { get; private set; } = TipoTema.Original;

        public static event Action TemaCambiado;

        public static void AplicarTema(TipoTema tema)
        {
            TemaActual = tema;
            ResourceDictionary recursos = Application.Current != null ? Application.Current.Resources : null;
            if (recursos != null)
            {
                Dictionary<string, string> paleta = ObtenerPaleta(tema);
                foreach (KeyValuePair<string, string> par in paleta)
                {
                    Color color = (Color)ColorConverter.ConvertFromString(par.Value);
                    SolidColorBrush pincel = new SolidColorBrush(color);
                    pincel.Freeze();
                    recursos[par.Key] = pincel;
                }
            }

            TemaCambiado?.Invoke();
        }

        public static Brush ObtenerBrush(string clave)
        {
            if (Application.Current != null && Application.Current.Resources.Contains(clave))
            {
                Brush b = Application.Current.Resources[clave] as Brush;
                if (b != null) return b;
            }

            Dictionary<string, string> paleta = ObtenerPaleta(TemaActual);
            if (paleta.TryGetValue(clave, out string hex))
            {
                Color c = (Color)ColorConverter.ConvertFromString(hex);
                SolidColorBrush fallback = new SolidColorBrush(c);
                fallback.Freeze();
                return fallback;
            }

            return Brushes.Transparent;
        }

        public static string ObtenerNombre(TipoTema tema)
        {
            switch (tema)
            {
                case TipoTema.Oscuro:
                    return GestorIdiomas.ObtenerTexto("LocTemaOscuro");
                case TipoTema.AltoContraste:
                    return GestorIdiomas.ObtenerTexto("LocTemaAltoContraste");
                case TipoTema.DaltonismoDeuteranopia:
                    return GestorIdiomas.ObtenerTexto("LocTemaDeuteranopia");
                case TipoTema.DaltonismoTritanopia:
                    return GestorIdiomas.ObtenerTexto("LocTemaTritanopia");
                default:
                    return GestorIdiomas.ObtenerTexto("LocTemaOriginal");
            }
        }

        public static string ObtenerDescripcion(TipoTema tema)
        {
            switch (tema)
            {
                case TipoTema.Oscuro:
                    return GestorIdiomas.ObtenerTexto("LocTemaDescOscuro");
                case TipoTema.AltoContraste:
                    return GestorIdiomas.ObtenerTexto("LocTemaDescAltoContraste");
                case TipoTema.DaltonismoDeuteranopia:
                    return GestorIdiomas.ObtenerTexto("LocTemaDescDeuteranopia");
                case TipoTema.DaltonismoTritanopia:
                    return GestorIdiomas.ObtenerTexto("LocTemaDescTritanopia");
                default:
                    return GestorIdiomas.ObtenerTexto("LocTemaDescOriginal");
            }
        }

        private static Dictionary<string, string> ObtenerPaleta(TipoTema tema)
        {
            switch (tema)
            {
                case TipoTema.Oscuro:
                    return new Dictionary<string, string>
                    {
                        ["ThemeAppBg"] = "#121714",
                        ["ThemeSurface"] = "#1C2420",
                        ["ThemeSurfaceAlt"] = "#171F1B",
                        ["ThemeSurfaceSoft"] = "#212B25",
                        ["ThemeInputBg"] = "#222B26",
                        ["ThemeHeaderBg"] = "#0D120F",
                        ["ThemeHeaderFg"] = "#F2F6F3",
                        ["ThemeHeaderSubFg"] = "#A8BDB0",
                        ["ThemeTextPrimary"] = "#EAF0EC",
                        ["ThemeTextSecondary"] = "#A8B9AE",
                        ["ThemeAccent"] = "#4E9A61",
                        ["ThemeAccentHover"] = "#3D7E4E",
                        ["ThemeAccentSoft"] = "#68B57C",
                        ["ThemeAccentFg"] = "#FFFFFF",
                        ["ThemeMenuHover"] = "#26332C",
                        ["ThemeListHoverBg"] = "#25332B",
                        ["ThemeListSelectedBg"] = "#24382B",
                        ["ThemeBorder"] = "#2E3D34",
                        ["ThemeBorderStrong"] = "#44594C",
                        ["ThemeInputBorder"] = "#44594C",
                        ["ThemeDanger"] = "#E06C6C",
                        ["ThemeRequiredMark"] = "#FF6B6B",
                        ["ThemeDangerSoft"] = "#3A1E1E",
                        ["ThemeSuccessSoft"] = "#1E3325",
                        ["ThemeEstadoLibreBg"] = "#1E3A28",
                        ["ThemeEstadoLibreFg"] = "#A7F3C0",
                        ["ThemeEstadoReservadoBg"] = "#422E14",
                        ["ThemeEstadoReservadoFg"] = "#FCD39D",
                        ["ThemeEstadoOcupadoBg"] = "#441E22",
                        ["ThemeEstadoOcupadoFg"] = "#FCA5A5",
                        ["ThemeEstadoLimpiezaBg"] = "#193047",
                        ["ThemeEstadoLimpiezaFg"] = "#93C5FD",
                        ["ThemeEstadoReparacionBg"] = "#322047",
                        ["ThemeEstadoReparacionFg"] = "#D8B4FE",
                        ["ThemeGuiaDisponible"] = "#6EE79A",
                        ["ThemeGuiaParcial"] = "#FBBF24",
                        ["ThemeGuiaNoDisponible"] = "#F87171"
                    };

                case TipoTema.AltoContraste:
                    return new Dictionary<string, string>
                    {
                        ["ThemeAppBg"] = "#000000",
                        ["ThemeSurface"] = "#000000",
                        ["ThemeSurfaceAlt"] = "#111111",
                        ["ThemeSurfaceSoft"] = "#181818",
                        ["ThemeInputBg"] = "#000000",
                        ["ThemeHeaderBg"] = "#000000",
                        ["ThemeHeaderFg"] = "#FFFFFF",
                        ["ThemeHeaderSubFg"] = "#FFEE00",
                        ["ThemeTextPrimary"] = "#FFFFFF",
                        ["ThemeTextSecondary"] = "#E6E6E6",
                        ["ThemeAccent"] = "#FFEE00",
                        ["ThemeAccentHover"] = "#FFD000",
                        ["ThemeAccentSoft"] = "#FFEE00",
                        ["ThemeAccentFg"] = "#000000",
                        ["ThemeMenuHover"] = "#2A2A2A",
                        ["ThemeListHoverBg"] = "#222222",
                        ["ThemeListSelectedBg"] = "#333300",
                        ["ThemeBorder"] = "#FFFFFF",
                        ["ThemeBorderStrong"] = "#FFFFFF",
                        ["ThemeInputBorder"] = "#FFEE00",
                        ["ThemeDanger"] = "#FF5555",
                        ["ThemeRequiredMark"] = "#FF5555",
                        ["ThemeDangerSoft"] = "#330000",
                        ["ThemeSuccessSoft"] = "#1A1A00",
                        ["ThemeEstadoLibreBg"] = "#004D00",
                        ["ThemeEstadoLibreFg"] = "#FFFFFF",
                        ["ThemeEstadoReservadoBg"] = "#7A4F00",
                        ["ThemeEstadoReservadoFg"] = "#FFFFFF",
                        ["ThemeEstadoOcupadoBg"] = "#8B0000",
                        ["ThemeEstadoOcupadoFg"] = "#FFFFFF",
                        ["ThemeEstadoLimpiezaBg"] = "#003B73",
                        ["ThemeEstadoLimpiezaFg"] = "#FFFFFF",
                        ["ThemeEstadoReparacionBg"] = "#4B0082",
                        ["ThemeEstadoReparacionFg"] = "#FFFFFF",
                        ["ThemeGuiaDisponible"] = "#00FF66",
                        ["ThemeGuiaParcial"] = "#FFEE00",
                        ["ThemeGuiaNoDisponible"] = "#FF5555"
                    };

                case TipoTema.DaltonismoDeuteranopia:
                    return new Dictionary<string, string>
                    {
                        ["ThemeAppBg"] = "#F4F7FA",
                        ["ThemeSurface"] = "#FFFFFF",
                        ["ThemeSurfaceAlt"] = "#E6EEF6",
                        ["ThemeSurfaceSoft"] = "#EDF3FA",
                        ["ThemeInputBg"] = "#FFFFFF",
                        ["ThemeHeaderBg"] = "#0B3954",
                        ["ThemeHeaderFg"] = "#FFFFFF",
                        ["ThemeHeaderSubFg"] = "#CFE4F5",
                        ["ThemeTextPrimary"] = "#102A43",
                        ["ThemeTextSecondary"] = "#486581",
                        ["ThemeAccent"] = "#005AB5",
                        ["ThemeAccentHover"] = "#00448A",
                        ["ThemeAccentSoft"] = "#3B82C4",
                        ["ThemeAccentFg"] = "#FFFFFF",
                        ["ThemeMenuHover"] = "#D2E3F4",
                        ["ThemeListHoverBg"] = "#EBF3FC",
                        ["ThemeListSelectedBg"] = "#D6E8FA",
                        ["ThemeBorder"] = "#BCCCDC",
                        ["ThemeBorderStrong"] = "#9FB3C8",
                        ["ThemeInputBorder"] = "#9FB3C8",
                        ["ThemeDanger"] = "#D55E00",
                        ["ThemeRequiredMark"] = "#D55E00",
                        ["ThemeDangerSoft"] = "#FDECE2",
                        ["ThemeSuccessSoft"] = "#E3EFFB",
                        ["ThemeEstadoLibreBg"] = "#D6ECFA",
                        ["ThemeEstadoLibreFg"] = "#004A87",
                        ["ThemeEstadoReservadoBg"] = "#FFF3C4",
                        ["ThemeEstadoReservadoFg"] = "#7C4D00",
                        ["ThemeEstadoOcupadoBg"] = "#FCD6BA",
                        ["ThemeEstadoOcupadoFg"] = "#9A3400",
                        ["ThemeEstadoLimpiezaBg"] = "#E5E7EB",
                        ["ThemeEstadoLimpiezaFg"] = "#1F2937",
                        ["ThemeEstadoReparacionBg"] = "#F2D9EB",
                        ["ThemeEstadoReparacionFg"] = "#7A1C5E",
                        ["ThemeGuiaDisponible"] = "#005AB5",
                        ["ThemeGuiaParcial"] = "#B45309",
                        ["ThemeGuiaNoDisponible"] = "#D55E00"
                    };

                case TipoTema.DaltonismoTritanopia:
                    return new Dictionary<string, string>
                    {
                        ["ThemeAppBg"] = "#FAF7F7",
                        ["ThemeSurface"] = "#FFFFFF",
                        ["ThemeSurfaceAlt"] = "#EDF5F4",
                        ["ThemeSurfaceSoft"] = "#F2F8F7",
                        ["ThemeInputBg"] = "#FFFFFF",
                        ["ThemeHeaderBg"] = "#143A3B",
                        ["ThemeHeaderFg"] = "#FFFFFF",
                        ["ThemeHeaderSubFg"] = "#CCE5E3",
                        ["ThemeTextPrimary"] = "#1B2A2B",
                        ["ThemeTextSecondary"] = "#4A5F60",
                        ["ThemeAccent"] = "#00796B",
                        ["ThemeAccentHover"] = "#005B4F",
                        ["ThemeAccentSoft"] = "#26A69A",
                        ["ThemeAccentFg"] = "#FFFFFF",
                        ["ThemeMenuHover"] = "#D2E9E6",
                        ["ThemeListHoverBg"] = "#EAF5F4",
                        ["ThemeListSelectedBg"] = "#D4F0EC",
                        ["ThemeBorder"] = "#C4D9D7",
                        ["ThemeBorderStrong"] = "#9CBAB7",
                        ["ThemeInputBorder"] = "#9CBAB7",
                        ["ThemeDanger"] = "#C62828",
                        ["ThemeRequiredMark"] = "#C62828",
                        ["ThemeDangerSoft"] = "#FDEAEA",
                        ["ThemeSuccessSoft"] = "#E2F3F1",
                        ["ThemeEstadoLibreBg"] = "#D4F0EC",
                        ["ThemeEstadoLibreFg"] = "#00574B",
                        ["ThemeEstadoReservadoBg"] = "#FADBD8",
                        ["ThemeEstadoReservadoFg"] = "#922B21",
                        ["ThemeEstadoOcupadoBg"] = "#F5B7B1",
                        ["ThemeEstadoOcupadoFg"] = "#641E16",
                        ["ThemeEstadoLimpiezaBg"] = "#E5E7EB",
                        ["ThemeEstadoLimpiezaFg"] = "#1F2937",
                        ["ThemeEstadoReparacionBg"] = "#D1D5DB",
                        ["ThemeEstadoReparacionFg"] = "#111827",
                        ["ThemeGuiaDisponible"] = "#00796B",
                        ["ThemeGuiaParcial"] = "#AD1457",
                        ["ThemeGuiaNoDisponible"] = "#8E0000"
                    };

                default: // Original
                    return new Dictionary<string, string>
                    {
                        ["ThemeAppBg"] = "#F5F1E8",
                        ["ThemeSurface"] = "#FFFFFF",
                        ["ThemeSurfaceAlt"] = "#E7EDE3",
                        ["ThemeSurfaceSoft"] = "#F0F5ED",
                        ["ThemeInputBg"] = "#FFFFFF",
                        ["ThemeHeaderBg"] = "#263D2A",
                        ["ThemeHeaderFg"] = "#FFFFFF",
                        ["ThemeHeaderSubFg"] = "#DCE8D5",
                        ["ThemeTextPrimary"] = "#263D2A",
                        ["ThemeTextSecondary"] = "#52634F",
                        ["ThemeAccent"] = "#386641",
                        ["ThemeAccentHover"] = "#2C5235",
                        ["ThemeAccentSoft"] = "#6B9B65",
                        ["ThemeAccentFg"] = "#FFFFFF",
                        ["ThemeMenuHover"] = "#D5E4D0",
                        ["ThemeListHoverBg"] = "#EDF3EA",
                        ["ThemeListSelectedBg"] = "#DCEAD7",
                        ["ThemeBorder"] = "#D7DFD2",
                        ["ThemeBorderStrong"] = "#C7D3C3",
                        ["ThemeInputBorder"] = "#B8C4B4",
                        ["ThemeDanger"] = "#A84444",
                        ["ThemeRequiredMark"] = "#D32F2F",
                        ["ThemeDangerSoft"] = "#FAEEEE",
                        ["ThemeSuccessSoft"] = "#E7EDE3",
                        ["ThemeEstadoLibreBg"] = "#DCEEDD",
                        ["ThemeEstadoLibreFg"] = "#27623B",
                        ["ThemeEstadoReservadoBg"] = "#F6D3AB",
                        ["ThemeEstadoReservadoFg"] = "#85440E",
                        ["ThemeEstadoOcupadoBg"] = "#F3C5C5",
                        ["ThemeEstadoOcupadoFg"] = "#8B2828",
                        ["ThemeEstadoLimpiezaBg"] = "#D7E4F0",
                        ["ThemeEstadoLimpiezaFg"] = "#315A7C",
                        ["ThemeEstadoReparacionBg"] = "#E5D8EF",
                        ["ThemeEstadoReparacionFg"] = "#68448C",
                        ["ThemeGuiaDisponible"] = "#386641",
                        ["ThemeGuiaParcial"] = "#AA5F14",
                        ["ThemeGuiaNoDisponible"] = "#AA2D2D"
                    };
            }
        }
    }
}
