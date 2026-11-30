using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using Microsoft.Extensions.FileSystemGlobbing.Internal.PathSegments;
// WeatherServices - works in tandem with the location the user enters in the registration form (Home.razor).

namespace WorkshopRegistrationCA2.Services;

// Creating the class (The Blueprint)
public class WeatherService
{
      // HttpClient - used to send a HTTP request to an external source (website&API's)
    private readonly HttpClient _httpClient;

    // Constructor: receives the HttpClient used to contact the APIs.
    public WeatherService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    // Finds a location and retrieves its current weather
    public async Task<WeatherInfo?> GetCurrentWeatherAsync(string city)
    {
        // First API request: finds the location's coordinates.
        string searchUrl = "https://geocoding-api.open-meteo.com/v1/search" + 
                            $"?name={Uri.EscapeDataString(city)}&count=1&Language=en&format=json";

        // Sends a GET request to the URL, the API returns back the info into a JSON c sharp object                  
        var locationResponse = 
        await _httpClient.GetFromJsonAsync<GeocodingResponse>(searchUrl);

        var place = locationResponse?.Results?.FirstOrDefault();

        // Return null if the location could not be found.
        if (place == null)
        {
            return null;
        }

        // Second API request: retrieve weather using the coordinates
        string weatherUrl = "https://api.open-meteo.com/v1/forecast" + 
            $"?latitude={place.Latitude}" +
            $"?logitude={place.Longitude}" +  
            "&current=temperature_2m,weather_code" + 
            "&timezone=auto";       

        var weatherResponse =  
            await _httpClient.GetFromJsonAsync<WeatherResponse>(weatherUrl);      

        if (weatherResponse?.Current == null)
        {
           return null; 
        }

        // Create an object containing the weather information.
        return new WeatherInfo
        {
            Location = place.Name, 
            Temperature = weatherResponse.Current.Temperature, 
            Description = GetWeatherDescription( 
                weatherResponse.Current.WeatherCode 
            )
        };
    }

     // Converts the weather code into readable text.
    private static string GetWeatherDescription(int code)
    {
        return code switch
        {
            0 => "Clear sky", 
            1 => "Mainly clear", 
            2 => "Partly cloudy", 
            3 => "Overcast", 
            45 or 48 => "Foggy", 
            51 or 53 or 55 => "Drizzle", 
            61 or 63 or 65 => "Rain", 
            71 or 73 or 75 => "Snow", 
            80 or 81 or 82 => "Rain showers", 
            95 or 96 or 99 => "Thunderstorm", 
            _ => "Weather condition unavailable" 
        };
    }
}

// Represents the response from the geocoding API.
public class GeocodingResponse
{
    public List<GeocodingResults>? Results { get; set; }
}
// These Properties store the information retrived from the API 
public class GeocodingResults
{
    public string Name { get; set; } = "";
    public double Latitude { get; set; }
    public double Longitude { get; set; }
}

// Represents the response from the forecast API.
public class WeatherResponse
{
    public CurrentWeather? Current { get; set; } 
}
public class CurrentWeather
{
    [JsonPropertyName("temperatcure_2m")]
    public double Temperature { get; set; }
    [JsonPropertyName("weather_code")]
    public int WeatherCode { get; set; }
}

// This is the weather information that will display on the webpage.
public class WeatherInfo
{
    public string Location { get; set; } = "";
    public double Temperature { get; set; }
    public string Description { get; set; } = "";
}