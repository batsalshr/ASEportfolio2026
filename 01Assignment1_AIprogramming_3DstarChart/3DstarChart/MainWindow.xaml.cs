using _3DstarMap;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using System.Windows.Threading;

namespace _3DstarChart
{
    public partial class MainWindow : Window
    {
        private const double FlightSeconds = 4.0;
        private const int ClosestCount = 5;
        private const int DeepRangeCount = 5;

        private readonly StarCollection starChart;
        private readonly StarChartRenderer renderer;
        private readonly ConstellationRenderer constellations;
        private readonly CameraController cameraController;
        private readonly DustRenderer dustRenderer;
        private readonly PerspectiveCamera camera;

        private Star currentStar;
        private bool isFlying = false;
        private Vector3D lastShownLook;

        public MainWindow()
        {
            InitializeComponent();

            starChart = new StarCollection(System.IO.Path.Combine(AppContext.BaseDirectory, "starchart.csv"));

            renderer = new StarChartRenderer(MainViewport, starChart.GetStars());
            renderer.Refresh();

            // Constellation figures are built once from the star data; the check box only shows or hides them.
            constellations = new ConstellationRenderer(MainViewport, ConstellationLines.Build(starChart.GetStars()));

            camera = (PerspectiveCamera)MainViewport.Camera!;
            cameraController = new CameraController(camera);
            KeyDown += MainWindow_KeyDown;

            // Dust specks around the camera: 1000 specks in a 20 parsec cube.
            dustRenderer = new DustRenderer(MainViewport, new DustField(1000, 20, new Random()));

            // We start at Sol (id 0), the first star in the file.
            currentStar = starChart.GetStars().First(s => s.Id == 0);
            RefreshInformation();

            CompositionTarget.Rendering += UpdateViewDirection;
            Closed += (sender, e) =>
            {
                CompositionTarget.Rendering -= UpdateViewDirection;
                dustRenderer.Stop();
                renderer.Stop();
            };
        }

        private void Constellations_Changed(object sender, RoutedEventArgs e)
        {
            // The check box raises events while the window is still being built.
            if (constellations == null) return;

            constellations.Visible = ConstellationCheckBox.IsChecked == true;
        }

        private void Options_Changed(object sender, RoutedEventArgs e)
        {
            // The check boxes raise events while the window is still being built.
            if (renderer == null) return;

            renderer.ShowNames = ShowNamesCheckBox.IsChecked == true;
            renderer.HideCatalogueStars = HideCatalogueCheckBox.IsChecked == true;
            renderer.Refresh();
        }

        private void MainWindow_KeyDown(object sender, KeyEventArgs e)
        {
            // Keys are ignored while a flight is running so the camera is not pulled two ways.
            if (isFlying) return;

            if (cameraController.HandleKey(e.Key, Keyboard.Modifiers))
            {
                e.Handled = true;
            }
        }

        /// <summary>
        /// Fills the information panel for the star we are at: its details and the closest and next closest stars.
        /// </summary>
        private void RefreshInformation()
        {
            Star star = currentStar;
            CurrentStarText.Text = star.Name.ToUpperInvariant();
            ClassText.Text = $"CLASS: {star.SpectralType}";
            ConstellationText.Text = $"CONSTELLATION: {star.Constellation.ToUpperInvariant()}";
            CoordsText.Text = FormattableString.Invariant($"X:{star.X:F2} Y:{star.Y:F2} Z:{star.Z:F2}");
            CatalogText.Text = $"CATALOG ID: {star.Id}";

            List<LocalStar> nearest = LocalStarFinder.GetNearest(starChart.GetStars(), star, ClosestCount + DeepRangeCount);
            ClosestList.ItemsSource = nearest.Take(ClosestCount).ToList();
            DeepRangeList.ItemsSource = nearest.Skip(ClosestCount).ToList();
        }

        /// <summary>
        /// Shows which way the camera is looking, as a bearing and path in the same terms as the star list.
        /// Runs every frame but only changes the text when the camera has turned.
        /// </summary>
        private void UpdateViewDirection(object? sender, EventArgs e)
        {
            Vector3D look = camera.LookDirection;
            if (look == lastShownLook) return;

            lastShownLook = look;
            ViewText.Text = $"VIEW BRG: {StarNavigator.FormatBearing(StarNavigator.BearingDegrees(look))}° | PTH: {StarNavigator.FormatPath(StarNavigator.PathDegrees(look))}°";
        }

        private void NeighbourList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (sender is not ListBox list || list.SelectedItem is not LocalStar selected || isFlying) return;

            FlyToStar(selected.Star);
        }

        /// <summary>
        /// Flies the camera to a star. The panel is rebuilt for the new star once the flight has finished.
        /// </summary>
        private void FlyToStar(Star target)
        {
            isFlying = true;
            FlightStatusText.Text = $"Flying to {target.Name}...";
            CameraFlight.FlyTo(MainViewport, target, FlightSeconds);

            var arrival = new DispatcherTimer { Interval = TimeSpan.FromSeconds(FlightSeconds) };
            arrival.Tick += (sender, e) =>
            {
                arrival.Stop();
                currentStar = target;
                isFlying = false;
                FlightStatusText.Text = $"Arrived at {target.Name}";
                RefreshInformation();
            };
            arrival.Start();
        }
    }
}
