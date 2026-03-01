using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace RSVP_App.Services.API;

public class AuthApiClient
{
    private readonly HttpClient _http;

    public AuthApiClient(HttpClient httpClient)
    {
        _http = httpClient;
    }

    public async Task<UserDto?> LoginAsync(string email, string password)
    {
        var raw = $"{email}:{password}";
        var base64 = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{email}:{password}"));

        _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", base64);

        var response = await _http.GetAsync("/api/user/me");

        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            return null;

        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<UserDto>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
    }


    public async Task<(bool ok, string message)> RegisterAsync(string name, string email, string phone, string password)
    {
        var payload = new
        {
            Name = name,
            Email = email,
            Phone = phone,
            Password = password
        };
        var jsonPayload = JsonSerializer.Serialize(payload);
        var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");
        var response = await _http.PostAsync("/api/user/register", content);
        if (response.IsSuccessStatusCode)
        {
            return (true, "Registration successful.");
        }
        else
        {
            var errorMessage = await response.Content.ReadAsStringAsync();
            return (false, $"Registration failed: {errorMessage}");
        }
    }
}


public class UserDto
{
    public int UserId { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string Phone { get; set; } = "";
}
