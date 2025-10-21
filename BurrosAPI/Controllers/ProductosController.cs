using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

using BurrosAPI.Models2;
using Microsoft.EntityFrameworkCore;
using BurrosAPI.Services;

namespace BurrosAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductosController : ControllerBase
    {
        private readonly Burros3Context DBContext;
        private readonly PowerBIService powerBIService;
        public ProductosController(Burros3Context _DBContext, PowerBIService _powerBIService)
        {
            DBContext = _DBContext;
            powerBIService = _powerBIService;
        }

        [HttpGet]
        [Route("productos")]
        public async Task<ActionResult> Get()
        {
            var listaProductos = await DBContext.Productos.ToListAsync();
            return StatusCode(StatusCodes.Status200OK, listaProductos);
        }

        [HttpGet]
        [Route("obtener/{id:int}")]
        public async Task<ActionResult> Get(int id)
        {
            var producto = await DBContext.Productos.FirstOrDefaultAsync(p => p.Id == id);
            return StatusCode(StatusCodes.Status200OK, producto);
        }

        [HttpPost]
        [Route("agregar_producto")]
        public async Task<ActionResult> Nuevo([FromBody] Producto producto)
        {
            await DBContext.Productos.AddAsync(producto);
            await DBContext.SaveChangesAsync();

            await powerBIService.SendProductoAsync(
                    producto.Nombre,
                    producto.Imagen,
                    producto.Descripcion,
                    producto.Precio
            );

            // 2) snapshot de KPIs
            var cuenta = await DBContext.Productos.CountAsync();
            var suma = await DBContext.Productos.SumAsync(p => p.Precio);
            var promedio = cuenta == 0 ? 0 : suma / cuenta;

            await powerBIService.SendMetricasAsync(cuenta, suma, promedio);

            return StatusCode(StatusCodes.Status200OK, new {mensaje = "ok"});
        }

        [HttpPut]
        [Route("editar")]
        public async Task<ActionResult> Editar([FromBody] Producto producto)
        {
            DBContext.Productos.Update(producto);
            await DBContext.SaveChangesAsync();
            return StatusCode(StatusCodes.Status200OK, new { mensaje = "ok" });
        }

        [HttpDelete]
        [Route("borrar/{id:int}")]
        public async Task<ActionResult> Eliminar(int id)
        {
            var producto = await DBContext.Productos.FirstOrDefaultAsync(p => p.Id == id);
            DBContext.Productos.Remove(producto);
            await DBContext.SaveChangesAsync();
            return StatusCode(StatusCodes.Status200OK, new { mensaje = "ok" });
        }
    }
}
