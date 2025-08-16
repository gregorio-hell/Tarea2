using Microsoft.AspNetCore.Mvc;
using tarea2.Models;
using System.Collections.Generic;
using System.Linq;

namespace tarea2.Controllers
{
    public class MoviesController : Controller
    {
        // Simulación de datos en memoria
        private static List<MovieCategory> categories = new List<MovieCategory>
        {
            new MovieCategory
            {
                Name = "Acción",
                Movies = new List<Movie>
                {
                    new Movie { Id = 1, Title = "Mad Max: Fury Road", Director = "George Miller", Year = 2015, Category = "Acción" },
                    new Movie { Id = 2, Title = "John Wick", Director = "Chad Stahelski", Year = 2014, Category = "Acción" },
                    new Movie { Id = 7, Title = "Misión Imposible: Repercusión", Director = "Christopher McQuarrie", Year = 2018, Category = "Acción" }
                }
            },
            new MovieCategory
            {
                Name = "Comedia",
                Movies = new List<Movie>
                {
                    new Movie { Id = 3, Title = "Superbad", Director = "Greg Mottola", Year = 2007, Category = "Comedia" },
                    new Movie { Id = 4, Title = "The Hangover", Director = "Todd Phillips", Year = 2009, Category = "Comedia" }
                }
            },
            new MovieCategory
            {
                Name = "Drama",
                Movies = new List<Movie>
                {
                    new Movie { Id = 5, Title = "The Shawshank Redemption", Director = "Frank Darabont", Year = 1994, Category = "Drama" },
                    new Movie { Id = 6, Title = "Forrest Gump", Director = "Robert Zemeckis", Year = 1994, Category = "Drama" }
                }
            }
        };

        public IActionResult Index()
        {
            return View(categories);
        }

        public IActionResult List(string category)
        {
            var cat = categories.FirstOrDefault(c => c.Name == category);
            if (cat == null) return NotFound();
            return View(cat);
        }

        [HttpGet]
        public IActionResult Suggest()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Suggest(Movie movie)
        {
            if (!ModelState.IsValid)
                return View(movie);
            // Aquí podrías guardar la sugerencia en una base de datos o lista
            return RedirectToAction("ThankYou");
        }

        public IActionResult ThankYou()
        {
            return View();
        }
    }
}
