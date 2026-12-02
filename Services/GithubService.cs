using System.Net.Http.Json;
using System.Text.Json.Serialization;
// GithubServices - application will search GitHub for public coding projects related to that workshop.

namespace WorkshopRegistrationCA2.Services;

// Creating the class (The Blueprint)
public class GitHubService
{
    private readonly HttpClient _httpClient; 

    // Constructor receives the HTTP client.
     public GitHubService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    // Searches GitHub for repositories related to a workshop.
     public async Task<List<GitHubRepository>> SearchRepositoriesAsync(
        string workshop)
    {
        string searchTerm = workshop switch
        {
            "C# Programming" => "language:C#",
            "Web Development" => "language:JavaScript",
            "Database Fundamentals" => "language:SQL",
            _ => "programming"
        };

        // Encode the search term so it is safe to put in a URL.
        string query = Uri.EscapeDataString(searchTerm);
        string url =  
            $"https://api.github.com/search/repositories" + 
            $"?q={query}&sort=stars&per_page=5";

        // Send the request and convert the JSON response into C# objects.    
        var response = 
            await _httpClient.GetFromJsonAsync<GitHubSearchResponse>(url);

        // Return the repositories, or an empty list if none were returned.    
        return response?.Items ?? new List<GitHubRepository>();    
    }
}

// Represents GitHub's search response.
public class GitHubSearchResponse
{
    [JsonPropertyName("items")]
    public List<GitHubRepository>? Items { get; set; }
}
// Represents one repository returned by GitHub.
public class GitHubRepository
{
    [JsonPropertyName("full_name")]
    public string FullName { get; set; } = "";

    [JsonPropertyName("html_url")]
    public string HtmlUrl { get; set; } = "";

    [JsonPropertyName("description")]
    public string? Description { get; set; }

    [JsonPropertyName("stargazers_count")]
    public int Stars { get; set; } 
}