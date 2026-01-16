using Api_Core.DTO;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Net;
using System.Net.Http.Headers;
using System.Security.Claims;

namespace Api_Core.Infrastructure.Http
{
    public class RefreshTokenHandler(
        IHttpContextAccessor context,
        ITokenRefreshService refresh) : DelegatingHandler
    {
        private readonly IHttpContextAccessor _context = context;
        private readonly ITokenRefreshService _refresh = refresh;

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            var response = await base.SendAsync(request, cancellationToken);

            // ✔️ Si no es 401, seguimos normal
            if (response.StatusCode != HttpStatusCode.Unauthorized)
                return response;

            var httpContext = _context.HttpContext;

            if (httpContext == null)
                return response;

            // 🔄 Intentar refresh
            var refreshed = await _refresh.TryRefreshAsync(httpContext);

            // ❌ REFRESH FALLÓ → CERRAR SESIÓN
            if (!refreshed)
            {
                await httpContext.SignOutAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme);

                // ⛔ Forzamos 401 final
                return response;
            }

            // 🔁 REINTENTAR REQUEST ORIGINAL
            var retry = CloneRequest(request);

            return await base.SendAsync(retry, cancellationToken);
        }

        private static HttpRequestMessage CloneRequest(
            HttpRequestMessage request)
        {
            var clone = new HttpRequestMessage(
                request.Method,
                request.RequestUri);

            // Headers
            foreach (var header in request.Headers)
                clone.Headers.TryAddWithoutValidation(
                    header.Key, header.Value);

            // Content (si aplica)
            if (request.Content != null)
                clone.Content = request.Content;

            return clone;
        }
    }
}
