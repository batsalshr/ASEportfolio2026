using System;
using System.IO;
using System.Collections.Generic;
using System.Globalization;

namespace _3DstarMap
{
    /// <summary>
    /// Represents a collection of stars loaded from an interstellar mapping dataset.
    /// </summary>
    public class StarCollection
    {
        private const int ExpectedColumns = 37;

        private Dictionary<int, List<int>> _systemLookup = new Dictionary<int, List<int>>();
        public List<Star> Stars { get; set; } = new List<Star>();

        // Constellations mapped to their full Latin Genitives to resolve naming grammars accurately
        private readonly Dictionary<string, string> ConstellationNames = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "And", "Andromedae" }, { "Ant", "Antliae" }, { "Aps", "Apodis" }, { "Aqr", "Aquarii" },
            { "Aql", "Aquilae" }, { "Ara", "Arae" }, { "Ari", "Arietis" }, { "Aur", "Aurigae" },
            { "Boo", "Bootis" }, { "Cae", "Caeli" }, { "Cam", "Camelopardalis" }, { "Cnc", "Cancri" },
            { "CVn", "Canum Venaticorum" }, { "CMa", "Canis Majoris" }, { "CMi", "Canis Minoris" }, { "Cap", "Capricorni" },
            { "Car", "Carinae" }, { "Cas", "Cassiopeiae" }, { "Cen", "Centauri" }, { "Cep", "Cephei" },
            { "Cet", "Ceti" }, { "Cha", "Chamaeleontis" }, { "Cir", "Circini" }, { "Col", "Columbae" },
            { "Com", "Comae Berenices" }, { "CrA", "Coronae Australis" }, { "CrB", "Coronae Borealis" }, { "Crv", "Corvi" },
            { "Crt", "Crateris" }, { "Cru", "Crucis" }, { "Cyg", "Cygni" }, { "Del", "Delphini" },
            { "Dor", "Doradus" }, { "Dra", "Draconis" }, { "Equ", "Equulei" }, { "Eri", "Eridani" },
            { "For", "Fornacis" }, { "Gem", "Geminorum" }, { "Gru", "Gruis" }, { "Her", "Herculis" },
            { "Hor", "Horologii" }, { "Hya", "Hydrae" }, { "Hyi", "Hydri" }, { "Ind", "Indi" },
            { "Lac", "Lacertae" }, { "Leo", "Leonis" }, { "LMi", "Leonis Minoris" }, { "Lep", "Leporis" },
            { "Lib", "Librae" }, { "Lup", "Lupi" }, { "Lyn", "Lyncis" }, { "Lyr", "Lyrae" },
            { "Men", "Mensae" }, { "Mic", "Microscopii" }, { "Mon", "Monocerotis" }, { "Mus", "Muscae" },
            { "Nor", "Normae" }, { "Oct", "Octantis" }, { "Oph", "Ophiuchi" }, { "Ori", "Orionis" },
            { "Pav", "Pavonis" }, { "Peg", "Pegasi" }, { "Per", "Persei" }, { "Phe", "Phoenicis" },
            { "Pic", "Pictoris" }, { "Psc", "Piscium" }, { "PsA", "Piscis Austrini" }, { "Pup", "Puppis" },
            { "Pyx", "Pyxidis" }, { "Ret", "Reticuli" }, { "Sge", "Sagittae" }, { "Sgr", "Sagittarii" },
            { "Sco", "Scorpii" }, { "Scl", "Sculptoris" }, { "Sct", "Scuti" }, { "Ser", "Serpentis" },
            { "Sex", "Sextantis" }, { "Tau", "Tauri" }, { "Tel", "Telescopii" }, { "Tri", "Trianguli" },
            { "TrA", "Trianguli Australis" }, { "Tuc", "Tucanae" }, { "UMa", "Ursae Majoris" }, { "UMi", "Ursae Minoris" },
            { "Vel", "Velorum" }, { "Vir", "Virginis" }, { "Vol", "Volantis" }, { "Vul", "Vulpeculae" }
        };

        private readonly Dictionary<string, string> GreekLetters = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "Alp", "Alpha" },  { "Bet", "Beta" },    { "Gam", "Gamma" },
            { "Del", "Delta" },  { "Eps", "Epsilon" }, { "Zet", "Zeta" },
            { "Eta", "Eta" },    { "The", "Theta" },   { "Iot", "Iota" },
            { "Kap", "Kappa" },  { "Lam", "Lambda" },  { "Mu",  "Mu" },
            { "Nu",  "Nu" },     { "Xi",  "Xi" },      { "Omi", "Omicron" },
            { "Pi",  "Pi" },     { "Rho", "Rho" },     { "Sig", "Sigma" },
            { "Tau", "Tau" },    { "Ups", "Upsilon" }, { "Phi", "Phi" },
            { "Chi", "Chi" },    { "Psi", "Psi" },     { "Ome", "Omega" }
        };

        public StarCollection(string filePath)
        {
            LoadFromCsv(filePath);
        }

        /// <summary>
        /// Loads stars from a HYG-format CSV file, replacing any previously loaded data.
        /// </summary>
        public void LoadFromCsv(string filePath)
        {
            Stars.Clear();
            _systemLookup.Clear();

            if (!File.Exists(filePath)) return;

            // FIRST PASS: parse every row and build the system lookup.
            // The header row is skipped automatically because its id is not an integer.
            foreach (string line in File.ReadLines(filePath))
            {
                Star? star = ParseStar(line.Split(','));
                if (star == null) continue;

                if (!_systemLookup.TryGetValue(star.PrimaryComponent, out List<int>? members))
                {
                    members = new List<int>();
                    _systemLookup[star.PrimaryComponent] = members;
                }
                members.Add(star.Id);

                Stars.Add(star);
            }

            // SECOND PASS: the lookup is now complete, so resolve companions.
            foreach (Star star in Stars)
            {
                star.CompanionStars = GetSystemStarIds(star);
                star.HasCompanions = star.CompanionStars != null && star.CompanionStars.Length > 0;
            }
        }

        /// <summary>
        /// Converts one CSV row into a Star, or returns null if the row is a header or malformed.
        /// </summary>
        private Star? ParseStar(string[] values)
        {
            if (values.Length < ExpectedColumns || !int.TryParse(values[0], out int id))
            {
                return null;
            }

            Star star = new Star
            {
                Id = id,
                Name = Field(values, 6),
                Distance = ParseDouble(values[9]),
                X = ParseDouble(values[17]),
                Y = ParseDouble(values[18]),
                Z = ParseDouble(values[19]),
                Magnitude = ParseDouble(values[13]),
                AbsoluteMagnitude = ParseDouble(values[14]),
                SpectralType = Field(values, 15),
                ColourIndex = ParseDouble(values[16]),
                Luminosity = ParseDouble(values[33]),
                PrimaryComponent = int.TryParse(values[31], out int primary) ? primary : id,
                BaseSystemId = Field(values, 32),
                Hip = int.TryParse(values[1], out int hip) ? hip : 0,
                Hd = int.TryParse(values[2], out int hd) ? hd : 0,
                Gliese = Field(values, 4),
                Bayer = Field(values, 27),
                Flam = Field(values, 28),
                Constellation = Field(values, 29)
            };

            // Name must be resolved while Constellation still holds the 3-letter code.
            if (string.IsNullOrWhiteSpace(star.Name))
            {
                star.Name = ResolveMissingStarName(star);
            }

            star.Constellation = ConstellationNames.GetValueOrDefault(star.Constellation, "Unknown Constellation");
            return star;
        }

        private static string Field(string[] values, int index)
        {
            return values[index].Trim().Trim('"');
        }

        private static double ParseDouble(string text)
        {
            return double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double result) ? result : 0.0;
        }

        /// <summary>
        /// Builds a readable name from catalogue designations. Expects star.Constellation to be the 3-letter code.
        /// </summary>
        private string ResolveMissingStarName(Star star)
        {
            bool hasConstellation = !string.IsNullOrWhiteSpace(star.Constellation);
            string baseConstellation = ConstellationNames.TryGetValue(star.Constellation, out var genitive)
                ? genitive
                : star.Constellation;

            // 1. Check Bayer Designation (e.g. "Tau Ceti" or "Alpha 1 Centauri")
            if (!string.IsNullOrWhiteSpace(star.Bayer) && hasConstellation)
            {
                string[] bayerParts = star.Bayer.Split('-');
                string rootGreek = bayerParts[0];

                string readableGreek = GreekLetters.TryGetValue(rootGreek, out var fullGreek)
                    ? fullGreek
                    : rootGreek;

                if (bayerParts.Length > 1)
                {
                    return $"{readableGreek} {bayerParts[1]} {baseConstellation}";
                }
                return $"{readableGreek} {baseConstellation}";
            }

            // 2. Check Flamsteed Designation (e.g. "52 Ceti")
            if (!string.IsNullOrWhiteSpace(star.Flam) && hasConstellation)
            {
                return $"{star.Flam} {baseConstellation}";
            }

            // 3. Check Gliese Designation (e.g. "Gl 65A")
            if (!string.IsNullOrWhiteSpace(star.Gliese))
            {
                return star.Gliese;
            }

            // 4. Catalog fallback deep index strings
            if (star.Hd > 0) return $"HD {star.Hd}";
            if (star.Hip > 0) return $"HIP {star.Hip}";

            // 5. Ultimate fallback if completely anonymous
            return $"HYG {star.Id}";
        }

        /// <summary>
        /// Return array of IDs of any companions stars to the current star, null if none.
        /// </summary>
        /// <param name="star">star.cs</param>
        /// <returns>int array of companion star ids</returns>
        public int[]? GetSystemStarIds(Star? star)
        {
            // 1. If the input star is null, return null immediately
            if (star == null)
            {
                return null;
            }

            // 2. Check if our high-speed dictionary contains this system's PrimaryComponent
            if (_systemLookup.TryGetValue(star.PrimaryComponent, out List<int>? allSystemIds))
            {
                // 3. If the system only has 1 star, it's a single star. 
                // Per your requirement, we return null because there are "none" (no companions).
                if (allSystemIds.Count <= 1)
                {
                    return null;
                }

                List<int> companionIds = new List<int>();

                // 4. Loop ONLY through the stars inside this specific system
                foreach (int id in allSystemIds)
                {
                    // 5. If the ID belongs to a companion and is not the star itself, add it
                    if (id != star.Id)
                    {
                        companionIds.Add(id);
                    }
                }
                // 6. Return the array of companion IDs
                return companionIds.ToArray();
            }

            // 7. Fallback safety if the ID wasn't found in the dictionary index
            return null;
        }

        public List<Star> GetStars()
        {
            return this.Stars;
        }
    }
}