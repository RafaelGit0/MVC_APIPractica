using System.Net.Http.Headers;

namespace Api_Core.Infrastructure.Http
{
    public class JwtTokenHandler : DelegatingHandler
    {
        private readonly IHttpContextAccessor _context;

        public JwtTokenHandler(IHttpContextAccessor context)
        {
            _context = context;
        }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            var token = _context.HttpContext?
                .User.FindFirst("JWT")?.Value;

            if (!string.IsNullOrEmpty(token))
            {
                request.Headers.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }

            return base.SendAsync(request, cancellationToken);
        }
    }
}
