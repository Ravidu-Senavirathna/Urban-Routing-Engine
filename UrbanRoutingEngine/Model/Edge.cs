using System;

namespace UrbanRoutingEngine.Models
{
    public class Edge
    {
        public int Source { get; }
        public int Target { get; }
        public double DistanceKm { get; }
        public double TravelTimeMin { get; }
        public int SpeedLimitKmh { get; }

        public Edge(int source, int target, double distanceKm, double travelTimeMin, int speedLimitKmh)
        {
            Source = source;
            Target = target;
            DistanceKm = distanceKm;
            TravelTimeMin = travelTimeMin;
            SpeedLimitKmh = speedLimitKmh;
        }

        public override string ToString()
        {
            return $"Edge({Source} -> {Target}, {DistanceKm}km)";
        }
    }
}