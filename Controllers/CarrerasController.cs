using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal_AriasJonaikel.Data;
using ProyectoFinal_AriasJonaikel.Models;

public class CarrerasController : Controller
{
    private readonly ApplicationDbContext _context;

    public CarrerasController(ApplicationDbContext context)
    {
        _context = context;
    }

    // INDEX
    public async Task<IActionResult> Index()
    {
        return View(await _context.Carreras.ToListAsync());
    }

    // DETAILS
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var carrera = await _context.Carreras
            .FirstOrDefaultAsync(m => m.IdCarrera == id);

        if (carrera == null) return NotFound();

        return View(carrera);
    }

    // CREATE GET
    public IActionResult Create()
    {
        return View();
    }

    // CREATE POST
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Carrera carrera)
    {
        if (ModelState.IsValid)
        {
            _context.Add(carrera);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(carrera);
    }

    // EDIT GET
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var carrera = await _context.Carreras.FindAsync(id);

        if (carrera == null) return NotFound();

        return View(carrera);
    }

    // EDIT POST
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Carrera carrera)
    {
        if (id != carrera.IdCarrera) return NotFound();

        if (ModelState.IsValid)
        {
            _context.Update(carrera);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        return View(carrera);
    }

    // DELETE GET
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var carrera = await _context.Carreras
            .FirstOrDefaultAsync(m => m.IdCarrera == id);

        if (carrera == null) return NotFound();

        return View(carrera);
    }

    // DELETE POST
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var carrera = await _context.Carreras.FindAsync(id);

        if (carrera != null)
        {
            _context.Carreras.Remove(carrera);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private bool CarreraExists(int id)
    {
        return _context.Carreras.Any(e => e.IdCarrera == id);
    }
}