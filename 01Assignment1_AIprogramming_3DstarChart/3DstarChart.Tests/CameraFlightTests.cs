using _3DstarMap;
using HelixToolkit.Wpf;
using System.Windows.Media.Media3D;

namespace _3DstarChart.Tests
{
    public class CameraFlightTests
    {
        /// <summary>WPF controls must be created on an STA thread.</summary>
        private static void RunOnStaThread(Action action)
        {
            Exception? failure = null;
            var thread = new Thread(() =>
            {
                try { action(); }
                catch (Exception ex) { failure = ex; }
            });
            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
            thread.Join();
            if (failure != null) throw new Exception("Test failed on STA thread", failure);
        }

        private static HelixViewport3D NewViewport()
        {
            return new HelixViewport3D
            {
                Camera = new PerspectiveCamera(new Point3D(0, 0, 30), new Vector3D(0, 0, -30), new Vector3D(0, 1, 0), 45)
            };
        }

        [Fact]
        public void FlyTo_WithZeroSeconds_EndsStopDistanceInFrontOfTheStar()
        {
            RunOnStaThread(() =>
            {
                var viewport = NewViewport();
                var star = new Star { X = 10, Y = 5, Z = -20 };

                CameraFlight.FlyTo(viewport, star, 0);

                var camera = (PerspectiveCamera)viewport.Camera;
                Assert.Equal(10, camera.Position.X, 6);
                Assert.Equal(5, camera.Position.Y, 6);
                Assert.Equal(-20 + CameraFlight.StopDistance, camera.Position.Z, 6);   // StopDistance before the star on the z axis
            });
        }

        [Fact]
        public void FlyTo_KeepsLookingTheSameWayAndEndsAtTheStar()
        {
            RunOnStaThread(() =>
            {
                var viewport = NewViewport();
                var star = new Star { X = 3, Y = 4, Z = 5 };

                CameraFlight.FlyTo(viewport, star, 0);

                var camera = (PerspectiveCamera)viewport.Camera;
                Vector3D look = camera.LookDirection;
                Assert.Equal(CameraFlight.StopDistance, look.Length, 6);
                Assert.Equal(-1, look.Z / look.Length, 6);

                // Camera position plus the look direction lands on the star.
                Point3D lookingAt = camera.Position + look;
                Assert.Equal(3, lookingAt.X, 6);
                Assert.Equal(4, lookingAt.Y, 6);
                Assert.Equal(5, lookingAt.Z, 6);
            });
        }

        [Fact]
        public void FlyTo_WithAnythingButAPerspectiveCamera_DoesNothing()
        {
            RunOnStaThread(() =>
            {
                var viewport = new HelixViewport3D { Camera = new OrthographicCamera() };

                CameraFlight.FlyTo(viewport, new Star { X = 1 }, 0);

                Assert.IsType<OrthographicCamera>(viewport.Camera);
            });
        }
    }
}
