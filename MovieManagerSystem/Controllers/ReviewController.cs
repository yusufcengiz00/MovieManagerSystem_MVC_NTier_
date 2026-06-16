using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieManagerSystem.Data.Data;
using MovieManagerSystem.Model;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Project1.Controllers
{
    public class ReviewController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReviewController(ApplicationDbContext dbContext)
        {
            _context = dbContext;
        }

        public async Task<IActionResult> Index(string searchString)
        {
            // İlişkili Film (Movie) tablosunu da yükleyerek (Include) sorguyu hazırlıyoruz
            var reviewsQuery = _context.Reviews.Include(r => r.Movie).AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                reviewsQuery = reviewsQuery.Where(s => s.UserName.Contains(searchString));
            }

            ViewBag.CurrentFilter = searchString;

            var reviewList = await reviewsQuery.ToListAsync();
            return View(reviewList);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {

            ViewBag.Movies = await _context.Movies.ToListAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Review review)
        {
            ModelState.Remove("Movie");

            if (ModelState.IsValid)
            {
                _context.Reviews.Add(review);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Movies = await _context.Movies.ToListAsync();
            return View(review);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var review = await _context.Reviews.FirstOrDefaultAsync(r => r.ReviewID == id);
            if (review == null)
            {
                return NotFound();
            }

            ViewBag.Movies = await _context.Movies.ToListAsync();
            return View(review);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Review review)
        {
            ModelState.Remove("Movie");

            if (ModelState.IsValid)
            {
                _context.Reviews.Update(review);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            // Sigorta satırı
            ViewBag.Movies = await _context.Movies.ToListAsync();
            return View(review);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var review = await _context.Reviews.Include(r => r.Movie).FirstOrDefaultAsync(r => r.ReviewID == id);

            if (review == null)
            {
                return NotFound();
            }
            return View(review);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Review review)
        {
            _context.Reviews.Remove(review);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}