using Microsoft.AspNetCore.Mvc;
using TiendaWeb.Data;
using TiendaWeb.Models;

namespace TiendaWeb.Controllers;

// [ApiController] activa comportamientos propios de una API (validación, binding).
// La ruta base será: /api/productosapi
[ApiController]
[Route("api/[controller]")]
public class ProductosApiController : ControllerBase   // ControllerBase = sin vistas
{
    private readonly IProductoRepositorio _repo;
    public ProductosApiController(IProductoRepositorio repo) => _repo = repo;

    // GET: /api/productosapi  -> lista todos (JSON)
    [HttpGet]
    public ActionResult<IEnumerable<ProductoViewModel>> Get()
        => Ok(_repo.Listar());

    // GET: /api/productosapi/5 -> uno por id
    [HttpGet("{id}")]
    public ActionResult<ProductoViewModel> Get(int id)
    {
        var p = _repo.ObtenerPorId(id);
        return p is null ? NotFound() : Ok(p);
    }

    // POST: /api/productosapi -> crea
    [HttpPost]
    public IActionResult Post([FromBody] ProductoViewModel modelo)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        _repo.Insertar(modelo);
        return CreatedAtAction(nameof(Get), new { id = modelo.Id }, modelo);
    }

    // PUT: /api/productosapi/5 -> actualiza
    [HttpPut("{id}")]
    public IActionResult Put(int id, [FromBody] ProductoViewModel modelo)
    {
        modelo.Id = id;
        _repo.Actualizar(modelo);
        return NoContent();   // 204: se hizo, no hay nada que devolver
    }

    // DELETE: /api/productosapi/5 -> elimina
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        _repo.Eliminar(id);
        return NoContent();
    }
}
