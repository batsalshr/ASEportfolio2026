using _3DstarMap;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Media3D;

namespace _3DstarChart
{
    public partial class MainWindow : Window
    {
        private readonly StarCollection starChart;
        private readonly StarChartRenderer renderer;
        private readonly CameraController cameraController;

        public MainWindow()
        {
            InitializeComponent();

            starChart = new StarCollection(System.IO.Path.Combine(AppContext.BaseDirectory, "starchart.csv"));

            renderer = new StarChartRenderer(MainViewport, starChart.GetStars());
            renderer.Refresh();

            cameraController = new CameraController((PerspectiveCamera)MainViewport.Camera!);
            KeyDown += MainWindow_KeyDown;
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
            if (cameraController.HandleKey(e.Key, Keyboard.Modifiers))
            {
                e.Handled = true;
            }
        }
    }
}
