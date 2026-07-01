using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieManagerSystem.Data.Data;
using MovieManagerSystem.Model;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MovieManagerSystem.Controllers
{
    public class MoviePortalController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MoviePortalController(ApplicationDbContext dbContext)
        {
            _context = dbContext;
        }

        // List movies on portal
        public async Task<IActionResult> Index(string searchString, int? categoryId)
        {
            var moviesQuery = _context.Movies.Include(m => m.Category).AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                moviesQuery = moviesQuery.Where(s => s.MovieName.Contains(searchString));
            }

            if (categoryId.HasValue)
            {
                moviesQuery = moviesQuery.Where(s => s.CategoryID == categoryId.Value);
            }

            ViewBag.Categories = await _context.Categories.ToListAsync();
            ViewBag.CurrentSearch = searchString;
            ViewBag.CurrentCategory = categoryId;

            var movieList = await moviesQuery.ToListAsync();
            return View(movieList);
        }

        // View movie details and reviews
        public async Task<IActionResult> Details(int id)
        {
            var movie = await _context.Movies
                .Include(m => m.Category)
                .FirstOrDefaultAsync(m => m.MovieID == id);

            if (movie == null)
            {
                return NotFound();
            }

            var reviews = await _context.Reviews
                .Where(r => r.MovieID == id)
                .ToListAsync();

            ViewBag.Reviews = reviews;
            return View(movie);
        }
    }
}
