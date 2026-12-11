using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text.Json;
using ExchangeMarket.Web.Client.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace ExchangeMarket.Web.Auth;


/// <summary>
/// User login and out through the API
/// </summary>
public class AccountService(HttpClient http)
{
    private static readonly string[] Unreachable =
        ["The marketplace can't be reached."];
    
    public async Task<string[]> LoginAsync(HttpContext context, string email, string password)
    {
        try { return await LoginCoreAsync(context, email, password); }
        catch (HttpRequestException) { return Unreachable; }
    }
    
    public async Task<string[]> RegisterAsync(HttpContext context, RegisterModel model)
    {
        try { return await RegisterCoreAsync(context, model); }
        catch (HttpRequestException) { return Unreachable; }
    }
    
    public async Task<string[]> LoginCoreAsync(HttpContext context, string email, string password)
    {
        var token = await RequestTokenAsync(email, password);
        if (token is null)
            return ["Wrong email or password"];

        return await SignInAsync(context, token) ? [] : ["Login Failed."];
    }

    public async Task<string[]> RegisterCoreAsync(HttpContext context, RegisterModel model)
    {
        var response = await http.PostAsJsonAsync("api/auth/register",
            new {email = model.Email, password = model.Password});
        
        if (!response.IsSuccessStatusCode)
            return await ReadErrorsAsync(response);
        
        var token = await RequestTokenAsync(model.Email, model.Password);
        if (token is null)
            return ["Your account was created, but login failed."];

        using var update = new HttpRequestMessage(HttpMethod.Put, "api/auth/me")
        {
            Content = JsonContent.Create(new { fullname = model.FullName })
        };

        update.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token.AccessToken);
        await http.SendAsync(update);
        
        return await SignInAsync(context, token) ? [] : ["Your account was created, but login failed."];
    }
    
    public Task LogoutAsync(HttpContext context) => context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);


    private async Task<AccessTokenResponse?> RequestTokenAsync(string email, string password)
    {
        var response = await http.PostAsJsonAsync("api/auth/login", new {email, password});
        return response.IsSuccessStatusCode ? await response.Content.ReadFromJsonAsync<AccessTokenResponse>() : null;
    }

    private async Task<bool> SignInAsync(HttpContext context, AccessTokenResponse? token)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "api/auth/me");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token.AccessToken);
        
        using var response  = await http.SendAsync(request);
        if (!response.IsSuccessStatusCode)
            return false;
        
        var me = await response.Content.ReadFromJsonAsync<UserDto>();
        if (me is null) return false;

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, me.Id),
            new(ClaimTypes.Name, string.IsNullOrWhiteSpace(me.FullName) ? me.Email : me.FullName),
            new(ClaimTypes.Email, me.Email),
            new(AuthClaims.AccessToken, token.AccessToken)
        };
        claims.AddRange((me.Roles ?? []).Select(role => new Claim(ClaimTypes.Role, role)));
        
        var principal  = new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme));

        await context.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal,
            new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddSeconds(token.ExpiresIn - 60)
            });
            
        return true;

    }

    private static async Task<string[]> ReadErrorsAsync(HttpResponseMessage response)
    {
        try
        {
            var problem = await response.Content.ReadFromJsonAsync<ProblemResponse>();
            var messages = problem?.Errors?.Values.SelectMany(v => v).ToArray();
            if (messages is { Length: > 0 }) return messages;
        }
        catch (JsonException){}

        return ["Registration failed."];
    }
    
    private record ProblemResponse(Dictionary<string, string[]>? Errors);
}
