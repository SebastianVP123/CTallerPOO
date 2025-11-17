
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sebastian_Valencia_Perez.Data;
using Sebastian_Valencia_Perez.Models;

namespace Sebastian_Valencia_Perez.Controllers
{
    public class ProductoController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProductoController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: ProductoController
        public async Task<IActionResult> Index()
        {
            var listaProductos = await _context.Productos.ToListAsync();
            return View(listaProductos);
        }

        // GET: ProductoController/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id is null) return NotFound();

            var producto = await _context.Productos
                .FirstOrDefaultAsync(p => p.Id == id.Value);

            if (producto is null) return NotFound();

            return View(producto);
        }

        // GET: ProductoController/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: ProductoController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Producto producto)
        {
            if (!ModelState.IsValid)
                return View(producto);

            _context.Add(producto);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: ProductoController/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id is null) return NotFound();

            var producto = await _context.Productos.FindAsync(id.Value);
            if (producto is null) return NotFound();

            return View(producto);
        }

        // POST: ProductoController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Producto producto)
        {
            if (id != producto.Id) return NotFound();
            if (!ModelState.IsValid) return View(producto);

            try
            {
                _context.Update(producto);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ProductoExists(producto.Id))
                    return NotFound();

                throw;
            }
        }

        // GET: ProductoController/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id is null) return NotFound();

            var producto = await _context.Productos
                .FirstOrDefaultAsync(p => p.Id == id.Value);

            if (producto is null) return NotFound();

            return View(producto);
        }

        // POST: ProductoController/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var producto = await _context.Productos.FindAsync(id);
            if (producto != null)
            {
                _context.Productos.Remove(producto);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool ProductoExists(int id)
        {
            return _context.Productos.Any(e => e.Id == id);
        }
    }
}
