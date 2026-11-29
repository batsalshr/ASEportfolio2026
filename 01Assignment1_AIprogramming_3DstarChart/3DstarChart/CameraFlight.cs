using System;
using System.Windows.Media.Media3D;
using HelixToolkit.Wpf;
using _3DstarMap;

namespace _3DstarChart
{
    public class CameraFlight
    {
        public static void FlyTo(HelixViewport3D viewport, Star target, double seconds)
        {
            var camera = viewport.Camera as PerspectiveCamera;
            if (camera == null) return;

            Point3D targetPoint = new Point3D(target.X, target.Y, target.Z);

            Vector3D lookDirection = camera.LookDirection;
            double length = lookDirection.Length;
            if (length > 0)
            {
                lookDirection = (lookDirection / length) * 2;
            }

            CameraHelper.LookAt(camera, targetPoint, lookDirection, camera.UpDirection, seconds * 1000);
        }
    }
}
