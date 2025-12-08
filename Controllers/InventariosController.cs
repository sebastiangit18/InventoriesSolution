// Controllers/InventariosController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InventoriesSolution.Data;
using InventoriesSolution.Models;
using Microsoft.AspNetCore.Mvc.Rendering;


namespace InventoriesSolution.Controllers
{
    [Authorize] // Solo usuarios autenticados
    public class InventariosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public InventariosController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Inventarios
        public async Task<IActionResult> Index()
        {
            var inventarios = _context.Inventarios
                .Include(i => i.Usuario)
                .OrderByDescending(i => i.Fecha);
            return View(await inventarios.ToListAsync());
        }

        // GET: Inventarios/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var inventario = await _context.Inventarios
                .Include(i => i.Usuario)
                .FirstOrDefaultAsync(m => m.IdCodigo == id);

            if (inventario == null) return NotFound();

            return View(inventario);
        }

        // GET: Inventarios/Create
        public IActionResult Create()
        {
            ViewBag.ID_usuario = new SelectList(_context.Usuarios.Where(u => u.Activo), "IdUsuario", "Nombre");
            return View();
        }

        // POST: Inventarios/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdUsuario,Stock,Precio,Nombre_producto,Marca_producto,Cantidad,Descripcion,Nombre")] Inventario inventario)
        {
            if (ModelState.IsValid)
            {
                inventario.Fecha = DateTime.Now;
                inventario.Activo = true;
                _context.Add(inventario);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Producto agregado al inventario correctamente.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.ID_usuario = new SelectList(_context.Usuarios.Where(u => u.Activo), "IdUsuario", "Nombre", inventario.IdUsuario);
            return View(inventario);
        }

        // GET: Inventarios/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var inventario = await _context.Inventarios.FindAsync(id);
            if (inventario == null) return NotFound();

            ViewBag.ID_usuario = new SelectList(_context.Usuarios.Where(u => u.Activo), "IdUsuario", "Nombre", inventario.IdUsuario);
            return View(inventario);
        }

        // POST: Inventarios/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdCodigo,IdUsuario,Fecha,Stock,Precio,Nombre_producto,Marca_producto,Cantidad,Descripcion,FechaActualizacion,Nombre,Activo")] Inventario inventario)
        {
            if (id != inventario.IdCodigo) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    inventario.FechaActualizacion = DateTime.Now;
                    _context.Update(inventario);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Producto actualizado correctamente.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!InventarioExists(inventario.IdCodigo))
                        return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }

            ViewBag.ID_usuario = new SelectList(_context.Usuarios.Where(u => u.Activo), "IdUsuario", "Nombre", inventario.IdUsuario);
            return View(inventario);
        }

        // GET: Inventarios/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var inventario = await _context.Inventarios
                .Include(i => i.Usuario)
                .FirstOrDefaultAsync(m => m.IdCodigo == id);

            if (inventario == null) return NotFound();

            return View(inventario);
        }

        // POST: Inventarios/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var inventario = await _context.Inventarios.FindAsync(id);
            if (inventario != null)
            {
                // Borrado lógico
                inventario.Activo = false;
                inventario.FechaActualizacion = DateTime.Now;
                await _context.SaveChangesAsync();
                TempData["Success"] = "Producto eliminado (desactivado) correctamente.";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool InventarioExists(int id)
        {
            return _context.Inventarios.Any(e => e.IdCodigo == id);
        }
    }
}