using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal_AriasJonaikel.Data;
using ProyectoFinal_AriasJonaikel.Models;

public class EstudiantesController : Controller
{
    private readonly ApplicationDbContext _context;

    public EstudiantesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // INDEX
    public async Task<IActionResult> Index()
    {
        var estudiantes = _context.Estudiantes
            .Include(e => e.Carrera);

        return View(await estudiantes.ToListAsync());
    }

    // DETAILS
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
            return NotFound();

        var estudiante = await _context.Estudiantes
            .Include(e => e.Carrera)
            .FirstOrDefaultAsync(m => m.IdEstudiante == id);

        if (estudiante == null)
            return NotFound();

        return View(estudiante);
    }

    // CREATE GET
    public IActionResult Create()
    {
        ViewBag.IdCarrera = new SelectList(_context.Carreras, "IdCarrera", "Nombre");
        return View();
    }

    // CREATE POST
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Estudiante estudiante)
    {
        if (ModelState.IsValid)
        {
            _context.Add(estudiante);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        ViewBag.IdCarrera = new SelectList(_context.Carreras, "IdCarrera", "Nombre", estudiante.IdCarrera);
        return View(estudiante);
    }

    // EDIT GET
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
            return NotFound();

        var estudiante = await _context.Estudiantes.FindAsync(id);

        if (estudiante == null)
            return NotFound();

        ViewBag.IdCarrera = new SelectList(_context.Carreras, "IdCarrera", "Nombre", estudiante.IdCarrera);

        return View(estudiante);
    }

    // EDIT POST
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Estudiante estudiante)
    {
        if (id != estudiante.IdEstudiante)
            return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(estudiante);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EstudianteExists(estudiante.IdEstudiante))
                    return NotFound();

                throw;
            }
        }

        ViewBag.IdCarrera = new SelectList(_context.Carreras, "IdCarrera", "Nombre", estudiante.IdCarrera);
        return View(estudiante);
    }

    // DELETE GET
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
            return NotFound();

        var estudiante = await _context.Estudiantes
            .Include(e => e.Carrera)
            .FirstOrDefaultAsync(m => m.IdEstudiante == id);

        if (estudiante == null)
            return NotFound();

        return View(estudiante);
    }

    // DELETE POST
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var estudiante = await _context.Estudiantes.FindAsync(id);

        if (estudiante != null)
        {
            _context.Estudiantes.Remove(estudiante);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private bool EstudianteExists(int id)
    {
        return _context.Estudiantes.Any(e => e.IdEstudiante == id);
    }
}