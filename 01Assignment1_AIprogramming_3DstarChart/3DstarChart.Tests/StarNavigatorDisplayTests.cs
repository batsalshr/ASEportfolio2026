using _3DstarMap;
using System.Windows.Media.Media3D;

namespace _3DstarChart.Tests
{
    /// <summary>
    /// Tests for the direction-vector overloads and the display formatting used by the information panel.
    /// </summary>
    public class StarNavigatorDisplayTests
    {
        // ---- bearing and path of a direction vector (used for "VIEW BRG | PTH") ----

        [Theory]
        [InlineData(1, 0, 0, 0)]
        [InlineData(0, 1, 0, 90)]       // looking along +Y: the start-up view
        [InlineData(-1, 0, 0, 180)]
        [InlineData(0, -1, 0, 270)]
        [InlineData(0, 0, 1, 0)]        // straight up has no horizontal direction
        public void BearingOfAVector_IsMeasuredFromPlusXTowardsPlusY(double x, double y, double z, double expected)
        {
            Assert.Equal(expected, StarNavigator.BearingDegrees(new Vector3D(x, y, z)), 6);
        }

        [Theory]
        [InlineData(0, 1, 0, 0)]        // level
        [InlineData(0, 30, 30, 45)]
        [InlineData(0, 0, 1, 90)]
        [InlineData(0, 0, -1, -90)]
        public void PathOfAVector_IsTheAngleAboveOrBelowTheXYPlane(double x, double y, double z, double expected)
        {
            Assert.Equal(expected, StarNavigator.PathDegrees(new Vector3D(x, y, z)), 6);
        }

        [Fact]
        public void StarOverloads_GiveTheSameAnswerAsTheVectorOverloads()
        {
            var from = new Star { X = 1, Y = 2, Z = 3 };
            var to = new Star { X = -4, Y = 7, Z = 1 };
            var direction = new Vector3D(-5, 5, -2);

            Assert.Equal(StarNavigator.BearingDegrees(direction), StarNavigator.BearingDegrees(from, to), 9);
            Assert.Equal(StarNavigator.PathDegrees(direction), StarNavigator.PathDegrees(from, to), 9);
        }

        // ---- formatting ----

        [Theory]
        [InlineData(90, "090")]
        [InlineData(0, "000")]
        [InlineData(7.4, "007")]
        [InlineData(296.2, "296")]
        [InlineData(359.4, "359")]
        [InlineData(359.6, "000")]      // rounds up to 360, which is the same direction as 0
        public void FormatBearing_IsThreeDigits(double degrees, string expected)
        {
            Assert.Equal(expected, StarNavigator.FormatBearing(degrees));
        }

        [Theory]
        [InlineData(0, "+00")]
        [InlineData(63.2, "+63")]
        [InlineData(-81.4, "-81")]
        [InlineData(-7, "-07")]
        [InlineData(90, "+90")]
        [InlineData(-90, "-90")]
        [InlineData(-0.4, "+00")]       // rounds to zero: no minus sign
        public void FormatPath_HasASignAndTwoDigits(double degrees, string expected)
        {
            Assert.Equal(expected, StarNavigator.FormatPath(degrees));
        }

        // ---- text on a neighbour card ----

        [Fact]
        public void LocalStar_DistanceText_HasTwoDecimalsAndUnit()
        {
            var local = new LocalStar { Star = new Star { Name = "Ran" }, DistanceLightYears = 1.9234 };

            Assert.Equal("1.92 ly", local.DistanceText);
        }

        [Fact]
        public void LocalStar_DirectionText_ShowsBearingAndPath()
        {
            var local = new LocalStar { Star = new Star { Name = "Ran" }, Bearing = 296.3, Path = -81.4 };

            Assert.Equal("BRG: 296° | PTH: -81°", local.DirectionText);
        }

        [Fact]
        public void LocalStar_DirectionText_PadsSmallNumbers()
        {
            var local = new LocalStar { Star = new Star { Name = "Tabit" }, Bearing = 8, Path = 63 };

            Assert.Equal("BRG: 008° | PTH: +63°", local.DirectionText);
        }
    }
}
