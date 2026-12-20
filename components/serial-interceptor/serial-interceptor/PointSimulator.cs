using DotnetTelemetrySchema;

namespace serial_interceptor;

// Generate a track that can be used to test downstream programs and functions
public static class PointSimulator
{
    public static List<SystemTelemetryDataPoint> getSystemDataTelemetryPoints(List<TelemetryDataPoint> telemetryPoints)
        {
            List<SystemTelemetryDataPoint> points = new List<SystemTelemetryDataPoint>();

            foreach (TelemetryDataPoint point in telemetryPoints)
            {
                // Upcast to a SystemDataTelemetryPoint
                // todo ignoring the null case for now
                DateTimeOffset receivedTime = point.TimestampUtc.AddSeconds(1);
                SystemTelemetryDataPoint systemTelemetryDataPoint = new SystemTelemetryDataPoint(point, receivedTime, 0);
                points.Add(systemTelemetryDataPoint);
            }

            return points;
        }
    
    public static List<TelemetryDataPoint> getTelemetryDataPoints(int numPoints)
    {
        DateTimeOffset timestamp =
            DateTimeOffset.Parse("2026-01-01T00:00:00Z");

        List<TelemetryDataPoint> points = new();

        for (int i = 0; i < numPoints; i++)
        {
            double[] coordinates = calculateCoordinates(i, numPoints);

            double heading = 0;

            if (points.Count > 0)
            {
                heading = calculateHeadingDegrees(
                    points[^1],
                    coordinates);
            }

            TelemetryDataPoint point = new()
            {
                Type = "telemetry",
                Version = 1,
                Seq = i + 1,
                TimestampUtc = timestamp,
                Lat = coordinates[0],
                Lng = coordinates[1],
                AltitudeMetres = 1.0,
                Heading = heading,
                BatteryVolts = 1
            };

            points.Add(point);

            timestamp = timestamp.AddSeconds(1);
        }

        return points;
    }
    
    private static double calculateHeadingDegrees(
        TelemetryDataPoint previous,
        double[] coordinates)
    {
        double previousLat = previous.Lat * Math.PI / 180.0;
        double previousLon = previous.Lng * Math.PI / 180.0;

        double currentLat = coordinates[0] * Math.PI / 180.0;
        double currentLon = coordinates[1] * Math.PI / 180.0;

        double deltaLon = currentLon - previousLon;

        double y = Math.Sin(deltaLon) * Math.Cos(currentLat);

        double x =
            Math.Cos(previousLat) * Math.Sin(currentLat) -
            Math.Sin(previousLat) * Math.Cos(currentLat) *
            Math.Cos(deltaLon);

        double bearing = Math.Atan2(y, x);

        return (bearing * 180.0 / Math.PI + 360.0) % 360.0;
    }

    private static double[] calculateCoordinates(int i, int numPoints)
        {
            // We'll generate a circle of coordinates around a fixed point
            float radiusMeters = 100;
            float earthRadiusMeters = 6378137;

            // Calculate the angular distance for the circle
            float angularDistanceRadians = radiusMeters / earthRadiusMeters;

            // Centre points
            double centerLatitude = -40.957876;
            double centerLongitude = 174.973096;

            double centerLatitudeRadians = centerLatitude * Math.PI / 180;
            double centerLongitudeRadians = centerLongitude * Math.PI / 180;

            // Calculate coordinates
            double bearingRadians = (2 * Math.PI * i) / numPoints;
            double latOutRad = Math.Asin(Math.Sin(centerLatitudeRadians) * Math.Cos(angularDistanceRadians) +
                                         Math.Cos(centerLatitudeRadians) * Math.Sin(angularDistanceRadians) *
                                         Math.Cos(bearingRadians));
            double latOutDeg = latOutRad * (180 / Math.PI);
            double lonOutRad = centerLongitudeRadians + Math.Atan2(
                Math.Sin(bearingRadians) * Math.Sin(angularDistanceRadians) * Math.Cos(centerLatitudeRadians),
                Math.Cos(angularDistanceRadians) - Math.Sin(centerLatitudeRadians) * Math.Sin(latOutRad)
            );

            // Normalize longitude to be between -180 and +180 degrees
            double lonOutDeg = ((lonOutRad * (180 / Math.PI)) + 540) % 360 - 180;

            return [latOutDeg, lonOutDeg];
    }
    
}