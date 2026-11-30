using System.Net.Http.Json;
using System.Text.Json.Serialization;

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

    public async Task<WeatherInfo?> GetWeatherAsync(string city)
    {
        
    }
}