using Microsoft.AspNetCore.Mvc;
using net.Models;
using System.Diagnostics;

namespace net.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        // Base de datos simulada
        private static List<Categoria> categorias = new List<Categoria>
        {
            new Categoria
            {
                Id = 1, Nombre = "Acción",
                Peliculas = new List<Pelicula>
                {
                    new Pelicula { Id = 1, Titulo = "Mad Max: Fury Road", Año = 2015 },
                    new Pelicula { Id = 2, Titulo = "John Wick", Año = 2014 }
                }
            },
            new Categoria
            {
                Id = 2, Nombre = "Comedia",
                Peliculas = new List<Pelicula>
                {
                    new Pelicula { Id = 3, Titulo = "Superbad", Año = 2007 },
                    new Pelicula { Id = 4, Titulo = "The Hangover", Año = 2009 }
                }
            },
            new Categoria
            {
                Id = 3, Nombre = "Ciencia Ficción",
                Peliculas = new List<Pelicula>
                {
                    new Pelicula { Id = 5, Titulo = "Interstellar", Año = 2014 },
                    new Pelicula { Id = 6, Titulo = "Inception", Año = 2010 }
                }
            }
        };

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        // 1. Lista de categorías
        public IActionResult Index()
        {
            return View(categorias);
        }

        // 2. Películas de una categoría
        public IActionResult PeliculasPorCategoria(int id)
        {
            var categoria = categorias.FirstOrDefault(c => c.Id == id);
            if (categoria == null)
                return NotFound();

            return View(categoria);
        }

        // 3. Formulario para sugerir película
        [HttpGet]
        public IActionResult Sugerir()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Sugerir(PeliculaSugerida sugerencia)
        {
            if (string.IsNullOrWhiteSpace(sugerencia.Titulo) ||
                string.IsNullOrWhiteSpace(sugerencia.Categoria) ||
                sugerencia.Año <= 0)
            {
                ModelState.AddModelError("", "Todos los campos son obligatorios.");
                return View(sugerencia);
            }

            // Aquí podrías guardar en BD...
            return RedirectToAction("Gracias");
        }

        // 4. Mensaje de agradecimiento
        public IActionResult Gracias()
        {
            return View();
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

