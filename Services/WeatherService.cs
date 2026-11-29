using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace WorkshopRegistrationCA2.Services;

public class WeatherService
{
    // HttpClient - used to send a HTTP request to an external source (website&API's)
    private readonly HttpClient _httpClient;
}