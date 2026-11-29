using _3DstarMap;

namespace _3DstarChart.Tests
{
    public class LocalStarFinderTests
    {
        private static Star MakeStar(int id, string name, double x, double y, double z)
        {
            return new Star { Id = id, Name = name, X = x, Y = y, Z = z };
        }

        private static List<Star> Sample()
        {
            return new List<Star>
            {
                MakeStar(0, "Sol", 0, 0, 0),
                MakeStar(1, "Far", 10, 0, 0),
                MakeStar(2, "Near", 1, 0, 0),
                MakeStar(3, "Middle", 0, 3, 0),
                MakeStar(4, "Above", 0, 0, 2)
            };
        }

        [Fact]
        public void GetNearest_LeavesOutTheStarItself()
        {
            var stars = Sample();

            var result = LocalStarFinder.GetNearest(stars, stars[0], 10);

            Assert.DoesNotContain(result, r => r.Star.Id == 0);
            Assert.Equal(4, result.Count);
        }

        [Fact]
        public void GetNearest_OrdersByDistanceClosestFirst()
        {
            var stars = Sample();

            var result = LocalStarFinder.GetNearest(stars, stars[0], 10);

            Assert.Equal(new[] { "Near", "Above", "Middle", "Far" }, result.Select(r => r.Star.Name));
        }

        [Fact]
        public void GetNearest_TakesOnlyTheRequestedNumber()
        {
            var stars = Sample();

            var result = LocalStarFinder.GetNearest(stars, stars[0], 2);

            Assert.Equal(new[] { "Near", "Above" }, result.Select(r => r.Star.Name));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-3)]
        public void GetNearest_WithNoCount_ReturnsAnEmptyList(int count)
        {
            var stars = Sample();

            Assert.Empty(LocalStarFinder.GetNearest(stars, stars[0], count));
        }

        [Fact]
        public void GetNearest_FillsInDistanceBearingAndPathFromStarNavigator()
        {
            var stars = Sample();

            var above = LocalStarFinder.GetNearest(stars, stars[0], 10).Single(r => r.Star.Name == "Above");

            Assert.Equal(2 * 3.26156, above.DistanceLightYears, 6);
            Assert.Equal(90, above.Path, 6);

            var middle = LocalStarFinder.GetNearest(stars, stars[0], 10).Single(r => r.Star.Name == "Middle");
            Assert.Equal(90, middle.Bearing, 6);
        }

        [Fact]
        public void GetNearest_MeasuresFromTheGivenStarNotTheSun()
        {
            var stars = Sample();

            var result = LocalStarFinder.GetNearest(stars, stars[1], 1);   // from "Far" at x = 10

            Assert.Equal("Near", result[0].Star.Name);   // 9 pc away; Sol is 10 pc away
        }

        [Fact]
        public void DisplayText_ShowsNameThenDistanceBearingAndPathToOneDecimalPlace()
        {
            var local = new LocalStar
            {
                Star = MakeStar(5, "Sirius", 0, 0, 0),
                DistanceLightYears = 8.5865,
                Bearing = 120.54,
                Path = -30.26
            };

            Assert.Equal("Sirius  8.6 ly  BRG 120.5  PTH -30.3", local.DisplayText);
        }
    }
}
