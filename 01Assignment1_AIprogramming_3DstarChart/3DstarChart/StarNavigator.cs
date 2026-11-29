using _3DstarMap;

namespace _3DstarChart
{
    /// <summary>
    /// Navigation maths between two stars. Star coordinates are in parsecs with the Sun at the origin.
    /// </summary>
    public static class StarNavigator
    {
        private const double ParsecToLightYear = 3.26156;

        /// <summary>
        /// Straight-line distance between two stars in light years.
        /// </summary>
        public static double DistanceInLightYears(Star from, Star to)
        {
            double dx = to.X - from.X;
            double dy = to.Y - from.Y;
            double dz = to.Z - from.Z;
            double distance = Math.Sqrt(dx * dx + dy * dy + dz * dz);
            return distance * ParsecToLightYear;
        }

        /// <summary>
        /// Bearing in the x-y plane, measured from the +X axis towards the +Y axis, in degrees from 0 (inclusive) to 360 (exclusive).
        /// Returns 0 if the stars are at the same position.
        /// </summary>
        public static double BearingDegrees(Star from, Star to)
        {
            double dx = to.X - from.X;
            double dy = to.Y - from.Y;
            double angle = Math.Atan2(dy, dx) * (180.0 / Math.PI);
            if (angle < 0) angle += 360;

            // A tiny negative angle plus 360 rounds to exactly 360, which is the same direction as 0.
            return angle >= 360 ? 0 : angle;
        }

        /// <summary>
        /// Path angle above (positive) or below (negative) the x-y plane, in degrees from -90 to +90.
        /// Returns 0 if the stars are at the same position.
        /// </summary>
        public static double PathDegrees(Star from, Star to)
        {
            double dx = to.X - from.X;
            double dy = to.Y - from.Y;
            double dz = to.Z - from.Z;
            double horizontal = Math.Sqrt(dx * dx + dy * dy);
            return Math.Atan2(dz, horizontal) * (180.0 / Math.PI);
        }
    }
}
