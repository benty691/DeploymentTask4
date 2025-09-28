using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Text.Json;

namespace WeatherApp
{
    class Program
    {
        private static readonly HttpClient client = new HttpClient();
        private const string BASE_URL = "https://wttr.in";

        static async Task Main(string[] args)
        {
            Console.Clear();
            
            string city = GetCityInput();
            await DisplayWeather(city);
            
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        private static string GetCityInput()
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("WEATHER APP");
            Console.WriteLine("==================================");
            Console.ResetColor();
            
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("Enter city name: ");
            Console.ResetColor();
            
            return Console.ReadLine() ?? "Melbourne";
        }

        private static async Task DisplayWeather(string city)
        {
            
            client.DefaultRequestHeaders.UserAgent.ParseAdd("WeatherApp/1.0");
            string url = $"{BASE_URL}/{Uri.EscapeDataString(city)}?format=j1";
            string response = await client.GetStringAsync(url);
            
            var weatherData = JsonSerializer.Deserialize<WttrResponse>(response);
            
            DisplayWeatherInfo(weatherData);
        }

        private static void DisplayWeatherInfo(WttrResponse weather)
        {
            var current = weather.current_condition[0];
            var location = weather.nearest_area[0];
            
            Console.WriteLine();
            
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"{location.areaName[0].value}, {location.country[0].value}");
            Console.ResetColor();
            
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine($"Temperature: {current.temp_C}°C (feels like {current.FeelsLikeC}°C)");
            Console.ResetColor();
            
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine($"Condition: {current.weatherDesc[0].value}");
            Console.ResetColor();
            
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"Humidity: {current.humidity}%");
            Console.ResetColor();
            
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"Wind: {current.windspeedKmph} km/h {current.winddir16Point}");
            Console.ResetColor();
            
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine($"Visibility: {current.visibility} km");
            Console.ResetColor();
            
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"UV Index: {current.uvIndex}");
            Console.ResetColor();
        }
    }

    public class WttrResponse
    {
        public CurrentCondition[] current_condition { get; set; }
        public NearestArea[] nearest_area { get; set; }
    }

    public class CurrentCondition
    {
        public string temp_C { get; set; }
        public string FeelsLikeC { get; set; }
        public string humidity { get; set; }
        public string windspeedKmph { get; set; }
        public string winddir16Point { get; set; }
        public string visibility { get; set; }
        public string uvIndex { get; set; }
        public WeatherDesc[] weatherDesc { get; set; }
    }

    public class NearestArea
    {
        public AreaName[] areaName { get; set; }
        public Country[] country { get; set; }
    }

    public class WeatherDesc
    {
        public string value { get; set; }
    }

    public class AreaName
    {
        public string value { get; set; }
    }

    public class Country
    {
        public string value { get; set; }
    }
}