using Microsoft.AspNetCore.Mvc;
using TiendaWeb.Models;

namespace TiendaWeb.Controllers;

// Este controlador NO toca la base de datos directamente:
// consume el Web API por HTTP, como lo haría una app externa.
public class ClienteController : Controller
{
    private readonly IHttpClientFactory _factory;

    public ClienteController(IHttpClientFactory factory) => _factory = factory;

    // GET: /Cliente  -> lista los productos consumiendo el API
    public async Task<IActionResult> Index()
    {
        var client = _factory.CreateClient("api");

        // GetFromJsonAsync: llama, recibe JSON y lo convierte a objetos C#
        var productos = await client
            .GetFromJsonAsync<List<ProductoViewModel>>("api/productosapi");

        return View(productos ?? new List<ProductoViewModel>());
    }

    // GET: /Cliente/Detalle/5 -> consume un producto por id
    public async Task<IActionResult> Detalle(int id)
    {
        var client = _factory.CreateClient("api");
        var resp = await client.GetAsync($"api/productosapi/{id}");

        if (!resp.IsSuccessStatusCode)         // p. ej. 404
            return NotFound();

        var producto = await resp.Content.ReadFromJsonAsync<ProductoViewModel>();
        return View(producto);
    }

    // POST: /Cliente/Crear -> envía un producto nuevo al API
    [HttpPost]
    public async Task<IActionResult> Crear(ProductoViewModel modelo)
    {
        var client = _factory.CreateClient("api");
        var resp = await client.PostAsJsonAsync("api/productosapi", modelo);

        TempData["Exito"] = resp.IsSuccessStatusCode
            ? "Producto enviado al API correctamente."
            : "El API rechazó el producto.";

        return RedirectToAction("Index");
    }
}
