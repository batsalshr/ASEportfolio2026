using _3DstarMap;

namespace _3DstarChart.Tests
{
    public class StarFilterTests
    {
        [Theory]
        [InlineData("HIP 13218", true)]
        [InlineData("HD 4628", true)]
        [InlineData("hr 123", true)]
        [InlineData("Gl 551", true)]
        [InlineData("HYG 99", true)]
        [InlineData("", true)]
        [InlineData("Sirius", false)]
        [InlineData("Tau Ceti", false)]
        [InlineData("Ross 614", false)]
        [InlineData("61 Cygni", false)]
        public void IsCatalogueName_RecognisesCatalogueDesignations(string name, bool expected)
        {
            Assert.Equal(expected, StarFilter.IsCatalogueName(name));
        }

        [Fact]
        public void IsCatalogueName_NullCountsAsCatalogue()
        {
            Assert.True(StarFilter.IsCatalogueName(null));
        }

        private static List<Star> Sample()
        {
            return new List<Star>
            {
                new Star { Id = 0, Name = "HIP 0" },     // Sol is always kept
                new Star { Id = 1, Name = "Sirius" },
                new Star { Id = 2, Name = "HIP 13218" },
                new Star { Id = 3, Name = "HD 4628" }
            };
        }

        [Fact]
        public void Apply_WithFilterOff_KeepsEverything()
        {
            Assert.Equal(4, StarFilter.Apply(Sample(), hideCatalogueStars: false).Count);
        }

        [Fact]
        public void Apply_WithFilterOn_RemovesCatalogueStarsButKeepsSol()
        {
            var kept = StarFilter.Apply(Sample(), hideCatalogueStars: true);

            Assert.Equal(new[] { 0, 1 }, kept.Select(s => s.Id));
        }
    }
}
