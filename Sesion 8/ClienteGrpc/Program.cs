using Grpc.Net.Client;
using TiendaWeb.GrpcServicio;

// IMPORTANTE: usa la dirección HTTPS donde corre TiendaWeb (revisa el puerto real).
const string direccion = "https://localhost:7001";

Console.WriteLine("Conectando al servicio gRPC en " + direccion + " ...\n");

// El canal es la conexión al servidor gRPC
using var channel = GrpcChannel.ForAddress(direccion);

// El cliente se generó automáticamente desde el .proto
var cliente = new ProductoGrpc.ProductoGrpcClient(channel);

// Llamar al método remoto Listar (se ve como una llamada local)
var respuesta = await cliente.ListarAsync(new VacioRequest());

Console.WriteLine($"Se recibieron {respuesta.Productos.Count} productos:\n");
foreach (var p in respuesta.Productos)
    Console.WriteLine($"  [{p.Id}] {p.Nombre} - S/ {p.Precio:N2}");

Console.WriteLine("\nListo. Presiona una tecla para salir.");
Console.ReadKey();
