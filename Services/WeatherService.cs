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
            $"?latitude={place.latitude}" +
            $"?logitude={place.latitude}" +  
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
 
}
 
        
    
