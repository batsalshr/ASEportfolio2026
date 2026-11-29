using System.Windows.Input;
using System.Windows.Media.Media3D;

namespace _3DstarChart.Tests
{
    public class CameraControllerTests
    {
        private static PerspectiveCamera NewCamera()
        {
            return new PerspectiveCamera(new Point3D(0, 0, 30), new Vector3D(0, 0, -1), new Vector3D(0, 1, 0), 45);
        }

        [Fact]
        public void MoveForward_MovesAlongTheLookDirection()
        {
            var camera = NewCamera();
            new CameraController(camera).MoveForward(5);

            Assert.Equal(25, camera.Position.Z, 6);
        }

        [Fact]
        public void MoveRight_MovesToTheRightOfTheView()
        {
            var camera = NewCamera();
            new CameraController(camera).MoveRight(2);

            Assert.Equal(2, camera.Position.X, 6);
            Assert.Equal(30, camera.Position.Z, 6);
        }

        [Fact]
        public void MoveUp_MovesAlongTheUpDirection()
        {
            var camera = NewCamera();
            new CameraController(camera).MoveUp(3);

            Assert.Equal(3, camera.Position.Y, 6);
        }

        [Fact]
        public void Turn_NinetyDegreesLeftLooksAlongMinusX()
        {
            var camera = NewCamera();
            new CameraController(camera).Turn(90, 0);

            Assert.Equal(-1, camera.LookDirection.X, 6);
            Assert.Equal(0, camera.LookDirection.Z, 6);
        }

        [Fact]
        public void Turn_PitchUpTiltsTheViewUp()
        {
            var camera = NewCamera();
            new CameraController(camera).Turn(0, 30);

            Assert.True(camera.LookDirection.Y > 0);
        }

        [Fact]
        public void HandleKey_WMovesForwardAndShiftIsFiveTimesFaster()
        {
            var camera = NewCamera();
            var controller = new CameraController(camera);

            Assert.True(controller.HandleKey(Key.W, ModifierKeys.None));
            Assert.Equal(29, camera.Position.Z, 6);

            controller.HandleKey(Key.W, ModifierKeys.Shift);
            Assert.Equal(24, camera.Position.Z, 6);
        }

        [Fact]
        public void HandleKey_UnusedKeyIsNotHandled()
        {
            Assert.False(new CameraController(NewCamera()).HandleKey(Key.F5, ModifierKeys.None));
        }

        [Fact]
        public void HandleKey_HomeReturnsToTheStartView()
        {
            var camera = NewCamera();
            var controller = new CameraController(camera);
            controller.HandleKey(Key.W, ModifierKeys.Shift);
            controller.HandleKey(Key.Left, ModifierKeys.None);

            controller.HandleKey(Key.Home, ModifierKeys.None);

            Assert.Equal(new Point3D(0, 0, 30), camera.Position);
            Assert.Equal(new Vector3D(0, 0, -1), camera.LookDirection);
        }
    }
}
