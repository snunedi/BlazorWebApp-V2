using BlazorBiblioteca.Context;
using BlazorBiblioteca.Shared;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BlazorBiblioteca.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LibroController : ControllerBase
    {
        private readonly BibliotecaDBContext _context;

        public LibroController(BibliotecaDBContext context)
        {
            _context = context;
        }

        //----------- Conexión al servidor -----------//
        [HttpGet("ConexionServidor")]
        public ActionResult<string> ConexionServidor()
        {
            return Ok("Conectado con el servidor");
        }

        //----------- Conexión a la base de datos -----------//
        [HttpGet("ConexionBiblioteca")]
        public async Task<ActionResult<string>> GetConexionBiblioteca()
        {
            try
            {
                _ = await _context.Libros.ToListAsync();
                return Ok("Conectado a la base de datos y a la tabla LIBROS");
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error de conexión con la base de datos y la tabla.");
            }
        }

        //----------- AGREGAR LIBROS -----------//
        [HttpPost("LibroAgregar")]
        public async Task<ActionResult<string>> HandleCreateLibro([FromBody] Libro libro)
        {
            // Validar fecha mínima
            if (libro.FechaPublicacion < new DateTime(1753, 1, 1))
                return BadRequest("La fecha de publicación no puede ser menor a 01/01/1753.");

            // Validar duplicados (mismo nombre y autor)
            if (_context.Libros.Any(l => l.NombreLibro == libro.NombreLibro && l.Autor == libro.Autor))
                return BadRequest("Este libro ya existe en la biblioteca.");

            await _context.Libros.AddAsync(libro);
            var res = await _context.SaveChangesAsync();
            return res == 1
                ? Ok("Se ha ingresado un nuevo libro en la Biblioteca")
                : BadRequest("Error al ingresar nuevo Libro");
        }

        //----------- LISTAR LIBROS -----------//
        [HttpGet("LibrosListar")]
        public async Task<ActionResult<List<Libro>>> ListarLibros()
        {
            var res = await _context.Libros.ToListAsync();
            return res;
        }

        //----------- ACTUALIZAR LIBROS -----------//
        [HttpPut("libro/{id}")]
        public async Task<ActionResult<string>> HandleUpdateLibro([FromRoute] int id, [FromBody] Libro libro)
        {
            if (id != libro.Id)
                return BadRequest("Error al actualizar Libro (ID no coincide)");

            if (libro.FechaPublicacion < new DateTime(1753, 1, 1))
                return BadRequest("La fecha de publicación no puede ser menor a 01/01/1753.");

            // Validar duplicados en actualización (mismo nombre y autor y distinto ID)
            if (_context.Libros.Any(l => l.NombreLibro == libro.NombreLibro &&
                                         l.Autor == libro.Autor &&
                                         l.Id != libro.Id))
                return BadRequest("Otro libro con el mismo nombre y autor ya existe.");

            _context.Entry(libro).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
                return Ok($"Se ha actualizado el libro {libro.NombreLibro}");
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Libros.Any(e => e.Id == id))
                    return NotFound("Libro no encontrado");
                else
                    throw;
            }
        }

        //----------- ELIMINAR LIBROS -----------//
        [HttpDelete("libro/{id}")]
        public async Task<ActionResult<string>> HandleDeleteLibro([FromRoute] int id)
        {
            var find = await _context.Libros.Where(x => x.Id == id).ExecuteDeleteAsync();
            if (find == 1)
                return Ok("Libro eliminado correctamente");
            else
                return BadRequest("Error al eliminar libro");
        }
    }
}
