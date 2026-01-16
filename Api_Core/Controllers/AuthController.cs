using Api_Core.DTO;
using Api_Core.Interfaces.Auth;
using Microsoft.AspNetCore.Mvc;

public class AuthController(IHttpClientFactory httpClientFactory, IAuthService authService) : Controller
{
    private readonly IHttpClientFactory _httpClientFactory = httpClientFactory;
    private readonly IAuthService _authservice = authService;

    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginDto model)
    {
        var client = _httpClientFactory.CreateClient("ApiPerson");

        var response = await client.PostAsJsonAsync("api/auth/login", model);

        if (!response.IsSuccessStatusCode)
        {
            ModelState.AddModelError("", "Credenciales inválidas");
            return View(model);
        }

        var auth = await response.Content.ReadFromJsonAsync<AuthResultDto>();

        await _authservice.SignInAsync(HttpContext, model.UserName, auth!);

        return RedirectToAction("Index", "Person");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _authservice.SignOutAsync(HttpContext);

        return RedirectToAction("Login");
    }
}
