using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;

namespace Eventos
{
    /// <summary>
    /// Propiedad adjunta para renderizar un TextBlock resaltando cualquier asterisco '*'
    /// en rojo temático (<c>ThemeRequiredMark</c>) y negrita, conservando el soporte
    /// de cambio dinámico de idioma, tema, fuente y tamaño de texto.
    /// </summary>
    public static class FormatoObligatorio
    {
        public static readonly DependencyProperty TextoProperty =
            DependencyProperty.RegisterAttached(
                "Texto",
                typeof(string),
                typeof(FormatoObligatorio),
                new PropertyMetadata(null, OnTextoChanged));

        public static string GetTexto(DependencyObject obj)
        {
            return (string)obj.GetValue(TextoProperty);
        }

        public static void SetTexto(DependencyObject obj, string value)
        {
            obj.SetValue(TextoProperty, value);
        }

        private static void OnTextoChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            TextBlock textBlock = d as TextBlock;
            if (textBlock == null)
                return;

            string texto = e.NewValue as string ?? string.Empty;
            textBlock.Inlines.Clear();

            if (texto.Length == 0)
                return;

            int indiceActual = 0;
            while (indiceActual < texto.Length)
            {
                int posAsterisco = texto.IndexOf('*', indiceActual);
                if (posAsterisco < 0)
                {
                    textBlock.Inlines.Add(new Run(texto.Substring(indiceActual)));
                    break;
                }

                if (posAsterisco > indiceActual)
                {
                    textBlock.Inlines.Add(new Run(texto.Substring(indiceActual, posAsterisco - indiceActual)));
                }

                Run runAsterisco = new Run("*");
                runAsterisco.FontWeight = FontWeights.Bold;
                runAsterisco.SetResourceReference(TextElement.ForegroundProperty, "ThemeRequiredMark");
                textBlock.Inlines.Add(runAsterisco);

                indiceActual = posAsterisco + 1;
            }
        }
    }
}
