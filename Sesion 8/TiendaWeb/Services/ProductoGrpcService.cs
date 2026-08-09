using Grpc.Core;
using TiendaWeb.Data;
using TiendaWeb.GrpcServicio;   // namespace generado desde el .proto

namespace TiendaWeb.Services;

// Heredamos de la clase base generada automáticamente por gRPC
public class ProductoGrpcService : ProductoGrpc.ProductoGrpcBase
{
    private readonly IProductoRepositorio _repo;   // ¡misma DI de siempre!

    public ProductoGrpcService(IProductoRepositorio repo) => _repo = repo;

    // rpc Listar
    public override Task<ListaProductosReply> Listar(
        VacioRequest request, ServerCallContext context)
    {
        var reply = new ListaProductosReply();
        foreach (var p in _repo.Listar())
            reply.Productos.Add(new ProductoReply
            {
                Id = p.Id,
                Nombre = p.Nombre,
                Precio = (double)p.Precio
            });
        return Task.FromResult(reply);
    }

    // rpc ObtenerPorId
    public override Task<ProductoReply> ObtenerPorId(
        ProductoIdRequest request, ServerCallContext context)
    {
        var p = _repo.ObtenerPorId(request.Id);
        if (p is null)
            throw new RpcException(new Status(StatusCode.NotFound, "Producto no encontrado"));

        return Task.FromResult(new ProductoReply
        {
            Id = p.Id, Nombre = p.Nombre, Precio = (double)p.Precio
        });
    }
}
