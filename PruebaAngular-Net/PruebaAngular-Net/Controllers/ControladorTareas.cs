using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PruebaAngular_Net.Model;

namespace PruebaAngular_Net.Controllers
{

    [ApiController]
    [Route("[controller]")]
    public class ControladorTareas : ControllerBase
    {
        private readonly DBContext _context;

        public ControladorTareas(DBContext context)
        {
            _context = context;
        }

        [HttpGet]
        [Route("Listar")]
        public IActionResult Listar()
        {
            List<Tarea> listar = new List<Tarea>();
            try
            {
                listar = _context.Tarea.ToList();
                return StatusCode(StatusCodes.Status200OK, new { Mensaje = "ok", responde = listar });

            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status200OK, new { Mensaje = ex.Message, responde = listar });
            }
        }

        [HttpPost]
        [Route("Guardar")]
        public IActionResult Guardar([FromBody] Tarea objeto)
        {
            try
            {
                _context.Tarea.Add(objeto);
                _context.SaveChanges();

                return StatusCode(StatusCodes.Status200OK, new { Mensaje = "ok" });

            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status200OK, new { mENSAJE = "Error al guardar los cambios", responde = ex.ToString() });
            }


        }

        [HttpPut]
        [Route("Editar")]
        public IActionResult Editar([FromBody] Tarea objeto)
        {
            // Busca el producto en la base de datos por su ID.
            Tarea oTarea = _context.Tarea.Find(objeto.IdTarea);

            // Verifica si el producto fue encontrado.
            if (oTarea == null)
            {
                // Si el producto no se encuentra, retorna un error BadRequest (400).
                return BadRequest("Producto no encontrado");
            }

            try
            {
                // Actualiza las propiedades del producto encontrado con los valores del objeto recibido.
                // Si algún valor en 'objeto' es null, mantiene el valor actual en 'oProducto'.
                oTarea.Titulo = objeto.Titulo ?? oTarea.Titulo;
                oTarea.Descripcion = objeto.Descripcion;
                oTarea.Estado = objeto.Estado;
                oTarea.FechaCreacion = objeto.FechaCreacion;
                oTarea.FechaActualizacion = objeto.FechaActualizacion;

                // Actualiza el producto en el contexto de la base de datos.
                _context.Tarea.Update(oTarea);
                // Guarda los cambios en la base de datos.
                _context.SaveChanges();

                // Retorna un mensaje de éxito con el código de estado HTTP 200 (OK).
                return StatusCode(StatusCodes.Status200OK, new { mensaje = "ok" });
            }
            catch (Exception ex)
            {
                // Si ocurre una excepción durante la actualización, retorna el mensaje de la excepción.
                // Aquí se retorna también un código de estado HTTP 200, pero lo ideal sería usar un código que refleje el error (como 500).
                return StatusCode(StatusCodes.Status200OK, new { mensaje = ex.Message });
            }
        }


        [HttpDelete]
        [Route("EliminarProducto/{IdTarea}")]
        public async Task<IActionResult> EliminarProducto(int IdTarea)
        {
            // Buscar el producto por ID
            var producto = await _context.Tarea.FindAsync(IdTarea);

            // Verificar si el producto existe
            if (producto == null)
            {
                // Producto no encontrado
                return NotFound(new { mensaje = "Producto no encontrado." });
            }

            // Eliminar el producto
            _context.Tarea.Remove(producto);

            // Guardar los cambios en la base de datos
            await _context.SaveChangesAsync();

            // Producto eliminado exitosamente
            return Ok(new { mensaje = "Producto eliminado exitosamente." });
        }



    }

}
