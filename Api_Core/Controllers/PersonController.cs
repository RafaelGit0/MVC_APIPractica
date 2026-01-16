using Api_Core.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

[Authorize]
public class PersonController(IHttpClientFactory factory) : Controller
{
    private readonly HttpClient _client = factory.CreateClient("ApiPerson");

    // 📄 LISTAR
    public async Task<IActionResult> Index()
    {
        try
        {
            var persons = await _client
            .GetFromJsonAsync<List<Person>>("api/person/Listar");

            return View(persons);
        }
        catch
        {
            return RedirectToAction("Login", "Auth");
        }
    }

    // ➕ CREATE (FORM)
    public IActionResult Create()
    {
        return View();
    }

    // ➕ CREATE (POST)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Person person)
    {
        if (!ModelState.IsValid)
            return View(person);

        var response = await _client
            .PostAsJsonAsync("api/person/Agregar", person);

        response.EnsureSuccessStatusCode();

        return RedirectToAction(nameof(Index));
    }

    // ✏️ EDIT (GET)
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var person = await _client
            .GetFromJsonAsync<Person>($"api/person/{id}");

        if (person == null)
            return NotFound();

        return View(person);
    }

    // ✏️ EDIT (POST)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Person person)
    {
        if (!ModelState.IsValid)
            return View(person);

        var response = await _client.PutAsJsonAsync(
            $"api/person/Modificar/{person.Id}", person);

        response.EnsureSuccessStatusCode();

        return RedirectToAction(nameof(Index));
    }

    // 🗑️ DELETE (GET CONFIRM)
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var person = await _client
            .GetFromJsonAsync<Person>($"api/person/{id}");

        if (person == null)
            return NotFound();

        return View(person);
    }

    // 🗑️ DELETE (POST)
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            var response = await _client.DeleteAsync($"api/person/{id}");

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = "Registro eliminado correctamente";
            }
            else if (response.StatusCode == HttpStatusCode.Forbidden)
            {
                TempData["Error"] = "No tienes permisos para eliminar este registro";
            }
            else if (response.StatusCode == HttpStatusCode.NotFound)
            {
                TempData["Error"] = "El registro no existe";
            }
            else
            {
                TempData["Error"] = "Ocurrió un error al eliminar el registro";
            }
        }
        catch
        {
            TempData["Error"] = "No se pudo conectar con la API";
        }

        return RedirectToAction(nameof(Index));
    }
}
