using Microsoft.AspNetCore.Mvc;
using TiendaWeb.Data;
using TiendaWeb.Models;

namespace TiendaWeb.Controllers;

public class ProductoController : Controller
{
    private readonly IProductoRepositorio _repo;

    public ProductoController(IProductoRepositorio repo) => _repo = repo;

    // GET: /Producto?buscar=teclado&pagina=1
    public IActionResult Index(string? buscar, int pagina = 1)
    {
        const int tamano = 5;
        List<ProductoViewModel> productos;
        int total;

        if (!string.IsNullOrWhiteSpace(buscar))
        {
            productos = _repo.Listar(buscar);     // búsqueda simple
            total = productos.Count;
        }
        else
        {
            productos = _repo.ListarPaginado(pagina, tamano, out total);
        }

        ViewBag.Buscar = buscar;
        ViewBag.Pagina = pagina;
        ViewBag.TotalPaginas = (int)Math.Ceiling(total / (double)tamano);
        ViewData["Titulo"] = "Catálogo de productos";
        return View(productos);
    }

    // GET: /Producto/Detalle/5
    public IActionResult Detalle(int id)
    {
        var p = _repo.ObtenerPorId(id);
        return p == null ? NotFound() : View(p);
    }

    // GET: /Producto/Registrar
    [HttpGet]
    public IActionResult Registrar() => View();

    // POST: /Producto/Registrar
    [HttpPost]
    public IActionResult Registrar(ProductoViewModel modelo)
    {
        if (!ModelState.IsValid) return View(modelo);
        _repo.Insertar(modelo);
        TempData["Exito"] = $"Producto '{modelo.Nombre}' registrado.";
        return RedirectToAction("Index");
    }

    // GET: /Producto/Editar/5
    [HttpGet]
    public IActionResult Editar(int id)
    {
        var p = _repo.ObtenerPorId(id);
        return p == null ? NotFound() : View(p);
    }

    // POST: /Producto/Editar
    [HttpPost]
    public IActionResult Editar(ProductoViewModel modelo)
    {
        if (!ModelState.IsValid) return View(modelo);
        _repo.Actualizar(modelo);
        TempData["Exito"] = $"Producto '{modelo.Nombre}' actualizado.";
        return RedirectToAction("Index");
    }

    // POST: /Producto/Eliminar/5
    [HttpPost]
    public IActionResult Eliminar(int id)
    {
        _repo.Eliminar(id);
        TempData["Exito"] = "Producto eliminado.";
        return RedirectToAction("Index");
    }
}
