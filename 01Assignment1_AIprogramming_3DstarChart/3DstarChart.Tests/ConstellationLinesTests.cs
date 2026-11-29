using _3DstarMap;

namespace _3DstarChart.Tests
{
    public class ConstellationLinesTests
    {
        private static Star MakeStar(int id, string constellation, double magnitude, double x, double y, double z)
        {
            return new Star { Id = id, Name = $"Star {id}", Constellation = constellation, Magnitude = magnitude, X = x, Y = y, Z = z };
        }

        /// <summary>A star 10 parsecs from the Sun, in the x-y plane, at the given angle round from +X.</summary>
        private static Star OnArc(int id, string constellation, double magnitude, double degrees)
        {
            double radians = degrees * Math.PI / 180.0;
            return MakeStar(id, constellation, magnitude, 10 * Math.Cos(radians), 10 * Math.Sin(radians), 0);
        }

        // ---- DistanceBetween ----

        [Fact]
        public void DistanceBetween_UsesAllThreeAxes()
        {
            // 3-4-12 triangle: 13 parsecs
            Assert.Equal(13, ConstellationLines.DistanceBetween(MakeStar(1, "A", 1, 0, 0, 0), MakeStar(2, "A", 1, 3, 4, 12)), 9);
        }

        [Fact]
        public void DistanceBetween_IsTheSameBothWays()
        {
            Star a = MakeStar(1, "A", 1, 1, 2, 3);
            Star b = MakeStar(2, "A", 1, -4, 0.5, 7);

            Assert.Equal(ConstellationLines.DistanceBetween(a, b), ConstellationLines.DistanceBetween(b, a), 9);
        }

        [Fact]
        public void DistanceBetween_TheSamePlaceIsZero()
        {
            Star a = MakeStar(1, "A", 1, 5, 5, 5);

            Assert.Equal(0, ConstellationLines.DistanceBetween(a, a));
        }

        // ---- which stars are used ----

        [Fact]
        public void Build_GroupsStarsByConstellation()
        {
            var stars = new List<Star>
            {
                OnArc(1, "Orionis", 1, 0), OnArc(2, "Orionis", 2, 10),
                OnArc(3, "Leonis", 1, 90), OnArc(4, "Leonis", 2, 100)
            };

            var figures = ConstellationLines.Build(stars);

            Assert.Equal(new[] { "Leonis", "Orionis" }, figures.Select(f => f.Name));
        }

        [Fact]
        public void Build_IgnoresSol()
        {
            var stars = new List<Star>
            {
                MakeStar(0, "Orionis", -26.7, 0, 0, 0),     // Sol is very bright but must never be in a figure
                OnArc(1, "Orionis", 1, 0), OnArc(2, "Orionis", 2, 10)
            };

            var figure = ConstellationLines.Build(stars).Single();

            Assert.DoesNotContain(figure.Stars, s => s.Id == 0);
        }

        [Fact]
        public void Build_IgnoresStarsFainterThanTheLimit()
        {
            var stars = new List<Star>
            {
                OnArc(1, "Orionis", 1.0, 0), OnArc(2, "Orionis", 4.0, 10),    // 4.0 is exactly the limit: kept
                OnArc(3, "Orionis", 4.1, 20)                                  // too faint
            };

            var figure = ConstellationLines.Build(stars, maxMagnitude: 4.0).Single();

            Assert.Equal(new[] { 1, 2 }, figure.Stars.Select(s => s.Id));
        }

        [Fact]
        public void Build_ALowerLimitKeepsFewerStars()
        {
            var stars = new List<Star> { OnArc(1, "A", 1, 0), OnArc(2, "A", 2, 10), OnArc(3, "A", 3, 20) };

            Assert.Equal(3, ConstellationLines.Build(stars, maxMagnitude: 3).Single().Stars.Count);
            Assert.Equal(2, ConstellationLines.Build(stars, maxMagnitude: 2).Single().Stars.Count);
            Assert.Empty(ConstellationLines.Build(stars, maxMagnitude: 1));   // one star left: no figure
        }

        [Fact]
        public void Build_ConstellationsWithOneStarGetNoFigure()
        {
            var stars = new List<Star> { OnArc(1, "Lonely", 1, 0), OnArc(2, "Pair", 1, 10), OnArc(3, "Pair", 1, 20) };

            Assert.Equal(new[] { "Pair" }, ConstellationLines.Build(stars).Select(f => f.Name));
        }

        [Theory]
        [InlineData("Unknown Constellation")]
        [InlineData("")]
        [InlineData("   ")]
        public void Build_StarsWithoutARealConstellationAreIgnored(string constellation)
        {
            var stars = new List<Star> { OnArc(1, constellation, 1, 0), OnArc(2, constellation, 1, 10) };

            Assert.Empty(ConstellationLines.Build(stars));
        }

        [Fact]
        public void Build_WithNoStarsGivesNoFigures()
        {
            Assert.Empty(ConstellationLines.Build(new List<Star>()));
        }

        // ---- the links ----

        [Fact]
        public void Build_WhenAllStarsAreCloseHasOneFewerLinkThanStars()
        {
            var stars = Enumerable.Range(1, 8).Select(i => OnArc(i, "A", i * 0.4, i * 7.0)).ToList();

            var figure = ConstellationLines.Build(stars).Single();

            Assert.Equal(8, figure.Stars.Count);
            Assert.Equal(7, figure.Links.Count);
        }

        [Fact]
        public void Build_LinksJoinEveryStarIntoOneConnectedFigure()
        {
            var random = new Random(3);
            var stars = Enumerable.Range(1, 12)
                .Select(i => MakeStar(i, "A", 1, random.NextDouble() * 20 - 10, random.NextDouble() * 20 - 10, random.NextDouble() * 20 - 10))
                .ToList();

            var figure = ConstellationLines.Build(stars).Single();

            // Walk the links from the first star: every star must be reachable.
            var reached = new HashSet<int> { figure.Stars[0].Id };
            bool grew = true;
            while (grew)
            {
                grew = false;
                foreach (var (from, to) in figure.Links)
                {
                    if (reached.Contains(from.Id) && reached.Add(to.Id)) grew = true;
                    if (reached.Contains(to.Id) && reached.Add(from.Id)) grew = true;
                }
            }
            Assert.Equal(12, reached.Count);
        }

        [Fact]
        public void Build_JoinsNeighboursAlongAnArcInsteadOfSkippingOver()
        {
            // Stars at 0, 10 and 20 degrees: the short links 0-10 and 10-20 beat the long link 0-20.
            var stars = new List<Star> { OnArc(1, "A", 1, 0), OnArc(2, "A", 2, 10), OnArc(3, "A", 3, 20) };

            var figure = ConstellationLines.Build(stars).Single();

            var pairs = figure.Links.Select(l => (Math.Min(l.From.Id, l.To.Id), Math.Max(l.From.Id, l.To.Id))).OrderBy(p => p).ToList();
            Assert.Equal(new[] { (1, 2), (2, 3) }, pairs);
        }

        [Fact]
        public void Build_PicksTheNearestStarInSpace()
        {
            // Star 2 is 2 pc from star 1; star 3 is 20 pc from star 1 but 18 pc from star 2.
            Star one = MakeStar(1, "A", 1, 0, 0, 0.5);
            Star two = MakeStar(2, "A", 2, 2, 0, 0.5);
            Star three = MakeStar(3, "A", 3, 20, 0, 0.5);

            var figure = ConstellationLines.Build(new List<Star> { one, two, three }).Single();

            var pairs = figure.Links.Select(l => (Math.Min(l.From.Id, l.To.Id), Math.Max(l.From.Id, l.To.Id))).OrderBy(p => p).ToList();
            Assert.Equal(new[] { (1, 2), (2, 3) }, pairs);
        }

        // ---- the link length limit ----

        [Fact]
        public void Build_DropsLinksLongerThanTheLimit()
        {
            // Two close pairs 100 pc apart: the pairs are linked, the 100 pc gap is not.
            var stars = new List<Star>
            {
                MakeStar(1, "A", 1, 0, 0, 0.5), MakeStar(2, "A", 2, 3, 0, 0.5),
                MakeStar(3, "A", 3, 100, 0, 0.5), MakeStar(4, "A", 4, 103, 0, 0.5)
            };

            var figure = ConstellationLines.Build(stars, maxMagnitude: 4, maxLinkLength: 25).Single();

            Assert.Equal(4, figure.Stars.Count);
            Assert.Equal(2, figure.Links.Count);
            Assert.All(figure.Links, l => Assert.True(ConstellationLines.DistanceBetween(l.From, l.To) <= 25));
        }

        [Fact]
        public void Build_ALinkExactlyAtTheLimitIsKept()
        {
            var stars = new List<Star> { MakeStar(1, "A", 1, 0, 0, 0.5), MakeStar(2, "A", 2, 25, 0, 0.5) };

            Assert.Single(ConstellationLines.Build(stars, maxLinkLength: 25).Single().Links);
        }

        [Fact]
        public void Build_ConstellationWhoseStarsAreAllFarApartGetsNoFigure()
        {
            var stars = new List<Star> { MakeStar(1, "A", 1, 0, 0, 0.5), MakeStar(2, "A", 2, 80, 0, 0.5) };

            Assert.Empty(ConstellationLines.Build(stars, maxLinkLength: 25));
        }

        [Fact]
        public void Build_ALargerLimitKeepsLongerLinks()
        {
            var stars = new List<Star> { MakeStar(1, "A", 1, 0, 0, 0.5), MakeStar(2, "A", 2, 80, 0, 0.5) };

            Assert.Single(ConstellationLines.Build(stars, maxLinkLength: 100).Single().Links);
        }

        // ---- order and label position ----

        [Fact]
        public void Build_ListsStarsBrightestFirst()
        {
            var stars = new List<Star> { OnArc(1, "A", 3, 0), OnArc(2, "A", 1, 10), OnArc(3, "A", 2, 20) };

            Assert.Equal(new[] { 2, 3, 1 }, ConstellationLines.Build(stars).Single().Stars.Select(s => s.Id));
        }

        [Fact]
        public void Build_GivesTheSameFiguresEveryTime()
        {
            var stars = Enumerable.Range(1, 10).Select(i => OnArc(i, i % 2 == 0 ? "Even" : "Odd", 1 + i * 0.1, i * 9.0)).ToList();

            var first = ConstellationLines.Build(stars);
            var second = ConstellationLines.Build(stars);

            Assert.Equal(first.Select(f => f.Name), second.Select(f => f.Name));
            Assert.Equal(
                first.SelectMany(f => f.Links).Select(l => (l.From.Id, l.To.Id)),
                second.SelectMany(f => f.Links).Select(l => (l.From.Id, l.To.Id)));
        }

        [Fact]
        public void Build_CentreIsTheAveragePositionOfTheStars()
        {
            var stars = new List<Star> { MakeStar(1, "A", 1, 0, 0, 0.5), MakeStar(2, "A", 1, 10, 20, 0.5), MakeStar(3, "A", 1, 20, 40, 0.5) };

            var centre = ConstellationLines.Build(stars, maxLinkLength: 100).Single().Centre;

            Assert.Equal(10, centre.X, 9);
            Assert.Equal(20, centre.Y, 9);
            Assert.Equal(0.5, centre.Z, 9);
        }

        // ---- the real data ----

        [Fact]
        public void RealData_GivesFiguresWithShortLinksBetweenBrightStars()
        {
            var collection = new StarCollection(Path.Combine(AppContext.BaseDirectory, "starchart.csv"));

            var figures = ConstellationLines.Build(collection.GetStars());

            Assert.InRange(figures.Count, 10, 88);   // there are only 88 constellations
            Assert.All(figures, f =>
            {
                Assert.True(f.Stars.Count >= 2);
                Assert.InRange(f.Links.Count, 1, f.Stars.Count - 1);
                Assert.All(f.Stars, s => Assert.True(s.Magnitude <= ConstellationLines.DefaultMaxMagnitude));
                Assert.All(f.Links, l => Assert.True(ConstellationLines.DistanceBetween(l.From, l.To) <= ConstellationLines.DefaultMaxLinkLength));
            });
        }

        [Fact]
        public void RealData_NoFigureContainsSol()
        {
            var collection = new StarCollection(Path.Combine(AppContext.BaseDirectory, "starchart.csv"));

            Assert.All(ConstellationLines.Build(collection.GetStars()), f => Assert.DoesNotContain(f.Stars, s => s.Id == 0));
        }
    }
}
