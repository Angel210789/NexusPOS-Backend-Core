using Microsoft.AspNetCore.Mvc;
using NexusPOS; // Usamos tu biblioteca

namespace NexusPOS.API.Controllers
{
    [Route("api/[controller]")] // La dirección será: miservidor.com/api/productos
    [ApiController]
    public class ProductosController : ControllerBase
    {
        // 1. DEPENDENCIA: No creamos el repo, lo pedimos.
        private readonly IRepositorio<ProductoFisico> _repo;

        // 2. INYECCIÓN: El sistema nos da el repositorio listo para usar (conectado a SQL)
        public ProductosController(IRepositorio<ProductoFisico> repoRecibido)
        {
            _repo = repoRecibido;
        }

        // 3. ENDPOINT GET: Para obtener la lista
        [HttpGet]
        public IActionResult ObtenerTodos()
        {
            var productos = _repo.ObtenerTodos();
            return Ok(productos); // Responde con código 200 OK y el JSON
        }

        // 4. ENDPOINT POST: Para crear uno nuevo desde Internet
        [HttpPost]
        public IActionResult Crear([FromBody] ProductoFisico nuevoProducto)
        {
            try
            {
                _repo.Agregar(nuevoProducto);
                return Ok("Producto creado exitosamente");
            }
            catch (Exception ex)
            {
                return BadRequest("Error al crear: " + ex.Message);
            }
        }
    }
}