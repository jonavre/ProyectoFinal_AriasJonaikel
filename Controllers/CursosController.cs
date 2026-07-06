using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal_AriasJonaikel.Data;
using ProyectoFinal_AriasJonaikel.Models;

public class CursosController : Controller
{
    private readonly ApplicationDbContext _context;

    public CursosController(ApplicationDbContext context)
    {
        _context = context;
    }

    // INDEX
    public async Task<IActionResult> Index()
    {
        var cursos = _context.Cursos.Include(c => c.Carrera);
        return View(await cursos.ToListAsync());
    }

    // DETAILS
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var curso = await _context.Cursos
            .Include(c => c.Carrera)
            .FirstOrDefaultAsync(m => m.IdCurso == id);

        if (curso == null) return NotFound();

        return View(curso);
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
    public async Task<IActionResult> Create(Curso curso)
    {
        if (ModelState.IsValid)
        {
            _context.Add(curso);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        ViewBag.IdCarrera = new SelectList(_context.Carreras, "IdCarrera", "Nombre", curso.IdCarrera);
        return View(curso);
    }

    // EDIT GET
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var curso = await _context.Cursos.FindAsync(id);
        if (curso == null) return NotFound();

        ViewBag.IdCarrera = new SelectList(_context.Carreras, "IdCarrera", "Nombre", curso.IdCarrera);
        return View(curso);
    }

    // EDIT POST
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Curso curso)
    {
        if (id != curso.IdCurso) return NotFound();

        if (ModelState.IsValid)
        {
            _context.Update(curso);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        ViewBag.IdCarrera = new SelectList(_context.Carreras, "IdCarrera", "Nombre", curso.IdCarrera);
        return View(curso);
    }

    // DELETE GET
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var curso = await _context.Cursos
            .Include(c => c.Carrera)
            .FirstOrDefaultAsync(m => m.IdCurso == id);

        if (curso == null) return NotFound();

        return View(curso);
    }

    // DELETE POST
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var curso = await _context.Cursos.FindAsync(id);

        if (curso != null)
        {
            _context.Cursos.Remove(curso);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private bool CursoExists(int id)
    {
        return _context.Cursos.Any(e => e.IdCurso == id);
    }
}