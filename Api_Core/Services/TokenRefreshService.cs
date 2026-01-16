using Api_Core.DTO;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Globalization;
using System.Security.Claims;

public class TokenRefreshService(
    IHttpClientFactory factory) : ITokenRefreshService
{
    private readonly IHttpClientFactory _factory = factory;

    public async Task<bool> TryRefreshAsync(HttpContext context)
    {
        var refreshToken = context.User
            .FindFirst("RefreshToken")?.Value;

        if (string.IsNullOrEmpty(refreshToken))
            return false;

        var client = _factory.CreateClient("ApiPerson");

        var response = await client.PostAsJsonAsync(
            "api/auth/refresh",
            new { RefreshToken = refreshToken });

        if (!response.IsSuccessStatusCode)
            return false;

        var auth = await response.Content
            .ReadFromJsonAsync<AuthResponseDto>();

        if (auth == null)
            return false;

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name,
                context.User.Identity!.Name!),

            new Claim(ClaimTypes.Role, auth.Role),
            new Claim("JWT", auth.Token),
            new Claim("RefreshToken", auth.RefreshToken),
            new Claim("ExpiresAt", auth.ExpiresAt.ToString("O"))
        };

        var identity = new ClaimsIdentity(
            claims,
            CookieAuthenticationDefaults.AuthenticationScheme);

        await context.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity));

        return true;
    }
}
