using HelixToolkit.Wpf;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace _3DstarChart
{
    /// <summary>
    /// Draws constellation figures in a viewport as thin blue lines with a green name at the middle of each figure.
    /// Switch them on and off with <see cref="Visible"/>.
    /// </summary>
    public class ConstellationRenderer
    {
        private readonly HelixViewport3D _viewport;
        private readonly LinesVisual3D _lines;
        private readonly BillboardTextGroupVisual3D _names;
        private bool _visible = false;

        public ConstellationRenderer(HelixViewport3D viewport, IEnumerable<ConstellationFigure> figures)
        {
            _viewport = viewport;

            var points = new Point3DCollection();
            var labels = new List<BillboardTextItem>();
            foreach (ConstellationFigure figure in figures)
            {
                foreach (var (from, to) in figure.Links)
                {
                    points.Add(new Point3D(from.X, from.Y, from.Z));
                    points.Add(new Point3D(to.X, to.Y, to.Z));
                }
                labels.Add(new BillboardTextItem { Text = figure.Name.ToUpperInvariant(), Position = figure.Centre });
            }

            _lines = new LinesVisual3D { Points = points, Color = Color.FromArgb(190, 70, 150, 255), Thickness = 1.2 };
            _names = new BillboardTextGroupVisual3D
            {
                Items = labels,
                Foreground = new SolidColorBrush(Color.FromRgb(102, 204, 153)),
                FontFamily = new FontFamily("Consolas"),
                FontSize = 11,
                PinBrush = Brushes.Transparent
            };
        }

        /// <summary>Whether the constellation lines and names are shown.</summary>
        public bool Visible
        {
            get => _visible;
            set
            {
                if (value == _visible) return;
                _visible = value;

                if (value)
                {
                    _viewport.Children.Add(_lines);
                    _viewport.Children.Add(_names);
                }
                else
                {
                    _viewport.Children.Remove(_lines);
                    _viewport.Children.Remove(_names);
                }
            }
        }
    }
}
