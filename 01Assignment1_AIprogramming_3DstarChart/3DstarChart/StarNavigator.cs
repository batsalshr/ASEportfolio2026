using System;

namespace _3DstarChart
{
    public static class StarNavigator
    {
        private const double ParsecToLightYear = 3.26156;

        public static double DistanceInLightYears(Star from, Star to)
        {
            double dx = to.X - from.X;
            double dy = to.Y - from.Y;
            double dz = to.Z - from.Z;
            double distance = Math.Sqrt(dx * dx + dy * dy + dz * dz);
            return distance * ParsecToLightYear;
        }

        public static double BearingDegrees(Star from, Star to)
        {
            double dx = to.X - from.X;
            double dy = to.Y - from.Y;
            double angle = Math.Atan2(dy, dx) * (180.0 / Math.PI);
            return angle < 0 ? angle + 360 : angle;
        }

        public static double PathDegrees(Star from, Star to)
        {
            double dx = to.X - from.X;
            double dy = to.Y - from.Y;
            double dz = to.Z - from.Z;
            double dxy = Math.Sqrt(dx * dx + dy * dy);
            return Math.Atan2(dz, dxy) * (180.0 / Math.PI);
        }
    }
}
