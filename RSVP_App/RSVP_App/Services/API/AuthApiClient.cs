using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace RSVP_App.Services.API;

public class AuthApiClient
{
    private readonly HttpClient _http;

    public AuthApiClient()
    {
        _http = new HttpClient { BaseAddress = new Uri(ApiConfig.BaseUrl) };
    }

    public class ApiUser
    {
        public int UserId { get; set; }
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
        public string Phone { get; set; } = "";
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
        var body = await response.Content.ReadAsStringAsync();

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

    public async Task<(bool ok, string message, ApiUser? user)> LoginAsync(string emailOrUser, string password)
    {
        var email = (emailOrUser ?? "").Trim();
        var pass = password ?? "";

        var raw = $"{email}:{password}";
        var base64 = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{email}:{password}"));
        var authHeader = $"Basic {base64}";

        _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", base64);

        var response = await _http.GetAsync("/api/user/me");
        var body = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            return (false, $"Login failed: {body}", null);
        }

        try
        {
            var user = JsonSerializer.Deserialize<ApiUser>(body, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (user == null || user.UserId <= 0)
            {
                return (false, "Login failed: Invalid user data received.", null);
            }

            //Store header for app to re-use
            RSVP_App.Services.AppSession.SetLoggedIn(user.UserId, user.Name, user.Email, user.Phone, authHeader);

            return (true, "Login successful.", user);
        }
        catch
        {
            return (false, "Login failed: Unable to parse user data.", null);
        }
    }
}