using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal_AriasJonaikel.Data;
using ProyectoFinal_AriasJonaikel.Models;

public class MatriculasController : Controller
{
    private readonly ApplicationDbContext _context;

    public MatriculasController(ApplicationDbContext context)
    {
        _context = context;
    }

    // INDEX
    public async Task<IActionResult> Index()
    {
        var matriculas = _context.Matriculas
            .Include(m => m.Estudiante)
            .Include(m => m.Curso);

        return View(await matriculas.ToListAsync());
    }

    // DETAILS
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
            return NotFound();

        var matricula = await _context.Matriculas
            .Include(m => m.Estudiante)
            .Include(m => m.Curso)
            .FirstOrDefaultAsync(m => m.IdMatricula == id);

        if (matricula == null)
            return NotFound();

        return View(matricula);
    }

    // CREATE GET
    public IActionResult Create()
    {
        ViewBag.EstudianteId = new SelectList(_context.Estudiantes, "IdEstudiante", "Nombre");
        ViewBag.IdCurso = new SelectList(_context.Cursos, "IdCurso", "Nombre");

        return View();
    }

    // CREATE POST
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Matricula matricula)
    {
        if (ModelState.IsValid)
        {
            _context.Add(matricula);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        ViewBag.EstudianteId = new SelectList(_context.Estudiantes, "IdEstudiante", "Nombre", matricula.EstudianteId);
        ViewBag.IdCurso = new SelectList(_context.Cursos, "IdCurso", "Nombre", matricula.IdCurso);

        return View(matricula);
    }

    // EDIT GET
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
            return NotFound();

        var matricula = await _context.Matriculas.FindAsync(id);

        if (matricula == null)
            return NotFound();

        ViewBag.EstudianteId = new SelectList(_context.Estudiantes, "IdEstudiante", "Nombre", matricula.EstudianteId);
        ViewBag.IdCurso = new SelectList(_context.Cursos, "IdCurso", "Nombre", matricula.IdCurso);

        return View(matricula);
    }

    // EDIT POST
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Matricula matricula)
    {
        if (id != matricula.IdMatricula)
            return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(matricula);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MatriculaExists(matricula.IdMatricula))
                    return NotFound();

                throw;
            }
        }

        ViewBag.EstudianteId = new SelectList(_context.Estudiantes, "IdEstudiante", "Nombre", matricula.EstudianteId);
        ViewBag.IdCurso = new SelectList(_context.Cursos, "IdCurso", "Nombre", matricula.IdCurso);

        return View(matricula);
    }

    // DELETE GET
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
            return NotFound();

        var matricula = await _context.Matriculas
            .Include(m => m.Estudiante)
            .Include(m => m.Curso)
            .FirstOrDefaultAsync(m => m.IdMatricula == id);

        if (matricula == null)
            return NotFound();

        return View(matricula);
    }

    // DELETE POST
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var matricula = await _context.Matriculas.FindAsync(id);

        if (matricula != null)
        {
            _context.Matriculas.Remove(matricula);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private bool MatriculaExists(int id)
    {
        return _context.Matriculas.Any(e => e.IdMatricula == id);
    }
}