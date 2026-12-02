namespace Voyage.Common.Utilities
{
    public static class GeoDistance
    {
        private const double EarthRadiusKm = 6371;

        public static double Kilometers(double fromLatitude, double fromLongitude, double toLatitude, double toLongitude)
        {
            double latitudeDelta = ToRadians(toLatitude - fromLatitude);
            double longitudeDelta = ToRadians(toLongitude - fromLongitude);

            double a = Math.Sin(latitudeDelta / 2) * Math.Sin(latitudeDelta / 2)
                + Math.Cos(ToRadians(fromLatitude)) * Math.Cos(ToRadians(toLatitude))
                * Math.Sin(longitudeDelta / 2) * Math.Sin(longitudeDelta / 2);

            return EarthRadiusKm * 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        }

        private static double ToRadians(double degrees)
        {
            return degrees * Math.PI / 180;
        }
    }
}
