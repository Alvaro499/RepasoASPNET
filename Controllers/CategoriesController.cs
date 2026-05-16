using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PruebaASPNET.Infrastructure;
using PruebaASPNET.Models;


/*

ControllerBase vs Controller:

ControllerBase: Es la que estamos usando. Está diseñada para Web APIs. 
Tiene todo lo necesario para manejar HTTP, devolver estados como Ok(), 
NotFound() o BadRequest(), pero no tiene soporte para Vistas HTML. 
Es más ligera.

Controller: (La que hereda de la anterior) Se usa para sitios web tradicionales (MVC).
Incluye soporte para renderizar archivos .cshtml (Vistas Razor).

 */

namespace PruebaASPNET.Controllers
{
    [Route("api/categories")]
    [ApiController]


    public class CategoriesController : ControllerBase
    {
        private readonly AppDbContext _context;
        public CategoriesController(AppDbContext context)
        {
            _context = context;
        }

        //GET: api / categories
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Category>>> GetCategories()
        {
            // ToListAsync() ejecuta la consulta y trae los datos a memoria (necesario).
            // Devolvemos IEnumerable<T> (interfaz más restringida) para exponer solo lectura, no modificaciones.
            return await _context.Categories.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Category>> GetCategory(int id)
        {
            var category = await _context.Categories.FindAsync(id);

            if (category == null) return NotFound();
            return category;
        }

        // POST: api/categories
        [HttpPost]
        public async Task<ActionResult<Category>> PostCategory(Category category)
        {
            _context.Categories.Add(category); // sin await por ser operacion de memoria
            await _context.SaveChangesAsync(); // tiene await porque ejecuta comandos SQL
            return CreatedAtAction(nameof(GetCategory), new { id = category.Id }, category);

            //return Ok(category);   // ✅ más simple, solo devuelve 200 OK
        }

    }
}




/*
 
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PruebaASPNET.Infrastructure;
using PruebaASPNET.Models;

namespace PruebaASPNET.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CategoriesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/categories
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Category>>> GetCategories()
        {
            return await _context.Categories.ToListAsync();
        }

        // GET: api/categories/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Category>> GetCategory(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null) return NotFound();
            return category;
        }

        // POST: api/categories
        [HttpPost]
        public async Task<ActionResult<Category>> PostCategory(Category category)
        {
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetCategory), new { id = category.Id }, category);
        }

        // PUT: api/categories/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCategory(int id, Category category)
        {
            if (id != category.Id) return BadRequest();
            _context.Entry(category).State = EntityState.Modified;
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CategoryExists(id)) return NotFound();
                throw;
            }
            return NoContent();
        }

        // DELETE: api/categories/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null) return NotFound();
            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private bool CategoryExists(int id)
        {
            return _context.Categories.Any(e => e.Id == id);
        }
    }
} 

 */