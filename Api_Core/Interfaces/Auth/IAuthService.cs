using Api_Core.DTO;

namespace Api_Core.Interfaces.Auth
{
    public interface IAuthService
    {
        Task SignInAsync(HttpContext context, string userName, AuthResultDto auth);
        Task SignOutAsync(HttpContext context);
    }
}