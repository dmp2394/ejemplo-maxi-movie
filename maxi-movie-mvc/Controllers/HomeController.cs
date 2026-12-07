using maxi_movie_mvc.Data;
using maxi_movie_mvc.Models;
using Microsoft.AspNetCore.Mvc;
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

        public async Task<IActionResult> Index(int pagina = 1, string txtBusqueda = "")
        {
            if (pagina < 1) pagina = 1;

            var consulta = _context.Peliculas.AsQueryable();
            if (!txtBusqueda.IsNullOrEmpty())
            {
                consulta = consulta.Where(p => p.Titulo.Contains(txtBusqueda));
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

            return View(peliculas);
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
