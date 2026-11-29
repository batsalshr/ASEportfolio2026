using _3DstarMap;

namespace _3DstarChart
{
    /// <summary>
    /// Decides which stars are drawn. Many HYG stars only have a catalogue designation
    /// (for example "HIP 13218" or "HD 4628") instead of a proper name; these can be hidden.
    /// </summary>
    public static class StarFilter
    {
        private static readonly string[] CataloguePrefixes = { "HIP ", "HD ", "HR ", "HYG ", "GJ ", "Gl ", "Gliese " };

        /// <summary>
        /// True when the name is a bare catalogue designation rather than a proper or Bayer/Flamsteed name.
        /// </summary>
        public static bool IsCatalogueName(string? name)
        {
            if (string.IsNullOrWhiteSpace(name)) return true;

            foreach (string prefix in CataloguePrefixes)
            {
                if (name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)) return true;
            }
            return false;
        }

        /// <summary>
        /// Returns the stars to draw. Sol (id 0) is always kept.
        /// </summary>
        /// <param name="stars">All loaded stars.</param>
        /// <param name="hideCatalogueStars">When true, stars known only by a catalogue number are removed.</param>
        public static List<Star> Apply(IEnumerable<Star> stars, bool hideCatalogueStars)
        {
            return stars
                .Where(star => star.Id == 0 || !hideCatalogueStars || !IsCatalogueName(star.Name))
                .ToList();
        }
    }
}
