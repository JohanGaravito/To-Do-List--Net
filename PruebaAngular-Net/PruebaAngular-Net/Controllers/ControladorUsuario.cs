using Microsoft.AspNetCore.Mvc;
using PruebaAngular_Net.Model;

namespace PruebaAngular_Net.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ControladorUsuario : Controller
    {
        private readonly DBContext _context;

        public ControladorUsuario(DBContext context)
        {
            _context = context;
        }

        [HttpPost]
        [Route("Guardar")]
        public IActionResult Guardar([FromBody] Usuario usuaario)
        {
            try
            {
                _context.Usuario.Add(usuaario);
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
        public IActionResult Editar([FromBody] Usuario usuario)
        {
            // Busca el producto en la base de datos por su ID.
            Usuario oUsuario = _context.Usuario.Find(usuario.IdUsuario);

            // Verifica si el producto fue encontrado.
            if (oUsuario == null)
            {
                // Si el producto no se encuentra, retorna un error BadRequest (400).
                return BadRequest("Producto no encontrado");
            }

            try
            {
                // Actualiza las propiedades del producto encontrado con los valores del objeto recibido.
                // Si algún valor en 'objeto' es null, mantiene el valor actual en 'oProducto'.
                oUsuario.Nombre = usuario.Nombre;
                oUsuario.Email = usuario.Email;
                oUsuario.Contrasena = usuario.Contrasena;
                oUsuario.Activo = usuario.Activo;
                oUsuario.FechaRegistro = usuario.FechaRegistro;

                // Actualiza el producto en el contexto de la base de datos.
                _context.Usuario.Update(oUsuario);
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
        [Route("EliminarUsuario/{IdUsuario}")]
        public async Task<IActionResult> EliminarProducto(int IdUsuario)
        {
            // Buscar el producto por ID
            var usuario = await _context.Usuario.FindAsync(IdUsuario);

            // Verificar si el producto existe
            if (usuario == null)
            {
                // Producto no encontrado
                return NotFound(new { mensaje = "Producto no encontrado." });
            }

            // Eliminar el producto
            _context.Usuario.Remove(usuario);

            // Guardar los cambios en la base de datos
            await _context.SaveChangesAsync();

            // Producto eliminado exitosamente
            return Ok(new { mensaje = "Producto eliminado exitosamente." });
        }
    }
}
