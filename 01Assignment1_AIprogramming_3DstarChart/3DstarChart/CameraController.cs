using System.Windows.Input;
using System.Windows.Media.Media3D;

namespace _3DstarChart
{
    /// <summary>
    /// Keyboard control of a perspective camera: W/S or +/- move forward and back, A/D move left and right,
    /// Q/E move down and up, arrow keys turn the view, Home returns to the start view. Shift moves five times faster.
    /// </summary>
    public class CameraController
    {
        private const double MoveStep = 1.0;   // parsecs per key press
        private const double TurnStep = 3.0;   // degrees per key press
        private const double ShiftFactor = 5.0;

        private readonly PerspectiveCamera _camera;
        private readonly Point3D _startPosition;
        private readonly Vector3D _startLook;
        private readonly Vector3D _startUp;

        public CameraController(PerspectiveCamera camera)
        {
            _camera = camera;
            _startPosition = camera.Position;
            _startLook = camera.LookDirection;
            _startUp = camera.UpDirection;
        }

        /// <summary>
        /// Applies a key press to the camera.
        /// </summary>
        /// <returns>True if the key was one the controller uses.</returns>
        public bool HandleKey(Key key, ModifierKeys modifiers)
        {
            double factor = modifiers.HasFlag(ModifierKeys.Shift) ? ShiftFactor : 1.0;

            switch (key)
            {
                case Key.W: case Key.Add: case Key.OemPlus: MoveForward(MoveStep * factor); return true;
                case Key.S: case Key.Subtract: case Key.OemMinus: MoveForward(-MoveStep * factor); return true;
                case Key.D: MoveRight(MoveStep * factor); return true;
                case Key.A: MoveRight(-MoveStep * factor); return true;
                case Key.E: MoveUp(MoveStep * factor); return true;
                case Key.Q: MoveUp(-MoveStep * factor); return true;
                case Key.Left: Turn(TurnStep * factor, 0); return true;
                case Key.Right: Turn(-TurnStep * factor, 0); return true;
                case Key.Up: Turn(0, TurnStep * factor); return true;
                case Key.Down: Turn(0, -TurnStep * factor); return true;
                case Key.Home: Reset(); return true;
                default: return false;
            }
        }

        /// <summary>Moves along the viewing direction (negative moves backwards).</summary>
        public void MoveForward(double distance)
        {
            Vector3D look = _camera.LookDirection;
            look.Normalize();
            _camera.Position += look * distance;
        }

        /// <summary>Moves sideways to the right of the view (negative moves left).</summary>
        public void MoveRight(double distance)
        {
            _camera.Position += RightVector() * distance;
        }

        /// <summary>Moves along the camera's up direction (negative moves down).</summary>
        public void MoveUp(double distance)
        {
            Vector3D up = _camera.UpDirection;
            up.Normalize();
            _camera.Position += up * distance;
        }

        /// <summary>
        /// Turns the view. Positive yaw turns left, positive pitch looks up (degrees).
        /// </summary>
        public void Turn(double yawDegrees, double pitchDegrees)
        {
            Vector3D look = _camera.LookDirection;
            Vector3D up = _camera.UpDirection;

            if (yawDegrees != 0)
            {
                look = Rotate(look, up, yawDegrees);
            }
            if (pitchDegrees != 0)
            {
                Vector3D right = Vector3D.CrossProduct(look, up);
                right.Normalize();
                look = Rotate(look, right, pitchDegrees);
                up = Rotate(up, right, pitchDegrees);
            }

            _camera.LookDirection = look;
            _camera.UpDirection = up;
        }

        /// <summary>Returns the camera to where it started.</summary>
        public void Reset()
        {
            _camera.Position = _startPosition;
            _camera.LookDirection = _startLook;
            _camera.UpDirection = _startUp;
        }

        private Vector3D RightVector()
        {
            Vector3D right = Vector3D.CrossProduct(_camera.LookDirection, _camera.UpDirection);
            right.Normalize();
            return right;
        }

        private static Vector3D Rotate(Vector3D vector, Vector3D axis, double degrees)
        {
            var matrix = Matrix3D.Identity;
            matrix.Rotate(new Quaternion(axis, degrees));
            return matrix.Transform(vector);
        }
    }
}
