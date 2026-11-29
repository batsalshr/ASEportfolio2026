    using System.Collections.Generic;
    using System.Linq;

    namespace _3DstarChart
    {
        public class LocalStar
        {
            public Star Star { get; set; }
            public double DistanceLightYears { get; set; }
            public double Bearing { get; set; }
            public double Path { get; set; }

            public string DisplayText => $"{Star.Name}  {DistanceLightYears:F1} ly  BRG {Bearing:F1}  PTH {Path:F1}";
        }

        public static class LocalStarFinder
        {
            public static List<LocalStar> GetNearest(List<Star> stars, Star from, int count)
            {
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
    