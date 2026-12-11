
using System.ComponentModel;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Media;
using Wpf.Ui.Controls;

namespace Desktop.Resources
{
    public enum IconSymbol
    {
        None = 0,
        ControllerXbox360 = 0xE000,
        ControllerXboxAdaptive = 0xE001,
        ControllerXboxone = 0xE002,
        ControllerXboxseries = 0xE003,
        XboxButtonA = 0xE004,
        XboxButtonAOutline = 0xE005,
        XboxButtonB = 0xE006,
        XboxButtonBOutline = 0xE007,
        XboxButtonBack = 0xE008,
        XboxButtonBackIcon = 0xE009,
        XboxButtonBackIconOutline = 0xE00A,
        XboxButtonBackOutline = 0xE00B,
        XboxButtonColorA = 0xE00C,
        XboxButtonColorAOutline = 0xE00D,
        XboxButtonColorB = 0xE00E,
        XboxButtonColorBOutline = 0xE00F,
        XboxButtonColorX = 0xE010,
        XboxButtonColorXOutline = 0xE011,
        XboxButtonColorY = 0xE012,
        XboxButtonColorYOutline = 0xE013,
        XboxButtonMenu = 0xE014,
        XboxButtonMenuOutline = 0xE015,
        XboxButtonShare = 0xE016,
        XboxButtonShareOutline = 0xE017,
        XboxButtonStart = 0xE018,
        XboxButtonStartIcon = 0xE019,
        XboxButtonStartIconOutline = 0xE01A,
        XboxButtonStartOutline = 0xE01B,
        XboxButtonView = 0xE01C,
        XboxButtonViewOutline = 0xE01D,
        XboxButtonX = 0xE01E,
        XboxButtonXOutline = 0xE01F,
        XboxButtonY = 0xE020,
        XboxButtonYOutline = 0xE021,
        XboxDpad = 0xE022,
        XboxDpadAll = 0xE023,
        XboxDpadDown = 0xE024,
        XboxDpadDownOutline = 0xE025,
        XboxDpadHorizontal = 0xE026,
        XboxDpadHorizontalOutline = 0xE027,
        XboxDpadLeft = 0xE028,
        XboxDpadLeftOutline = 0xE029,
        XboxDpadNone = 0xE02A,
        XboxDpadRight = 0xE02B,
        XboxDpadRightOutline = 0xE02C,
        XboxDpadRound = 0xE02D,
        XboxDpadRoundAll = 0xE02E,
        XboxDpadRoundDown = 0xE02F,
        XboxDpadRoundHorizontal = 0xE030,
        XboxDpadRoundLeft = 0xE031,
        XboxDpadRoundRight = 0xE032,
        XboxDpadRoundUp = 0xE033,
        XboxDpadRoundVertical = 0xE034,
        XboxDpadUp = 0xE035,
        XboxDpadUpOutline = 0xE036,
        XboxDpadVertical = 0xE037,
        XboxDpadVerticalOutline = 0xE038,
        XboxElitePaddleBottomLeft = 0xE039,
        XboxElitePaddleBottomLeftOutline = 0xE03A,
        XboxElitePaddleBottomRight = 0xE03B,
        XboxElitePaddleBottomRightOutline = 0xE03C,
        XboxElitePaddleTopLeft = 0xE03D,
        XboxElitePaddleTopLeftOutline = 0xE03E,
        XboxElitePaddleTopRight = 0xE03F,
        XboxElitePaddleTopRightOutline = 0xE040,
        XboxGuide = 0xE041,
        XboxGuideOutline = 0xE042,
        XboxLb = 0xE043,
        XboxLbOutline = 0xE044,
        XboxLs = 0xE045,
        XboxLsOutline = 0xE046,
        XboxLt = 0xE047,
        XboxLtOutline = 0xE048,
        XboxRb = 0xE049,
        XboxRbOutline = 0xE04A,
        XboxRs = 0xE04B,
        XboxRsOutline = 0xE04C,
        XboxRt = 0xE04D,
        XboxRtOutline = 0xE04E,
        XboxStickL = 0xE04F,
        XboxStickLDown = 0xE050,
        XboxStickLHorizontal = 0xE051,
        XboxStickLLeft = 0xE052,
        XboxStickLPress = 0xE053,
        XboxStickLRight = 0xE054,
        XboxStickLUp = 0xE055,
        XboxStickLVertical = 0xE056,
        XboxStickR = 0xE057,
        XboxStickRDown = 0xE058,
        XboxStickRHorizontal = 0xE059,
        XboxStickRLeft = 0xE05A,
        XboxStickRPress = 0xE05B,
        XboxStickRRight = 0xE05C,
        XboxStickRUp = 0xE05D,
        XboxStickRVertical = 0xE05E,
        XboxStickSideL = 0xE05F,
        XboxStickSideR = 0xE060,
        XboxStickTopL = 0xE061,
        XboxStickTopR = 0xE062,
    }

    public class XboxIcon : IconElement
    {
        private GlyphElement? _glyph;

        public static readonly DependencyProperty SymbolProperty =
            DependencyProperty.Register(
                nameof(Symbol), typeof(IconSymbol), typeof(XboxIcon),
                new PropertyMetadata(IconSymbol.None, (d, _) => ((XboxIcon)d).UpdateGlyph()));

        public static readonly DependencyProperty FontSizeProperty =
            TextElement.FontSizeProperty.AddOwner(
                typeof(XboxIcon),
                new FrameworkPropertyMetadata(
                    SystemFonts.MessageFontSize,
                    FrameworkPropertyMetadataOptions.Inherits,
                    (d, _) => ((XboxIcon)d).UpdateGlyph()));

        public IconSymbol Symbol
        {
            get => (IconSymbol)GetValue(SymbolProperty);
            set => SetValue(SymbolProperty, value);
        }

        [TypeConverter(typeof(FontSizeConverter))]
        public double FontSize
        {
            get => (double)GetValue(FontSizeProperty);
            set => SetValue(FontSizeProperty, value);
        }

        protected override UIElement InitializeChildren()
        {
            _glyph = new GlyphElement
            {
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Focusable = false,
            };

            _glyph.SetBinding(
                GlyphElement.ForegroundProperty,
                new Binding(nameof(Foreground)) { Source = this });

            UpdateGlyph();
            return _glyph;
        }

        private void UpdateGlyph()
        {
            _glyph?.Update(Symbol == IconSymbol.None ? 0 : (int)Symbol, FontSize);
        }

        private sealed class GlyphElement : FrameworkElement
        {
            private static readonly Typeface IconTypeface = new(
                new FontFamily(new Uri("pack://application:,,,/Assets/Fonts/"), "./#Kenney Input Xbox Series"),
                FontStyles.Normal, FontWeights.Normal, FontStretches.Normal);

            public static readonly DependencyProperty ForegroundProperty =
                DependencyProperty.Register(
                    nameof(Foreground), typeof(Brush), typeof(GlyphElement),
                    new FrameworkPropertyMetadata(Brushes.Black, FrameworkPropertyMetadataOptions.AffectsRender));

            private int _codePoint;
            private double _fontSize;
            private GlyphRun? _run;
            private Size _size;

            public Brush? Foreground
            {
                get => (Brush?)GetValue(ForegroundProperty);
                set => SetValue(ForegroundProperty, value);
            }

            public void Update(int codePoint, double fontSize)
            {
                _codePoint = codePoint;
                _fontSize = fontSize;
                _run = null;
                InvalidateMeasure();
                InvalidateVisual();
            }

            protected override void OnDpiChanged(DpiScale oldDpi, DpiScale newDpi)
            {
                base.OnDpiChanged(oldDpi, newDpi);
                _run = null;
                InvalidateMeasure();
                InvalidateVisual();
            }

            protected override Size MeasureOverride(Size availableSize)
            {
                Build();
                return _size;
            }

            protected override void OnRender(DrawingContext dc)
            {
                if (_run is null)
                    Build();

                if (_run is not null && Foreground is not null)
                    dc.DrawGlyphRun(Foreground, _run);
            }

            private void Build()
            {
                _run = null;
                _size = default;

                if (_codePoint == 0 || _fontSize <= 0)
                    return;

                if (!IconTypeface.TryGetGlyphTypeface(out var gt))
                    return;

                if (!gt.CharacterToGlyphMap.TryGetValue(_codePoint, out var glyphIndex))
                    return;

                double advance = gt.AdvanceWidths[glyphIndex] * _fontSize;

                var probe = CreateRun(gt, glyphIndex, advance, new Point(0, 0));
                Rect ink = probe.ComputeInkBoundingBox();

                _run = CreateRun(gt, glyphIndex, advance, new Point(-ink.X, -ink.Y));
                _size = new Size(ink.Width, ink.Height);
            }

            private GlyphRun CreateRun(GlyphTypeface gt, ushort glyphIndex, double advance, Point origin) =>
                new(
                    gt,
                    bidiLevel: 0,
                    isSideways: false,
                    renderingEmSize: _fontSize,
                    pixelsPerDip: (float)VisualTreeHelper.GetDpi(this).PixelsPerDip,
                    glyphIndices: [glyphIndex],
                    baselineOrigin: origin,
                    advanceWidths: [advance],
                    glyphOffsets: null,
                    characters: null,
                    deviceFontName: null,
                    clusterMap: null,
                    caretStops: null,
                    language: null);
        }
    }
}
