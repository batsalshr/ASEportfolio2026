using HelixToolkit.Wpf;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace _3DstarChart
{
    /// <summary>
    /// Draws a <see cref="DustField"/> in a viewport. Every rendered frame it follows the camera and redraws the streaks.
    /// </summary>
    public class DustRenderer
    {
        private readonly HelixViewport3D _viewport;
        private readonly DustField _field;
        private readonly LinesVisual3D _lines;

        public DustRenderer(HelixViewport3D viewport, DustField field)
        {
            _viewport = viewport;
            _field = field;
            _lines = new LinesVisual3D { Color = Color.FromArgb(150, 255, 255, 255), Thickness = 1.0 };

            _viewport.Children.Add(_lines);
            CompositionTarget.Rendering += OnRendering;
        }

        /// <summary>Stops the animation and removes the dust. Call when the window closes.</summary>
        public void Stop()
        {
            CompositionTarget.Rendering -= OnRendering;
            _viewport.Children.Remove(_lines);
        }

        private void OnRendering(object? sender, EventArgs e)
        {
            if (_viewport.Camera is not PerspectiveCamera camera) return;

            // Only rebuild the lines when the camera has moved (or on the first frame).
            if (_field.Update(camera.Position))
            {
                _lines.Points = new Point3DCollection(_field.GetStreakPoints());
            }
        }
    }
}
