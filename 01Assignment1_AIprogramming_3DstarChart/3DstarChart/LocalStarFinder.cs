using _3DstarMap;
using System.Globalization;

namespace _3DstarChart
{
    /// <summary>
    /// A star seen from another star: how far away it is and which way to fly to reach it.
    /// </summary>
    public class LocalStar
    {
        public required Star Star { get; init; }

        /// <summary>Straight-line distance in light years.</summary>
        public double DistanceLightYears { get; init; }

        /// <summary>Bearing in degrees (0 to 360) in the x-y plane.</summary>
        public double Bearing { get; init; }

        /// <summary>Path angle in degrees (-90 to +90) above or below the x-y plane.</summary>
        public double Path { get; init; }

        /// <summary>Text for a list row, for example "Sirius  8.6 ly  BRG 120.5  PTH -30.2".</summary>
        public string DisplayText =>
            string.Create(CultureInfo.InvariantCulture,
                $"{Star.Name}  {DistanceLightYears:F1} ly  BRG {Bearing:F1}  PTH {Path:F1}");

        /// <summary>Distance for a card, for example "1.92 ly".</summary>
        public string DistanceText => string.Create(CultureInfo.InvariantCulture, $"{DistanceLightYears:F2} ly");

        /// <summary>Direction for a card, for example "BRG: 296° | PTH: -81°".</summary>
        public string DirectionText => $"BRG: {StarNavigator.FormatBearing(Bearing)}° | PTH: {StarNavigator.FormatPath(Path)}°";
    }

    /// <summary>
    /// Finds the stars nearest to a given star.
    /// </summary>
    public static class LocalStarFinder
    {
        /// <summary>
        /// Returns the <paramref name="count"/> stars nearest to <paramref name="from"/>, closest first.
        /// The star itself is left out.
        /// </summary>
        public static List<LocalStar> GetNearest(List<Star> stars, Star from, int count)
        {
            if (count <= 0) return new List<LocalStar>();

            return stars
                .Where(s => s.Id != from.Id)
                .Select(s => new LocalStar
                {
                    Star = s,
                    DistanceLightYears = StarNavigator.DistanceInLightYears(from, s),
                    Bearing = StarNavigator.BearingDegrees(from, s),
                    Path = StarNavigator.PathDegrees(from, s)
                })
                .OrderBy(ls => ls.DistanceLightYears)
                .Take(count)
                .ToList();
        }
    }
}
