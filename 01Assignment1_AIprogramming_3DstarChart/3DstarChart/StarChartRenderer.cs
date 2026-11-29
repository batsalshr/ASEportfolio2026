using _3DstarMap;
using HelixToolkit.Wpf;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;

namespace _3DstarChart
{
    /// <summary>
    /// Draws a list of stars into a Helix viewport: colour-coded points, cyan name labels and a glowing Sol.
    /// Call <see cref="Refresh"/> after changing an option.
    /// </summary>
    public class StarChartRenderer
    {
        private const double SunGlowRadius = 0.8;      // parsecs, half-width of the Sun's glow
        private const double StarPointSize = 3;        // screen pixels
        private const double LabelHeightOffset = 0.25; // parsecs above the star

        private readonly HelixViewport3D _viewport;
        private readonly List<Star> _stars;
        private readonly List<Visual3D> _drawn = new List<Visual3D>();

        /// <summary>Show the name label next to each star.</summary>
        public bool ShowNames { get; set; } = true;

        /// <summary>Hide stars that only have a catalogue number such as "HIP 13218".</summary>
        public bool HideCatalogueStars { get; set; } = false;

        public StarChartRenderer(HelixViewport3D viewport, List<Star> stars)
        {
            _viewport = viewport;
            _stars = stars;
        }

        /// <summary>
        /// Removes anything drawn earlier and draws the stars again using the current options.
        /// </summary>
        public void Refresh()
        {
            foreach (Visual3D visual in _drawn)
            {
                _viewport.Children.Remove(visual);
            }
            _drawn.Clear();

            var pointsByColour = new Dictionary<Color, Point3DCollection>();
            var labels = new List<BillboardTextItem>();

            foreach (Star star in StarFilter.Apply(_stars, HideCatalogueStars))
            {
                Point3D position = new Point3D(star.X, star.Y, star.Z);

                if (star.Id == 0)
                {
                    // Sol sits at the origin: draw it as a soft glowing orb in its spectral colour.
                    Add(CreateGlow(position, StarModelFactory.GetColourFromSpectrum(star.SpectralType), SunGlowRadius));
                }
                else
                {
                    Color colour = StarModelFactory.GetColourFromSpectrum(star.SpectralType);
                    if (!pointsByColour.TryGetValue(colour, out Point3DCollection? points))
                    {
                        points = new Point3DCollection();
                        pointsByColour[colour] = points;
                    }
                    points.Add(position);
                }

                // Label sits just above its star (y is "up" on screen at the start-up camera).
                labels.Add(new BillboardTextItem { Text = star.Name, Position = new Point3D(star.X, star.Y + LabelHeightOffset, star.Z) });
            }

            foreach (var group in pointsByColour)
            {
                Add(new PointsVisual3D { Points = group.Value, Color = group.Key, Size = StarPointSize });
            }

            if (ShowNames)
            {
                Add(new BillboardTextGroupVisual3D
                {
                    Items = labels,
                    Foreground = Brushes.Cyan,
                    FontFamily = new FontFamily("Consolas"),
                    FontWeight = FontWeights.Bold,
                    FontSize = 12
                });
            }
        }

        private void Add(Visual3D visual)
        {
            _viewport.Children.Add(visual);
            _drawn.Add(visual);
        }

        /// <summary>
        /// Builds a soft glowing orb: a radial-gradient texture (white core, star colour, fading edge)
        /// on three crossed square planes so it is visible from any viewing angle.
        /// </summary>
        private static ModelVisual3D CreateGlow(Point3D centre, Color colour, double radius)
        {
            var gradient = new RadialGradientBrush();
            gradient.GradientStops.Add(new GradientStop(Colors.White, 0.0));
            gradient.GradientStops.Add(new GradientStop(colour, 0.45));
            gradient.GradientStops.Add(new GradientStop(Color.FromArgb(160, colour.R, colour.G, colour.B), 0.70));
            gradient.GradientStops.Add(new GradientStop(Colors.Transparent, 0.95));

            var drawing = new DrawingVisual();
            using (DrawingContext context = drawing.RenderOpen())
            {
                context.DrawRectangle(gradient, null, new Rect(0, 0, 512, 512));
            }
            var bitmap = new RenderTargetBitmap(512, 512, 96, 96, PixelFormats.Pbgra32);
            bitmap.Render(drawing);
            var material = new DiffuseMaterial(new ImageBrush(bitmap));

            var group = new Model3DGroup();
            Vector3D[,] planes =
            {
                { new Vector3D(radius, 0, 0), new Vector3D(0, radius, 0) },   // faces the default camera (x-y plane)
                { new Vector3D(radius, 0, 0), new Vector3D(0, 0, radius) },   // x-z plane
                { new Vector3D(0, radius, 0), new Vector3D(0, 0, radius) }    // y-z plane
            };
            for (int i = 0; i < 3; i++)
            {
                Vector3D u = planes[i, 0];
                Vector3D v = planes[i, 1];
                var mesh = new MeshGeometry3D();
                mesh.Positions.Add(centre - u - v);
                mesh.Positions.Add(centre + u - v);
                mesh.Positions.Add(centre + u + v);
                mesh.Positions.Add(centre - u + v);
                mesh.TextureCoordinates.Add(new Point(0, 1));
                mesh.TextureCoordinates.Add(new Point(1, 1));
                mesh.TextureCoordinates.Add(new Point(1, 0));
                mesh.TextureCoordinates.Add(new Point(0, 0));
                foreach (int index in new[] { 0, 1, 2, 0, 2, 3 }) mesh.TriangleIndices.Add(index);
                group.Children.Add(new GeometryModel3D(mesh, material) { BackMaterial = material });
            }
            return new ModelVisual3D { Content = group };
        }
    }
}
