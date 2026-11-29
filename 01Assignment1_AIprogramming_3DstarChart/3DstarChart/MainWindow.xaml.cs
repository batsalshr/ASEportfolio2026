using _3DstarMap;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Media3D;
using System.Windows.Threading;

namespace _3DstarChart
{
    public partial class MainWindow : Window
    {
        private const double FlightSeconds = 4.0;

        private readonly StarCollection starChart;
        private readonly StarChartRenderer renderer;
        private readonly CameraController cameraController;

        private readonly DustRenderer dustRenderer;

        private Star currentStar;
        private bool isFlying = false;

        public MainWindow()
        {
            InitializeComponent();

            starChart = new StarCollection(System.IO.Path.Combine(AppContext.BaseDirectory, "starchart.csv"));

            renderer = new StarChartRenderer(MainViewport, starChart.GetStars());
            renderer.Refresh();

            cameraController = new CameraController((PerspectiveCamera)MainViewport.Camera!);
            KeyDown += MainWindow_KeyDown;

            // Dust specks around the camera: 1000 specks in a 20 parsec cube.
            dustRenderer = new DustRenderer(MainViewport, new DustField(1000, 20, new Random()));
            Closed += (sender, e) => dustRenderer.Stop();

            // We start at Sol (id 0), the first star in the file.
            currentStar = starChart.GetStars().First(s => s.Id == 0);
            RefreshLocalStars();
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

        /// <summary>Number of stars to list: 5 or 10, from the combo box.</summary>
        private int LocalStarCount => LocalCountComboBox.SelectedIndex == 1 ? 10 : 5;

        /// <summary>Rebuilds the "local stars" list for the star we are currently at.</summary>
        private void RefreshLocalStars()
        {
            CurrentStarText.Text = currentStar.Name;
            LocalStarsList.ItemsSource = LocalStarFinder.GetNearest(starChart.GetStars(), currentStar, LocalStarCount);
        }

        private void LocalCount_Changed(object sender, SelectionChangedEventArgs e)
        {
            // Raised while the window is still being built, before the current star exists.
            if (currentStar == null) return;

            RefreshLocalStars();
        }

        private void LocalStarsList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (LocalStarsList.SelectedItem is not LocalStar selected || isFlying) return;

            FlyToStar(selected.Star);
        }

        /// <summary>
        /// Flies the camera to a star. The list is rebuilt for the new star once the flight has finished.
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
                RefreshLocalStars();
            };
            arrival.Start();
        }
    }
}
