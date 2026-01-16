using Api_Core.DTO;
using Api_Core.Interfaces.Auth;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;

namespace Api_Core.Infrastructure.Auth
{
    public class AuthService(IHttpClientFactory factory) : IAuthService
    {
        private readonly IHttpClientFactory _factory = factory;
        public async Task SignInAsync(HttpContext context, string userName, AuthResultDto auth)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, userName),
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
        }

        public async Task SignOutAsync(HttpContext context)
        {
            var refreshToken = context.User
                .FindFirst("RefreshToken")?.Value;

            if (!string.IsNullOrEmpty(refreshToken))
            {
                var client = _factory.CreateClient("ApiPerson");

                await client.PostAsJsonAsync(
                    "api/auth/logout",
                    new { RefreshToken = refreshToken });
            }

            await context.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);
        }
    }
}
