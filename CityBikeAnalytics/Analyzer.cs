using System;
using System.Collections.Generic;
using System.Linq;

namespace CityBikeAnalytics;

public class Analyzer
{
    /// <summary>
    /// Executes a series of LINQ queries to generate a report.
    /// Merges static info with dynamic status and prints statistics to the Console.
    /// </summary>
    /// <param name="infos">List of station details (Name, Lat/Lon).</param>
    /// <param name="statuses">List of real-time availability (Bikes count).</param>
    /// <param name="weather">Current weather conditions.</param>
    public static void RunAnalysis(
    List<StationInfo> infos,
    List<StationStatus> statuses,
    CurrentWeather weather)
    {
        Console.WriteLine($"\n--- LIVE REPORT (Weather: {weather.Temp}°C, Wind: {weather.Wind} km/h) ---");

        // 1. Combines two different data sources based on 'station_id'
        var fullData = infos.Join(statuses,
            info => info.Id,
            stat => stat.Id,
            (info, stat) => new
            {
                Name = info.Name,
                Capacity = info.Capacity,
                Bikes = stat.BikesAvailable,
                Ebikes = stat.EbikesAvailable,
                Lat = info.Lat,
                Lon = info.Lon,
                IsActive = stat.IsRenting == 1
            })
            .Where(x => x.IsActive)
            .ToList();

        Console.WriteLine($"Total Active Stations Analyzed: {fullData.Count}");

        // 2. Identifies stations with critically low supply
        Console.WriteLine("\n[CRITICAL] Almost Empty Stations (< 2 bikes):");
        var emptyStations = fullData
            .Where(x => x.Bikes < 2)
            .OrderBy(x => x.Bikes)
            .Take(10);

        foreach (var s in emptyStations)
            Console.WriteLine($" - {s.Name}: Only {s.Bikes} bikes left!");

        // 3. Sorts stations by the number of electric bikes available
        Console.WriteLine("\n[E-BIKES] Best stations for E-Bikes:");
        var ebikes = fullData
            .Where(x => x.Ebikes > 10)
            .OrderByDescending(x => x.Ebikes)
            .Take(10);

        foreach (var s in ebikes)
            Console.WriteLine($" - {s.Name}: {s.Ebikes} e-bikes available");

        // 4. Calculates the global system load percentage
        Console.WriteLine("\n[STATS] System Load:");
        var totalCap = fullData.Sum(x => x.Capacity);
        var totalBikes = fullData.Sum(x => x.Bikes);
        double load = totalCap > 0 ? (double)totalBikes / totalCap * 100 : 0;

        Console.WriteLine($"Total Capacity: {totalCap} slots");
        Console.WriteLine($"Total Bikes Now: {totalBikes}");
        Console.WriteLine($"System Load: {load:F2}%");

        // 5. Groups stations into categories based on availability
        Console.WriteLine("\n[CLUSTERS] Station Availability Groups:");
        var groups = fullData
            .GroupBy(x => x.Bikes == 0 ? "Empty" : x.Bikes > 20 ? "High Supply" : "Normal")
            .Select(g => new { Status = g.Key, Count = g.Count() });

        foreach (var g in groups)
            Console.WriteLine($" - {g.Status}: {g.Count} stations");

        // 6. Most popular streets
        Console.WriteLine("\n[STREETS] Most Popular Streets for Stations:");
        var topStreets = fullData
            .SelectMany(s => s.Name.Split('&'))
            .Select(s => s.Trim())
            .GroupBy(s => s)
            .Select(g => new { Street = g.Key, Count = g.Count() })
            .OrderByDescending(g => g.Count)
            .Take(10);

        foreach (var s in topStreets)
            Console.WriteLine($" - {s.Street}: {s.Count} stations");

        // 7. The northernmost and southernmost points
        Console.WriteLine("\n[GEO] Geographic Bounds:");

        var north = fullData.OrderByDescending(s => s.Lat).FirstOrDefault();
        var south = fullData.OrderBy(s => s.Lat).FirstOrDefault();

        if (north != null) Console.WriteLine($" Northernmost: {north.Name} (Lat: {north.Lat})");
        if (south != null) Console.WriteLine($" Southernmost: {south.Name} (Lat: {south.Lat})");
    }
}