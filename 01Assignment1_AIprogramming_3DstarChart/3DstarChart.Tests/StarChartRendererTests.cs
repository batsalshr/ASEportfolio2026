using _3DstarMap;

namespace _3DstarChart.Tests
{
    public class StarChartRendererTests
    {
        private static Star WithAbsoluteMagnitude(double absoluteMagnitude)
        {
            return new Star { AbsoluteMagnitude = absoluteMagnitude };
        }

        [Fact]
        public void StarRadius_VeryBrightStarIsCappedAtTheMaximum()
        {
            Assert.Equal(0.2, StarChartRenderer.StarRadius(WithAbsoluteMagnitude(-7)));
        }

        [Fact]
        public void StarRadius_VeryFaintStarKeepsTheMinimumSoItStaysVisible()
        {
            Assert.Equal(0.06, StarChartRenderer.StarRadius(WithAbsoluteMagnitude(16)));
        }

        [Fact]
        public void StarRadius_SunIsNotSmallerThanTheMinimum()
        {
            Assert.True(StarChartRenderer.StarRadius(WithAbsoluteMagnitude(4.83)) >= 0.06);
        }

        [Fact]
        public void StarRadius_BrighterStarsAreNeverSmaller()
        {
            double previous = 0;
            for (double magnitude = 16; magnitude >= -7; magnitude -= 0.5)   // getting brighter
            {
                double radius = StarChartRenderer.StarRadius(WithAbsoluteMagnitude(magnitude));

                Assert.True(radius >= previous);
                previous = radius;
            }
        }

        [Theory]
        [InlineData(-12)]
        [InlineData(0)]
        [InlineData(4.85)]
        [InlineData(20)]
        public void StarRadius_AlwaysStaysInsideTheAllowedRange(double magnitude)
        {
            Assert.InRange(StarChartRenderer.StarRadius(WithAbsoluteMagnitude(magnitude)), 0.06, 0.2);
        }

        // ---- the Sun's glow shrinks as the camera gets close ----

        [Fact]
        public void SunRadius_FarAwayIsTheFullSize()
        {
            Assert.Equal(1.0, StarChartRenderer.SunRadius(30));
            Assert.Equal(1.0, StarChartRenderer.SunRadius(1000));
        }

        [Fact]
        public void SunRadius_CloseUpIsSmallerThanTheDistanceToTheNearestNeighbour()
        {
            // Barnard's Star is about 1.8 pc from the Sun: the glow must not reach it when we are 2.3 pc from the Sun.
            Assert.True(StarChartRenderer.SunRadius(2.3) < 0.2);
        }

        [Fact]
        public void SunRadius_NeverDropsBelowTheMinimum()
        {
            Assert.Equal(0.15, StarChartRenderer.SunRadius(0));
            Assert.Equal(0.15, StarChartRenderer.SunRadius(0.5));
        }

        [Fact]
        public void SunRadius_GrowsWithDistance()
        {
            double previous = 0;
            for (double distance = 0; distance <= 40; distance += 1)
            {
                double radius = StarChartRenderer.SunRadius(distance);

                Assert.True(radius >= previous);
                previous = radius;
            }
        }
    }
}
