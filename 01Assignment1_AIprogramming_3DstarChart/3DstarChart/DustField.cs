using System.Windows.Media.Media3D;

namespace _3DstarChart
{
    /// <summary>
    /// A cloud of dust specks that stays around the camera. When the camera moves the specks stay where they are in space,
    /// so they stream past; a speck that leaves the cloud wraps round to the opposite side, so the cloud never runs out.
    /// Each speck is drawn as a short streak along the direction of travel, which gives the sense of speed.
    /// This class holds only the maths, so it can be unit tested without a window.
    /// </summary>
    public class DustField
    {
        /// <summary>How many camera-movement lengths a streak is stretched by.</summary>
        public const double StreakScale = 12.0;

        /// <summary>Shortest streak, in parsecs, so specks stay visible when the camera is still.</summary>
        public const double MinStreakLength = 0.03;

        private readonly Point3D[] _particles;
        private readonly double _halfSize;
        private readonly Random _random;

        private Point3D _cameraPosition;
        private Vector3D _lastMovement = new Vector3D(0, 0, 0);
        private bool _started = false;

        /// <param name="count">Number of specks.</param>
        /// <param name="size">Side length of the cube of dust centred on the camera, in parsecs.</param>
        /// <param name="random">Source of random positions (pass a seeded Random for repeatable results).</param>
        public DustField(int count, double size, Random random)
        {
            _particles = new Point3D[count];
            _halfSize = size / 2.0;
            _random = random;
        }

        /// <summary>Number of specks.</summary>
        public int Count => _particles.Length;

        /// <summary>
        /// Moves the cloud to follow the camera. The first call scatters the specks around the camera.
        /// </summary>
        /// <param name="camera">Current camera position.</param>
        /// <returns>True if anything changed (first call, or the camera moved), false if the picture is the same as before.</returns>
        public bool Update(Point3D camera)
        {
            if (!_started)
            {
                Scatter(camera);
                _cameraPosition = camera;
                _started = true;
                return true;
            }

            Vector3D movement = camera - _cameraPosition;
            if (movement.LengthSquared == 0) return false;

            _cameraPosition = camera;
            _lastMovement = movement;

            for (int i = 0; i < _particles.Length; i++)
            {
                Point3D p = _particles[i];
                _particles[i] = new Point3D(
                    Wrap(p.X, camera.X, _halfSize),
                    Wrap(p.Y, camera.Y, _halfSize),
                    Wrap(p.Z, camera.Z, _halfSize));
            }
            return true;
        }

        /// <summary>
        /// The streaks as pairs of points (start, end), ready for a Helix LinesVisual3D.
        /// </summary>
        public List<Point3D> GetStreakPoints()
        {
            Vector3D streak = _lastMovement * StreakScale;
            if (streak.Length < MinStreakLength)
            {
                // Keep the direction of the last movement; before any movement, point along -Z (the default view direction).
                Vector3D direction = _lastMovement.LengthSquared > 0 ? _lastMovement : new Vector3D(0, 0, -1);
                direction.Normalize();
                streak = direction * MinStreakLength;
            }

            var points = new List<Point3D>(_particles.Length * 2);
            foreach (Point3D p in _particles)
            {
                points.Add(p);
                points.Add(p + streak);
            }
            return points;
        }

        /// <summary>Copy of the current speck positions.</summary>
        public Point3D[] GetParticles()
        {
            return (Point3D[])_particles.Clone();
        }

        /// <summary>
        /// Wraps a value into the range [center - halfSize, center + halfSize). Values already inside come back unchanged.
        /// </summary>
        public static double Wrap(double value, double center, double halfSize)
        {
            double low = center - halfSize;
            double high = center + halfSize;

            // Return in-range values untouched: recalculating them would introduce tiny floating point errors.
            if (value >= low && value < high) return value;

            double size = 2 * halfSize;
            double wrapped = low + (value - low) - Math.Floor((value - low) / size) * size;

            // Guard against rounding pushing the result onto the upper edge.
            return wrapped >= high ? low : wrapped;
        }

        private void Scatter(Point3D camera)
        {
            for (int i = 0; i < _particles.Length; i++)
            {
                _particles[i] = new Point3D(
                    camera.X + (_random.NextDouble() * 2 - 1) * _halfSize,
                    camera.Y + (_random.NextDouble() * 2 - 1) * _halfSize,
                    camera.Z + (_random.NextDouble() * 2 - 1) * _halfSize);
            }
        }
    }
}
