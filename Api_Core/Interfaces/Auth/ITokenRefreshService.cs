
public interface ITokenRefreshService
{
    Task<bool> TryRefreshAsync(HttpContext context);
}