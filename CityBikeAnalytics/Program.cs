using System;
using System.Threading.Tasks;

namespace CityBikeAnalytics;

class Program
{
    static async Task Main(string[] args)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("Fetching LIVE data from NYC CitiBike & Weather API...");
        Console.ResetColor();

        var network = new NetworkService();

        try
        {
            // Parallel execution
            var taskInfo = network.GetStationInfoAsync();
            var taskStatus = network.GetStationStatusAsync();
            var taskWeather = network.GetWeatherAsync();

            // Await all tasks to complete
            await Task.WhenAll(taskInfo, taskStatus, taskWeather);

            // Accessing the results
            var infos = taskInfo.Result;
            var statuses = taskStatus.Result;
            var weather = taskWeather.Result;

            if (infos.Count == 0 || statuses.Count == 0)
            {
                Console.WriteLine("Error: Could not fetch data.");
                return;
            }

            // Running the logic
            Analyzer.RunAnalysis(infos, statuses, weather);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Fatal Error: {ex.Message}");
        }

        Console.WriteLine("\nDone!");
    }
}