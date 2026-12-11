using System;
using System.Windows.Markup;
using System.Windows.Media;

namespace Desktop.Resources
{
    [MarkupExtensionReturnType(typeof(XboxIcon))]
    public class XboxIconMarkup : MarkupExtension
    {
        public XboxIconMarkup() { }

        public XboxIconMarkup(IconSymbol symbol) => Symbol = symbol;

        [ConstructorArgument("symbol")]
        public IconSymbol Symbol { get; set; }

        public double? FontSize { get; set; }

        public Brush? Foreground { get; set; }

        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            var icon = new XboxIcon { Symbol = Symbol };

            if (FontSize.HasValue)
                icon.FontSize = FontSize.Value;

            if (Foreground is not null)
                icon.Foreground = Foreground;

            return icon;
        }
    }
}
