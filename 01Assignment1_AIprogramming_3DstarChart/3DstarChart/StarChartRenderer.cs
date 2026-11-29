using _3DstarMap;
using HelixToolkit.Wpf;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;

namespace _3DstarChart
{
    /// <summary>
    /// Draws a list of stars into a Helix viewport: soft round colour-coded stars sized by brightness,
    /// cyan name labels next to each star and a large glowing Sol.
    /// Every glow is a flat square that is turned to face the camera whenever the camera turns.
    /// Call <see cref="Refresh"/> after changing an option and <see cref="Stop"/> when the window closes.
    /// </summary>
    public class StarChartRenderer
    {
        private const double SunGlowRadius = 1.0;       // parsecs, largest half-width of the Sun's glow (seen from far away)
        private const double MinSunGlowRadius = 0.15;   // parsecs, smallest half-width (seen from close up)
        private const double SunGlowPerDistance = 0.05; // glow radius as a fraction of the distance from the camera
        private const double MinStarRadius = 0.06;      // parsecs, so faint stars are still visible
        private const double MaxStarRadius = 0.2;       // parsecs, so bright stars do not swallow their neighbours
        private const double SunAbsoluteMagnitude = 4.83;

        /// <summary>Label position relative to its star in screen pixels (x right, y down), so it stays next to the star at any zoom.</summary>
        private static readonly Vector LabelOffset = new Vector(0, -14);

        /// <summary>All the glows of one colour: one mesh holding one square per star.</summary>
        private class GlowBatch
        {
            public MeshGeometry3D Mesh { get; } = new MeshGeometry3D();
            public List<(Point3D Centre, double Radius)> Items { get; } = new List<(Point3D, double)>();

            /// <summary>The Sun's glow shrinks as the camera gets close, so it never swallows its neighbours.</summary>
            public bool IsSun { get; init; }
        }

        private readonly HelixViewport3D _viewport;
        private readonly List<Star> _stars;
        private readonly List<Visual3D> _drawn = new List<Visual3D>();
        private readonly List<GlowBatch> _batches = new List<GlowBatch>();

        private Vector3D _lastLook;
        private Vector3D _lastUp;
        private Point3D _lastPosition;

        /// <summary>Show the name label next to each star.</summary>
        public bool ShowNames { get; set; } = true;

        /// <summary>Hide stars that only have a catalogue number such as "HIP 13218".</summary>
        public bool HideCatalogueStars { get; set; } = false;

        public StarChartRenderer(HelixViewport3D viewport, List<Star> stars)
        {
            _viewport = viewport;
            _stars = stars;
            CompositionTarget.Rendering += OnRendering;
        }

        /// <summary>Stops following the camera. Call when the window closes.</summary>
        public void Stop()
        {
            CompositionTarget.Rendering -= OnRendering;
        }

        /// <summary>
        /// Visual radius of a star in parsecs. Brighter stars (lower absolute magnitude) are bigger,
        /// but only a little: the size grows with the fourth root of the luminosity and is limited to a sensible range.
        /// </summary>
        public static double StarRadius(Star star)
        {
            double luminosity = Math.Pow(10, (SunAbsoluteMagnitude - star.AbsoluteMagnitude) / 2.5);
            double radius = 0.05 * Math.Pow(luminosity, 0.25);
            return Math.Clamp(radius, MinStarRadius, MaxStarRadius);
        }

        /// <summary>
        /// Radius of the Sun's glow in parsecs for a camera at the given distance. Far away it is the full
        /// <see cref="SunGlowRadius"/>; closer in it shrinks in proportion to the distance, down to a minimum,
        /// so that stars next to the Sun (Barnard's Star, Alpha Centauri...) are not hidden inside its glow.
        /// </summary>
        public static double SunRadius(double distanceToCamera)
        {
            return Math.Clamp(distanceToCamera * SunGlowPerDistance, MinSunGlowRadius, SunGlowRadius);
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
            _batches.Clear();

            var batchByColour = new Dictionary<Color, GlowBatch>();
            var labels = new List<BillboardTextItem>();

            foreach (Star star in StarFilter.Apply(_stars, HideCatalogueStars))
            {
                Point3D position = new Point3D(star.X, star.Y, star.Z);
                Color colour = StarModelFactory.GetColourFromSpectrum(star.SpectralType);

                // Sol sits at the origin and is drawn much larger than the other stars, in a batch of its own.
                bool isSun = star.Id == 0;
                double radius = isSun ? SunGlowRadius : StarRadius(star);

                if (isSun)
                {
                    var sunBatch = new GlowBatch { IsSun = true };
                    sunBatch.Items.Add((position, radius));
                    _batches.Add(sunBatch);
                    Add(CreateGlowVisual(sunBatch.Mesh, colour));
                }
                else
                {
                    if (!batchByColour.TryGetValue(colour, out GlowBatch? batch))
                    {
                        batch = new GlowBatch();
                        batchByColour[colour] = batch;
                        _batches.Add(batch);
                    }
                    batch.Items.Add((position, radius));
                }

                labels.Add(new BillboardTextItem { Text = star.Name, Position = position });
            }

            // One model per colour keeps the number of 3D objects small.
            foreach (var group in batchByColour)
            {
                Add(CreateGlowVisual(group.Value.Mesh, group.Key));
            }

            foreach (GlowBatch batch in _batches)
            {
                SetUpSquares(batch);
            }
            FaceCamera(force: true);

            if (ShowNames)
            {
                Add(new BillboardTextGroupVisual3D
                {
                    Items = labels,
                    Offset = LabelOffset,
                    PinBrush = Brushes.Transparent,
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
        /// Gives each square of a batch its texture corners and two triangles. The corner positions come later, from <see cref="FaceCamera"/>.
        /// </summary>
        private static void SetUpSquares(GlowBatch batch)
        {
            var textureCoordinates = new PointCollection(batch.Items.Count * 4);
            var triangles = new Int32Collection(batch.Items.Count * 6);

            for (int i = 0; i < batch.Items.Count; i++)
            {
                int first = i * 4;
                textureCoordinates.Add(new Point(0, 1));
                textureCoordinates.Add(new Point(1, 1));
                textureCoordinates.Add(new Point(1, 0));
                textureCoordinates.Add(new Point(0, 0));

                foreach (int corner in new[] { 0, 1, 2, 0, 2, 3 })
                {
                    triangles.Add(first + corner);
                }
            }

            batch.Mesh.TextureCoordinates = textureCoordinates;
            batch.Mesh.TriangleIndices = triangles;
        }

        private void OnRendering(object? sender, EventArgs e)
        {
            FaceCamera(force: false);
        }

        /// <summary>
        /// Turns every glow square to face the camera, and sizes the Sun's glow for its distance, if the camera has turned or moved since the last time.
        /// </summary>
        private void FaceCamera(bool force)
        {
            if (_viewport.Camera is not PerspectiveCamera camera) return;

            Vector3D look = camera.LookDirection;
            Vector3D up = camera.UpDirection;
            Point3D position = camera.Position;
            if (!force && look == _lastLook && up == _lastUp && position == _lastPosition) return;

            _lastLook = look;
            _lastUp = up;
            _lastPosition = position;

            // Two directions in the screen plane: to the right of the view, and up the screen.
            Vector3D right = Vector3D.CrossProduct(look, up);
            if (right.LengthSquared == 0) return;
            right.Normalize();
            Vector3D screenUp = Vector3D.CrossProduct(right, look);
            screenUp.Normalize();

            foreach (GlowBatch batch in _batches)
            {
                var positions = new Point3DCollection(batch.Items.Count * 4);
                foreach (var (centre, starRadius) in batch.Items)
                {
                    double radius = batch.IsSun ? SunRadius((centre - position).Length) : starRadius;
                    Vector3D u = right * radius;
                    Vector3D v = screenUp * radius;
                    positions.Add(centre - u - v);
                    positions.Add(centre + u - v);
                    positions.Add(centre + u + v);
                    positions.Add(centre - u + v);
                }
                batch.Mesh.Positions = positions;
            }
        }

        /// <summary>
        /// Wraps a mesh of glow squares in a visual textured with a soft round gradient:
        /// a white-hot core, the star colour, then a smooth fade to transparent.
        /// The square corners and triangles are fixed here; <see cref="FaceCamera"/> fills in the positions.
        /// </summary>
        private ModelVisual3D CreateGlowVisual(MeshGeometry3D mesh, Color colour)
        {
            var gradient = new RadialGradientBrush();
            gradient.GradientStops.Add(new GradientStop(Colors.White, 0.0));
            gradient.GradientStops.Add(new GradientStop(Colors.White, 0.12));   // white-hot core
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
            var model = new GeometryModel3D(mesh, material) { BackMaterial = material };
            return new ModelVisual3D { Content = model };
        }
    }
}
