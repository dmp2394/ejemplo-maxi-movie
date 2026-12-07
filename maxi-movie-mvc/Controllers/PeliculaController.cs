
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using maxi_movie_mvc.Models;
using maxi_movie_mvc.Data;
using Microsoft.AspNetCore.Mvc.Rendering;

public class PeliculaController : Controller
{
    private readonly MovieDbContext _context;

    public PeliculaController(MovieDbContext context)
    {
        _context = context;
    }

    // GET: PELICULAS
    public async Task<IActionResult> Index()
    {
        return View(await _context.Peliculas
            .Include(m => m.Genero)
            .Include(m => m.Plataforma)
            .ToListAsync());
    }

    // GET: PELICULAS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var pelicula = await _context.Peliculas
            .Include(m => m.Genero)
            .Include(m => m.Plataforma)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (pelicula == null)
        {
            return NotFound();
        }

        return View(pelicula);
    }

    // GET: PELICULAS/Create
    public async Task<IActionResult> Create()
    {
        await CargarListasAsync();
        return View();
    }

    // POST: PELICULAS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Titulo,FechaLanzamiento,MinutosDuracion,Sinopsis,PosterUrlPortada,GeneroId,PlataformaId")] Pelicula pelicula)
    {
        if (ModelState.IsValid)
        {
            _context.Add(pelicula);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        await CargarListasAsync(pelicula.GeneroId, pelicula.PlataformaId);
        return View(pelicula);
    }

    // GET: PELICULAS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var pelicula = await _context.Peliculas.FindAsync(id);
        if (pelicula == null)
        {
            return NotFound();
        }
        await CargarListasAsync(pelicula.GeneroId, pelicula.PlataformaId);
        return View(pelicula);
    }

    // POST: PELICULAS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Titulo,FechaLanzamiento,MinutosDuracion,Sinopsis,PosterUrlPortada,GeneroId,PlataformaId")] Pelicula pelicula)
    {
        if (id != pelicula.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(pelicula);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PeliculaExists(pelicula.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        await CargarListasAsync(pelicula.GeneroId, pelicula.PlataformaId);
        return View(pelicula);
    }

    // GET: PELICULAS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var pelicula = await _context.Peliculas
            .Include(m => m.Genero)
            .Include(m => m.Plataforma)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (pelicula == null)
        {
            return NotFound();
        }

        return View(pelicula);
    }

    // POST: PELICULAS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var pelicula = await _context.Peliculas.FindAsync(id);
        if (pelicula != null)
        {
            _context.Peliculas.Remove(pelicula);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private async Task CargarListasAsync(int? generoId = null, int? plataformaId = null)
    {
        ViewBag.Generos = new SelectList(
            await _context.Generos.OrderBy(g => g.Descripcion).ToListAsync(),
            "Id",
            "Descripcion",
            generoId);
        ViewBag.Plataformas = new SelectList(
            await _context.Plataformas.OrderBy(p => p.Nombre).ToListAsync(),
            "Id",
            "Nombre",
            plataformaId);
    }

    private bool PeliculaExists(int? id)
    {
        return _context.Peliculas.Any(e => e.Id == id);
    }
}
