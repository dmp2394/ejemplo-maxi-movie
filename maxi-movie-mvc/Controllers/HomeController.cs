using maxi_movie_mvc.Data;
using maxi_movie_mvc.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Diagnostics;

namespace maxi_movie_mvc.Controllers
{
    public class HomeController : Controller
    {
        const int PELICULAS_POR_PAGINA = 8;
        private readonly MovieDbContext _context;

        public HomeController(MovieDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int pagina = 1, string txtBusqueda = "", int generoId = 0, int plataformaId = 0)
        {
            if (pagina < 1) pagina = 1;

            var consulta = _context.Peliculas.AsQueryable();
            if (!txtBusqueda.IsNullOrEmpty())
            {
                consulta = consulta.Where(p => p.Titulo.Contains(txtBusqueda));
            }

            if (generoId > 0)
            {
                consulta = consulta.Where(p => p.GeneroId == generoId);
            }

            if (plataformaId > 0)
            {
                consulta = consulta.Where(p => p.PlataformaId == plataformaId);
            }


            int total = await consulta.CountAsync();
            var peliculas = await consulta
                .OrderBy(p => p.Id)
                .Skip((pagina - 1) * PELICULAS_POR_PAGINA)
                .Take(PELICULAS_POR_PAGINA)
                .ToListAsync();

            ViewBag.Pagina = pagina;
            ViewBag.TotalPaginas = (int)Math.Ceiling(total / (double)PELICULAS_POR_PAGINA);
            ViewBag.TxtBusqueda = txtBusqueda;

            ViewBag.PlataformaId = plataformaId;
            ViewBag.Plataformas = new SelectList(await ObtenerPlataformasAsync(), "Id", "Nombre", plataformaId);
            ViewBag.GeneroId = generoId;
            ViewBag.Generos = new SelectList(await ObtenerGenerosAsync(), "Id", "Descripcion", generoId);

            return View(peliculas);
        }

        private async Task<List<Plataforma>> ObtenerPlataformasAsync()
        {
            List<Plataforma> plataformas = await _context.Plataformas.OrderBy(p => p.Nombre).ToListAsync();
            plataformas.Insert(0, new Plataforma { Id = 0, Nombre = "Plataformas" });

            return plataformas;
        }

        private async Task<List<Genero>> ObtenerGenerosAsync()
        {
            List<Genero> generos = await _context.Generos.OrderBy(p => p.Descripcion).ToListAsync();
            generos.Insert(0, new Genero { Id = 0, Descripcion = "Géneros" });

            return generos;
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
