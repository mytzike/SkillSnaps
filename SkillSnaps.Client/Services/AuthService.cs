// SkillSnap.Client/Services/AuthService.cs
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text;
using Microsoft.JSInterop;
using SkillSnaps.Shared.Models;
using SkillSnaps.Shared.Auth;
using System.Net.Http.Json;

public class AuthService
{
    private readonly HttpClient _http;
    private readonly IJSRuntime _js;

    private const string TokenKey = "authToken";

    public AuthService(HttpClient http, IJSRuntime js)
    {
        _http = http;
        _js = js;
    }

    public async Task<bool> RegisterAsync(RegisterDto register)
    {
        var response = await _http.PostAsJsonAsync("api/auth/register", register);
        return response.IsSuccessStatusCode;
    }

    public async Task<UserDto?> LoginAsync(LoginDto login)
    {
        var response = await _http.PostAsJsonAsync("api/auth/login", login);

        if (response.IsSuccessStatusCode)
        {
            var user = await response.Content.ReadFromJsonAsync<UserDto>();
            if (user != null && !string.IsNullOrEmpty(user.Token))
            {
                // Store token in localStorage
                await _js.InvokeVoidAsync("localStorage.setItem", TokenKey, user.Token);
                // Set Authorization header globally
                _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", user.Token);
            }
            return user;
        }

        return null;
    }


    public async Task LogoutAsync()
    {
        await _js.InvokeVoidAsync("localStorage.removeItem", TokenKey);
        _http.DefaultRequestHeaders.Authorization = null;
    }

    public async Task<string?> GetTokenAsync()
    {
        return await _js.InvokeAsync<string>("localStorage.getItem", TokenKey);
    }

    public async Task InitializeAsync()
    {
        var token = await GetTokenAsync();
        if (!string.IsNullOrEmpty(token))
        {
            _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
    }
}
