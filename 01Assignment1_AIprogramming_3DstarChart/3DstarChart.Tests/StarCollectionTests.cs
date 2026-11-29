using _3DstarMap;

namespace _3DstarChart.Tests
{
    public class StarCollectionTests
    {
        private const string Header = "id,hip,hd,hr,gl,bf,proper,ra,dec,dist,pmra,pmdec,rv,mag,absmag,spect,ci,x,y,z,vx,vy,vz,rarad,decrad,pmrarad,pmdecrad,bayer,flam,con,comp,comp_primary,base,lum,var,var_min,var_max";

        /// <summary>Builds one 37-column CSV row with only the columns the program uses filled in.</summary>
        private static string Row(string id, string proper = "", string dist = "1", string mag = "2", string spect = "G2V",
                                  string x = "1", string y = "2", string z = "3", string bayer = "", string con = "", string compPrimary = "")
        {
            string[] c = new string[37];
            Array.Fill(c, "");
            c[0] = id; c[6] = proper; c[9] = dist; c[13] = mag; c[15] = spect;
            c[17] = x; c[18] = y; c[19] = z; c[27] = bayer; c[29] = con; c[31] = compPrimary;
            return string.Join(",", c);
        }

        private static string WriteCsv(params string[] lines)
        {
            string path = Path.GetTempFileName();
            File.WriteAllLines(path, lines);
            return path;
        }

        private static StarCollection LoadRealFile()
        {
            return new StarCollection(Path.Combine(AppContext.BaseDirectory, "starchart.csv"));
        }

        [Fact]
        public void RealFile_Loads499Stars()
        {
            Assert.Equal(499, LoadRealFile().GetStars().Count);
        }

        [Fact]
        public void RealFile_SolIsFirstAtTheOrigin()
        {
            Star first = LoadRealFile().GetStars()[0];

            Assert.Equal(0, first.Id);
            Assert.Equal("Sol", first.Name);
            Assert.Equal(0.0, first.X, 3);   // HYG stores Sol at x = 0.000005 pc
            Assert.Equal(0.0, first.Y, 3);
            Assert.Equal(0.0, first.Z, 3);
        }

        [Fact]
        public void RealFile_EveryStarHasANameAndAConstellation()
        {
            Assert.All(LoadRealFile().GetStars(), s =>
            {
                Assert.False(string.IsNullOrWhiteSpace(s.Name));
                Assert.False(string.IsNullOrWhiteSpace(s.Constellation));
            });
        }

        [Fact]
        public void HeaderRowIsSkipped()
        {
            string path = WriteCsv(Header, Row("5", "Alpha"));

            Assert.Single(new StarCollection(path).GetStars());
        }

        [Fact]
        public void ColumnsAreMappedToTheRightProperties()
        {
            string path = WriteCsv(Header, Row("7", "Test Star", dist: "4.5", mag: "-1.25", spect: "K1V", x: "10.5", y: "-20", z: "30"));

            Star star = new StarCollection(path).GetStars()[0];

            Assert.Equal(7, star.Id);
            Assert.Equal("Test Star", star.Name);
            Assert.Equal(4.5, star.Distance);
            Assert.Equal(-1.25, star.Magnitude);
            Assert.Equal("K1V", star.SpectralType);
            Assert.Equal(10.5, star.X);
            Assert.Equal(-20.0, star.Y);
            Assert.Equal(30.0, star.Z);
        }

        [Fact]
        public void ShortRowsAreIgnored()
        {
            string path = WriteCsv(Header, "1,2,3", Row("9", "Good"));

            var collection = new StarCollection(path);

            Assert.Single(collection.GetStars());
            Assert.Equal("Good", collection.GetStars()[0].Name);
        }

        [Fact]
        public void BadNumbersBecomeZeroInsteadOfCrashing()
        {
            string path = WriteCsv(Header, Row("3", "Odd", dist: "abc", x: ""));

            Star star = new StarCollection(path).GetStars()[0];

            Assert.Equal(0.0, star.Distance);
            Assert.Equal(0.0, star.X);
        }

        [Fact]
        public void MissingFileGivesAnEmptyCollection()
        {
            var collection = new StarCollection(Path.Combine(Path.GetTempPath(), "does-not-exist.csv"));

            Assert.Empty(collection.GetStars());
        }

        [Fact]
        public void LoadingTwiceDoesNotDuplicateStars()
        {
            string path = WriteCsv(Header, Row("1", "A"), Row("2", "B"));
            var collection = new StarCollection(path);

            collection.LoadFromCsv(path);

            Assert.Equal(2, collection.GetStars().Count);
        }

        [Fact]
        public void UnnamedStarGetsBayerNameWithFullConstellation()
        {
            // Regression: the name used to come out as "Tau Unknown Constellation".
            string path = WriteCsv(Header, Row("4", proper: "", bayer: "Tau", con: "Cet"));

            Star star = new StarCollection(path).GetStars()[0];

            Assert.Equal("Tau Ceti", star.Name);
            Assert.Equal("Ceti", star.Constellation);
        }

        [Fact]
        public void UnnamedStarWithNoDesignationFallsBackToHygId()
        {
            string path = WriteCsv(Header, Row("42"));

            Assert.Equal("HYG 42", new StarCollection(path).GetStars()[0].Name);
        }

        [Fact]
        public void UnknownConstellationCodeIsReported()
        {
            string path = WriteCsv(Header, Row("8", "Mystery", con: "Zzz"));

            Assert.Equal("Unknown Constellation", new StarCollection(path).GetStars()[0].Constellation);
        }

        [Fact]
        public void StarsSharingAPrimaryAreCompanions()
        {
            string path = WriteCsv(Header,
                Row("10", "Primary", compPrimary: "10"),
                Row("11", "Partner", compPrimary: "10"),
                Row("12", "Loner", compPrimary: "12"));

            var stars = new StarCollection(path).GetStars();

            Assert.True(stars[0].HasCompanions);
            Assert.Equal(new[] { 11 }, stars[0].CompanionStars);
            Assert.True(stars[1].HasCompanions);
            Assert.Equal(new[] { 10 }, stars[1].CompanionStars);
            Assert.False(stars[2].HasCompanions);
            Assert.Null(stars[2].CompanionStars);
        }
    }
}
