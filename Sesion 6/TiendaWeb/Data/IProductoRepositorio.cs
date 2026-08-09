using TiendaWeb.Models;

namespace TiendaWeb.Data;

/// <summary>
/// Contrato (abstracción) del acceso a datos de Producto.
/// El controlador depende de ESTA interfaz, no de la clase concreta.
/// Así podemos cambiar la implementación sin tocar el controlador.
/// </summary>
public interface IProductoRepositorio
{
    List<ProductoViewModel> Listar(string? buscar = null);
    List<ProductoViewModel> ListarPaginado(int pagina, int tamano, out int total);
    ProductoViewModel? ObtenerPorId(int id);
    void Insertar(ProductoViewModel p);
    void Actualizar(ProductoViewModel p);
    void Eliminar(int id);
    void RegistrarVarios(IEnumerable<ProductoViewModel> productos);
}
