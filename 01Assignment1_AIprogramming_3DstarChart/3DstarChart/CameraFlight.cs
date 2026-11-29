using _3DstarMap;
using HelixToolkit.Wpf;
using System.Windows.Media.Media3D;

namespace _3DstarChart
{
    /// <summary>
    /// Flies the viewport camera to a star.
    /// </summary>
    public static class CameraFlight
    {
        /// <summary>How far in front of the star the camera stops, in parsecs.</summary>
        public const double StopDistance = 2.0;

        /// <summary>
        /// Smoothly moves the camera so it ends <see cref="StopDistance"/> units in front of the star,
        /// still looking in the direction it was already facing. With <paramref name="seconds"/> of 0 or less the camera jumps there.
        /// </summary>
        /// <param name="viewport">The viewport whose PerspectiveCamera is moved.</param>
        /// <param name="target">The star to fly to.</param>
        /// <param name="seconds">Length of the flight in seconds.</param>
        public static void FlyTo(HelixViewport3D viewport, Star target, double seconds)
        {
            if (viewport.Camera is not PerspectiveCamera camera) return;

            Vector3D lookDirection = camera.LookDirection;
            if (lookDirection.Length == 0) return;

            // CameraHelper.LookAt places the camera at (target - lookDirection), so a look
            // direction of length StopDistance leaves the camera that far in front of the star.
            lookDirection.Normalize();
            lookDirection *= StopDistance;

            Point3D targetPoint = new Point3D(target.X, target.Y, target.Z);
            CameraHelper.LookAt(camera, targetPoint, lookDirection, camera.UpDirection, System.Math.Max(0, seconds) * 1000);
        }
    }
}
