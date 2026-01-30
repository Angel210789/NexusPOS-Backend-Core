using NexusPOS;

Console.WriteLine("--- SISTEMA INICIADO (MODO SQL) ---");

// 1. PREPARACIÓN
INotificador miServicio = new ServicioNotificacion();

// 2. REPOSITORIOS (¡AQUÍ ESTÁ EL CAMBIO!)
// Antes: new RepositorioMemoria<ProductoFisico>();
// Ahora:
IRepositorio<ProductoFisico> repoProductos = new RepositorioSQL<ProductoFisico>();
IRepositorio<Usuario> repoUsuarios = new RepositorioSQL<Usuario>();

// 3. CREAR DATOS
// Cambia los nombres o precios cada vez que ejecutes para ver cómo crece la lista
ProductoFisico p1 = new ProductoFisico(0, "Laptop Gamer", 15000);
// Nota: Puse ID 0 porque SQL Server asignará el ID automático (Identity)
ProductoFisico p2 = new ProductoFisico(0, "Mouse RGB", 500);

// 4. GUARDAR EN SQL
Console.WriteLine("Guardando en base de datos...");
repoProductos.Agregar(p1);
repoProductos.Agregar(p2);

// 5. LEER DE SQL
Console.WriteLine("\n--- LEYENDO DESDE SQL SERVER ---");
var listaDesdeBD = repoProductos.ObtenerTodos();

foreach (var prod in listaDesdeBD)
{
    Console.WriteLine($"ID: {prod.Id} | Producto: {prod.Nombre} | Precio: {prod.Precio}");
}

// Verifica que el ID ya no sea 0, SQL le habrá puesto 1, 2, 3...
Console.ReadKey();