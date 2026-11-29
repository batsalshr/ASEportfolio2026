using _3DstarMap;
using System.Windows.Media.Media3D;

namespace _3DstarChart
{
    /// <summary>
    /// One constellation: its bright stars and the lines that join them.
    /// </summary>
    /// <param name="Name">Constellation name, as stored on the stars (for example "Orionis").</param>
    /// <param name="Stars">The bright stars of the constellation.</param>
    /// <param name="Links">Pairs of stars joined by a line.</param>
    /// <param name="Centre">Average position of the stars, used to place the name label.</param>
    public record ConstellationFigure(string Name, IReadOnlyList<Star> Stars, IReadOnlyList<(Star From, Star To)> Links, Point3D Centre);

    /// <summary>
    /// Builds constellation figures from the stars' <c>con</c> (constellation) column.
    /// The HYG data says which constellation each star belongs to but not how the traditional stick figures connect them,
    /// so the stars of each constellation are joined by a minimum spanning tree: the shortest set of lines, measured in space,
    /// that links every star. Stars that look close together in the sky are often tens of parsecs apart, so links longer than
    /// a limit are dropped: a 3D map cannot reproduce the sky pattern, only the groups of stars that really are near each other.
    /// </summary>
    public static class ConstellationLines
    {
        /// <summary>Only stars at least this bright (apparent magnitude, lower is brighter) are used.</summary>
        public const double DefaultMaxMagnitude = 4.0;

        /// <summary>Links longer than this many parsecs are dropped.</summary>
        public const double DefaultMaxLinkLength = 25.0;

        private const string UnknownConstellation = "Unknown Constellation";

        /// <summary>
        /// Builds a figure for every constellation that ends up with at least one link. Sol is never included.
        /// </summary>
        /// <param name="stars">All loaded stars.</param>
        /// <param name="maxMagnitude">Stars fainter than this are ignored.</param>
        /// <param name="maxLinkLength">Links longer than this many parsecs are dropped.</param>
        /// <returns>The figures, ordered by constellation name.</returns>
        public static List<ConstellationFigure> Build(IEnumerable<Star> stars,
                                                      double maxMagnitude = DefaultMaxMagnitude,
                                                      double maxLinkLength = DefaultMaxLinkLength)
        {
            var figures = new List<ConstellationFigure>();

            var groups = stars
                .Where(s => s.Id != 0
                            && s.Magnitude <= maxMagnitude
                            && !string.IsNullOrWhiteSpace(s.Constellation)
                            && s.Constellation != UnknownConstellation)
                .GroupBy(s => s.Constellation)
                .OrderBy(g => g.Key, StringComparer.Ordinal);

            foreach (var group in groups)
            {
                // Brightest first, so the tree always grows from the same star.
                List<Star> members = group.OrderBy(s => s.Magnitude).ThenBy(s => s.Id).ToList();
                if (members.Count < 2) continue;

                List<(Star From, Star To)> links = JoinWithShortestLinks(members)
                    .Where(link => DistanceBetween(link.From, link.To) <= maxLinkLength)
                    .ToList();
                if (links.Count == 0) continue;

                figures.Add(new ConstellationFigure(group.Key, members, links, Average(members)));
            }

            return figures;
        }

        /// <summary>
        /// Straight-line distance between two stars in parsecs.
        /// </summary>
        public static double DistanceBetween(Star a, Star b)
        {
            double dx = a.X - b.X;
            double dy = a.Y - b.Y;
            double dz = a.Z - b.Z;
            return Math.Sqrt(dx * dx + dy * dy + dz * dz);
        }

        /// <summary>
        /// Prim's algorithm: start with the first star, then repeatedly add the star closest to any star already in the tree.
        /// </summary>
        private static List<(Star From, Star To)> JoinWithShortestLinks(List<Star> members)
        {
            var links = new List<(Star From, Star To)>();
            var inTree = new List<Star> { members[0] };
            var remaining = new List<Star>(members.Skip(1));

            while (remaining.Count > 0)
            {
                Star? bestFrom = null;
                Star? bestTo = null;
                double bestDistance = double.MaxValue;

                foreach (Star from in inTree)
                {
                    foreach (Star to in remaining)
                    {
                        double distance = DistanceBetween(from, to);
                        if (distance < bestDistance)
                        {
                            bestDistance = distance;
                            bestFrom = from;
                            bestTo = to;
                        }
                    }
                }

                links.Add((bestFrom!, bestTo!));
                inTree.Add(bestTo!);
                remaining.Remove(bestTo!);
            }

            return links;
        }

        private static Point3D Average(List<Star> members)
        {
            return new Point3D(members.Average(s => s.X), members.Average(s => s.Y), members.Average(s => s.Z));
        }
    }
}
