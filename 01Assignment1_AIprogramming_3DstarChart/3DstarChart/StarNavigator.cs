using _3DstarMap;
using System.Globalization;
using System.Windows.Media.Media3D;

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
            return BearingDegrees(new Vector3D(to.X - from.X, to.Y - from.Y, to.Z - from.Z));
        }

        /// <summary>
        /// Path angle above (positive) or below (negative) the x-y plane, in degrees from -90 to +90.
        /// Returns 0 if the stars are at the same position.
        /// </summary>
        public static double PathDegrees(Star from, Star to)
        {
            return PathDegrees(new Vector3D(to.X - from.X, to.Y - from.Y, to.Z - from.Z));
        }

        /// <summary>
        /// Bearing of a direction vector: the angle in the x-y plane from the +X axis towards the +Y axis, from 0 (inclusive) to 360 (exclusive).
        /// </summary>
        public static double BearingDegrees(Vector3D direction)
        {
            double angle = Math.Atan2(direction.Y, direction.X) * (180.0 / Math.PI);
            if (angle < 0) angle += 360;

            // A tiny negative angle plus 360 rounds to exactly 360, which is the same direction as 0.
            return angle >= 360 ? 0 : angle;
        }

        /// <summary>
        /// Path angle of a direction vector above (positive) or below (negative) the x-y plane, from -90 to +90.
        /// </summary>
        public static double PathDegrees(Vector3D direction)
        {
            double horizontal = Math.Sqrt(direction.X * direction.X + direction.Y * direction.Y);
            return Math.Atan2(direction.Z, horizontal) * (180.0 / Math.PI);
        }

        /// <summary>
        /// Bearing as three digits for a display, for example "090". 359.6 degrees rounds to "000".
        /// </summary>
        public static string FormatBearing(double bearingDegrees)
        {
            int rounded = (int)Math.Round(bearingDegrees, MidpointRounding.AwayFromZero) % 360;
            return rounded.ToString("000", CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Path as a signed two digit number for a display, for example "+63", "-07" or "+00".
        /// </summary>
        public static string FormatPath(double pathDegrees)
        {
            int rounded = (int)Math.Round(pathDegrees, MidpointRounding.AwayFromZero);
            return rounded.ToString("+00;-00;+00", CultureInfo.InvariantCulture);
        }
    }
}
