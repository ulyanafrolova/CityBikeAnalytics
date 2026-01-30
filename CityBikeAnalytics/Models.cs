using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CityBikeAnalytics
{
    /// <summary>
    /// Represents the standard wrapper response from the CitiBike API.
    /// Uses Generics to handle different types of data (Station Info or Station Status).
    /// </summary>
    public record CitiBikeResponse<T>(
        [property: JsonPropertyName("data")] CitiData<T> Data
    );

    /// <summary>
    /// Сontainer for the list of stations.
    /// </summary>
    public record CitiData<T>(
        [property: JsonPropertyName("stations")] List<T> Stations
    );

    /// <summary>
    /// Represents static information about a bike station.
    /// </summary>
    public record StationInfo(
        [property: JsonPropertyName("station_id")] string Id,
        [property: JsonPropertyName("name")] string Name,
        [property: JsonPropertyName("capacity")] int Capacity,
        [property: JsonPropertyName("lat")] double Lat,
        [property: JsonPropertyName("lon")] double Lon
    );

    /// <summary>
    /// Represents the real-time status of a station.
    /// </summary>
    public record StationStatus(
        [property: JsonPropertyName("station_id")] string Id,
        [property: JsonPropertyName("num_bikes_available")] int BikesAvailable,
        [property: JsonPropertyName("num_ebikes_available")] int EbikesAvailable,
        [property: JsonPropertyName("is_renting")] int IsRenting
    );

    /// <summary>
    /// Represents the response from the Open-Meteo Weather API
    /// </summary>
    public record WeatherResponse(
        [property: JsonPropertyName("current_weather")] CurrentWeather Current
    );

    /// <summary>
    /// Details about current weather conditions.
    /// </summary>
    public record CurrentWeather(
        [property: JsonPropertyName("temperature")] double Temp,
        [property: JsonPropertyName("windspeed")] double Wind
    );
}
