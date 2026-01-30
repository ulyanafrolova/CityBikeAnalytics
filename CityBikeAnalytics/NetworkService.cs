using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace CityBikeAnalytics;

/// <summary>
/// Handles all HTTP network communications.
/// Fetches data asynchronously from external APIs (CitiBike and Open-Meteo).
/// </summary>
public class NetworkService
{
    private readonly HttpClient _http = new();
    /// <summary>
    /// Asynchronously downloads static information about all stations (Names, Coordinates).
    /// </summary>
    public async Task<List<StationInfo>> GetStationInfoAsync()
    {
        try
        {
            var json = await _http.GetStringAsync("https://gbfs.lyft.com/gbfs/2.3/bkn/en/station_information.json");
            var result = JsonSerializer.Deserialize<CitiBikeResponse<StationInfo>>(json);
            return result?.Data.Stations ?? new List<StationInfo>();
        }
        catch { return []; }
    }

    /// <summary>
    /// Asynchronously downloads real-time status (Available bikes/docks).
    /// </summary>
    public async Task<List<StationStatus>> GetStationStatusAsync()
    {
        try
        {
            var json = await _http.GetStringAsync("https://gbfs.lyft.com/gbfs/2.3/bkn/en/station_status.json");
            var result = JsonSerializer.Deserialize<CitiBikeResponse<StationStatus>>(json);
            return result?.Data.Stations ?? new List<StationStatus>();
        }
        catch { return []; }
    }

    /// <summary>
    /// Fetches the current weather for New York coordinates.
    /// </summary>
    public async Task<CurrentWeather> GetWeatherAsync()
    {
        try
        {
            // Coordinates for NYC (Lat: 40.71, Lon: -74.01)
            string url = "https://api.open-meteo.com/v1/forecast?latitude=40.71&longitude=-74.01&current_weather=true";
            var json = await _http.GetStringAsync(url);
            var result = JsonSerializer.Deserialize<WeatherResponse>(json);
            return result?.Current ?? new CurrentWeather(0, 0);
        }
        catch { return new CurrentWeather(0, 0); }
    }
}