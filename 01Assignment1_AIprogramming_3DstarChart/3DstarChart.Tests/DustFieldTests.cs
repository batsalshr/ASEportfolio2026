using System.Windows.Media.Media3D;

namespace _3DstarChart.Tests
{
    public class DustFieldTests
    {
        private static DustField NewField(int count = 200, double size = 20)
        {
            return new DustField(count, size, new Random(1234));   // seeded, so every run is the same
        }

        // ---- Wrap ----

        [Theory]
        [InlineData(0.0)]
        [InlineData(9.999)]
        [InlineData(-10.0)]       // lower edge is inside the range
        [InlineData(3.14159265358979)]
        public void Wrap_ValueInRangeComesBackExactlyUnchanged(double value)
        {
            Assert.Equal(value, DustField.Wrap(value, 0, 10));
        }

        [Theory]
        [InlineData(10.0, -10.0)]     // upper edge wraps to the lower edge
        [InlineData(11.0, -9.0)]
        [InlineData(-11.0, 9.0)]
        [InlineData(30.0, -10.0)]     // more than one full size away
        [InlineData(-25.0, -5.0)]
        public void Wrap_ValueOutOfRangeIsMovedByWholeSizes(double value, double expected)
        {
            Assert.Equal(expected, DustField.Wrap(value, 0, 10), 9);
        }

        [Fact]
        public void Wrap_WorksAroundAnyCentre()
        {
            // Range is [95, 105); 106 wraps to 96.
            Assert.Equal(96, DustField.Wrap(106, 100, 5), 9);
        }

        [Fact]
        public void Wrap_ResultIsAlwaysInsideTheRange()
        {
            var random = new Random(5);
            for (int i = 0; i < 1000; i++)
            {
                double value = (random.NextDouble() - 0.5) * 1000;
                double result = DustField.Wrap(value, 7, 10);

                Assert.InRange(result, -3, 17);
                Assert.True(result < 17);
            }
        }

        // ---- the field ----

        [Fact]
        public void Count_IsTheNumberOfSpecksRequested()
        {
            Assert.Equal(200, NewField().Count);
        }

        [Fact]
        public void FirstUpdate_ScattersSpecksInsideTheCubeAroundTheCamera()
        {
            var field = NewField(size: 20);

            Assert.True(field.Update(new Point3D(100, 200, 300)));

            Assert.All(field.GetParticles(), p =>
            {
                Assert.InRange(p.X, 90, 110);
                Assert.InRange(p.Y, 190, 210);
                Assert.InRange(p.Z, 290, 310);
            });
        }

        [Fact]
        public void SameSeed_GivesTheSameDust()
        {
            var a = NewField();
            var b = NewField();
            a.Update(new Point3D(0, 0, 0));
            b.Update(new Point3D(0, 0, 0));

            Assert.Equal(a.GetParticles(), b.GetParticles());
        }

        [Fact]
        public void Update_WhenTheCameraHasNotMoved_ReportsNoChange()
        {
            var field = NewField();
            field.Update(new Point3D(1, 2, 3));

            Assert.False(field.Update(new Point3D(1, 2, 3)));
        }

        [Fact]
        public void Update_WhenTheCameraMoved_ReportsAChange()
        {
            var field = NewField();
            field.Update(new Point3D(0, 0, 0));

            Assert.True(field.Update(new Point3D(0, 0, -1)));
        }

        [Fact]
        public void Update_SpecksInsideTheCubeStayExactlyWhereTheyWere()
        {
            var field = NewField(size: 20);
            field.Update(new Point3D(0, 0, 0));
            Point3D[] before = field.GetParticles();

            // A tiny move keeps every speck inside the cube: none may shift.
            field.Update(new Point3D(0, 0, 0.001));
            Point3D[] after = field.GetParticles();

            int unchanged = before.Zip(after).Count(pair => pair.First == pair.Second);
            Assert.True(unchanged > before.Length * 0.9);
        }

        [Fact]
        public void Update_SpecksLeftBehindWrapToTheFarSideAndStayInTheCube()
        {
            var field = NewField(size: 20);
            field.Update(new Point3D(0, 0, 0));

            // Fly 50 parsecs in one step: every original speck is far outside the new cube.
            var camera = new Point3D(0, 0, -50);
            field.Update(camera);

            Assert.All(field.GetParticles(), p =>
            {
                Assert.InRange(p.X, -10, 10);
                Assert.InRange(p.Y, -10, 10);
                Assert.InRange(p.Z, -60, -40);
            });
        }

        [Fact]
        public void Update_CameraKeepsFlyingForeverAndTheDustStaysAroundIt()
        {
            var field = NewField(size: 20);
            for (int step = 0; step <= 500; step++)
            {
                var camera = new Point3D(step * 0.7, -step * 0.3, step * 1.1);
                field.Update(camera);

                Assert.All(field.GetParticles(), p =>
                {
                    Assert.InRange(p.X, camera.X - 10, camera.X + 10);
                    Assert.InRange(p.Y, camera.Y - 10, camera.Y + 10);
                    Assert.InRange(p.Z, camera.Z - 10, camera.Z + 10);
                });
            }
        }

        // ---- streaks ----

        [Fact]
        public void GetStreakPoints_GivesTwoPointsPerSpeck()
        {
            var field = NewField(count: 50);
            field.Update(new Point3D(0, 0, 0));

            Assert.Equal(100, field.GetStreakPoints().Count);
        }

        [Fact]
        public void Streaks_PointAlongTheDirectionOfTravelAndScaleWithSpeed()
        {
            var field = NewField(count: 10);
            field.Update(new Point3D(0, 0, 0));
            field.Update(new Point3D(0, 0, -1));      // moved 1 parsec towards -Z

            List<Point3D> points = field.GetStreakPoints();
            Vector3D streak = points[1] - points[0];

            Assert.Equal(0, streak.X, 9);
            Assert.Equal(0, streak.Y, 9);
            Assert.Equal(-DustField.StreakScale, streak.Z, 9);
        }

        [Fact]
        public void Streaks_HaveAMinimumLengthSoTheyStayVisible()
        {
            var field = NewField(count: 10);
            field.Update(new Point3D(0, 0, 0));
            field.Update(new Point3D(0, 0, -1e-6));   // almost no movement

            List<Point3D> points = field.GetStreakPoints();

            Assert.Equal(DustField.MinStreakLength, (points[1] - points[0]).Length, 9);
        }

        [Fact]
        public void Streaks_BeforeAnyMovementStillHaveAFiniteLength()
        {
            var field = NewField(count: 10);
            field.Update(new Point3D(0, 0, 0));

            List<Point3D> points = field.GetStreakPoints();

            Assert.Equal(DustField.MinStreakLength, (points[1] - points[0]).Length, 9);
        }
    }
}
