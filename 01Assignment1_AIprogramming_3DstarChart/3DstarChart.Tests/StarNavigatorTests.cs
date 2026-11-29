using _3DstarMap;

namespace _3DstarChart.Tests
{
    public class StarNavigatorTests
    {
        private static Star At(double x, double y, double z)
        {
            return new Star { X = x, Y = y, Z = z };
        }

        private static readonly Star Sun = At(0, 0, 0);

        [Fact]
        public void Distance_OneParsecIsAboutThreePointTwoSixLightYears()
        {
            Assert.Equal(3.26156, StarNavigator.DistanceInLightYears(Sun, At(1, 0, 0)), 6);
        }

        [Fact]
        public void Distance_UsesAllThreeAxes()
        {
            // 3-4-12 triangle: sqrt(9 + 16 + 144) = 13 parsecs
            Assert.Equal(13 * 3.26156, StarNavigator.DistanceInLightYears(Sun, At(3, 4, 12)), 6);
        }

        [Fact]
        public void Distance_IsTheSameInBothDirections()
        {
            Star a = At(1, 2, 3);
            Star b = At(-4, 5, 0.5);

            Assert.Equal(StarNavigator.DistanceInLightYears(a, b), StarNavigator.DistanceInLightYears(b, a), 9);
        }

        [Fact]
        public void Distance_RealProximaCentauriIsAboutFourPointTwoLightYears()
        {
            // Proxima Centauri from the HYG data (parsecs).
            Star proxima = At(-0.47, -0.36, -1.15);

            Assert.InRange(StarNavigator.DistanceInLightYears(Sun, proxima), 4.1, 4.4);
        }

        [Theory]
        [InlineData(1, 0, 0)]      // along +X
        [InlineData(0, 1, 90)]     // along +Y
        [InlineData(-1, 0, 180)]   // along -X
        [InlineData(0, -1, 270)]   // along -Y
        [InlineData(1, 1, 45)]
        [InlineData(-1, -1, 225)]
        public void Bearing_IsMeasuredFromPlusXTowardsPlusY(double x, double y, double expected)
        {
            Assert.Equal(expected, StarNavigator.BearingDegrees(Sun, At(x, y, 0)), 6);
        }

        [Fact]
        public void Bearing_JustBelowThePlusXAxisIsJustUnder360()
        {
            double bearing = StarNavigator.BearingDegrees(Sun, At(1, -0.001, 0));

            Assert.InRange(bearing, 359, 360);
        }

        [Fact]
        public void Bearing_NeverReaches360()
        {
            double bearing = StarNavigator.BearingDegrees(Sun, At(1, -1e-20, 0));

            Assert.InRange(bearing, 0, 359.999999);
        }

        [Fact]
        public void Bearing_IgnoresHeight()
        {
            Assert.Equal(90, StarNavigator.BearingDegrees(Sun, At(0, 1, 50)), 6);
        }

        [Fact]
        public void Bearing_IsRelativeToTheStartingStar()
        {
            Assert.Equal(90, StarNavigator.BearingDegrees(At(5, 5, 5), At(5, 6, 5)), 6);
        }

        [Theory]
        [InlineData(1, 0, 0, 0)]       // level
        [InlineData(1, 0, 1, 45)]      // up at 45 degrees
        [InlineData(1, 0, -1, -45)]    // down at 45 degrees
        [InlineData(0, 0, 5, 90)]      // straight up
        [InlineData(0, 0, -5, -90)]    // straight down
        public void Path_IsAngleAboveOrBelowTheXYPlane(double x, double y, double z, double expected)
        {
            Assert.Equal(expected, StarNavigator.PathDegrees(Sun, At(x, y, z)), 6);
        }

        [Fact]
        public void SameStar_GivesZeroForEverything()
        {
            Star star = At(2, 3, 4);

            Assert.Equal(0, StarNavigator.DistanceInLightYears(star, star));
            Assert.Equal(0, StarNavigator.BearingDegrees(star, star));
            Assert.Equal(0, StarNavigator.PathDegrees(star, star));
        }

        [Fact]
        public void StarsAtIdenticalCoordinates_LikeAlphaCentauriAAndB_AreZeroLightYearsApart()
        {
            Star a = At(-0.495, -0.414, -1.156);
            Star b = At(-0.495, -0.414, -1.156);

            Assert.Equal(0, StarNavigator.DistanceInLightYears(a, b));
        }
    }
}
