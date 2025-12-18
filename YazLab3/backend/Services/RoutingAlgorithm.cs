using CargoSystem.Models;

namespace CargoSystem.Services;

public interface IRoutingAlgorithm
{
    double CalculateDistance(Station from, Station to);
    List<Station> OptimizeRoute(List<Station> stations);
    List<(Station, Station)> GetRouteCoordinates(List<Station> stations);
}

public class RoutingAlgorithm : IRoutingAlgorithm
{
    private const double EARTH_RADIUS_KM = 6371;
    private const decimal FUEL_COST_PER_KM = 1m; // 1 unit per km

    /// <summary>
    /// Haversine formülüyle iki koordinat arasındaki uzaklığı hesaplar (km cinsinden)
    /// </summary>
    public double CalculateDistance(Station from, Station to)
    {
        var lat1 = DegreesToRadians(from.Latitude);
        var lon1 = DegreesToRadians(from.Longitude);
        var lat2 = DegreesToRadians(to.Latitude);
        var lon2 = DegreesToRadians(to.Longitude);

        var dlat = lat2 - lat1;
        var dlon = lon2 - lon1;

        var a = Math.Sin(dlat / 2) * Math.Sin(dlat / 2) +
                Math.Cos(lat1) * Math.Cos(lat2) *
                Math.Sin(dlon / 2) * Math.Sin(dlon / 2);

        var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        return EARTH_RADIUS_KM * c;
    }

    /// <summary>
    /// Nearest Neighbor ve 2-opt algoritmasıyla rotayı optimize eder
    /// </summary>
    public List<Station> OptimizeRoute(List<Station> stations)
    {
        if (stations.Count <= 2)
            return stations;

        // Nearest Neighbor algoritması ile ilk rotayı oluştur
        var route = NearestNeighbor(stations);

        // 2-opt algoritmasıyla rotayı iyileştir
        route = TwoOpt(route);

        return route;
    }

    /// <summary>
    /// Nearest Neighbor algoritması
    /// </summary>
    private List<Station> NearestNeighbor(List<Station> stations)
    {
        if (stations.Count == 0)
            return new List<Station>();

        var route = new List<Station>();
        var unvisited = new HashSet<Station>(stations);

        // İlk istasyonu ekle
        var current = stations[0];
        route.Add(current);
        unvisited.Remove(current);

        // Ziyaret edilmemiş istasyonlar arasında en yakını ekle
        while (unvisited.Count > 0)
        {
            var nearest = unvisited
                .OrderBy(s => CalculateDistance(current, s))
                .First();

            route.Add(nearest);
            unvisited.Remove(nearest);
            current = nearest;
        }

        return route;
    }

    /// <summary>
    /// 2-opt algoritması ile rotayı iyileştir
    /// </summary>
    private List<Station> TwoOpt(List<Station> route)
    {
        bool improved = true;
        var currentRoute = new List<Station>(route);

        while (improved)
        {
            improved = false;

            for (int i = 1; i < currentRoute.Count - 2; i++)
            {
                for (int j = i + 1; j < currentRoute.Count; j++)
                {
                    var a = currentRoute[i - 1];
                    var b = currentRoute[i];
                    var c = currentRoute[j];
                    var d = j + 1 < currentRoute.Count ? currentRoute[j + 1] : null;

                    var currentDistance = CalculateDistance(a, b) + 
                                        (d != null ? CalculateDistance(c, d) : 0);
                    var newDistance = CalculateDistance(a, c) + 
                                     (d != null ? CalculateDistance(b, d) : 0);

                    if (newDistance < currentDistance)
                    {
                        // Rotayı ters çevir
                        currentRoute.Reverse(i, j - i + 1);
                        improved = true;
                    }
                }
            }
        }

        return currentRoute;
    }

    /// <summary>
    /// Rotanın koordinatlarını döndür (çizim için)
    /// </summary>
    public List<(Station, Station)> GetRouteCoordinates(List<Station> stations)
    {
        var coordinates = new List<(Station, Station)>();

        for (int i = 0; i < stations.Count - 1; i++)
        {
            coordinates.Add((stations[i], stations[i + 1]));
        }

        return coordinates;
    }

    private static double DegreesToRadians(double degrees)
    {
        return degrees * Math.PI / 180.0;
    }
}
