using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieManagerSystem.Data.Data;
using MovieManagerSystem.Model;
using MovieManagerSystem.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Project1.Controllers
{
    public class MovieController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MovieController(ApplicationDbContext dbContext)
        {
            _context = dbContext;
        }

        // GET: Movie/Index
        public async Task<IActionResult> Index(string searchString)
        {
            // İlişkili kategori tablosunu da yükleyerek (Include) sorguyu hazırlıyoruz
            var moviesQuery = _context.Movies.Include(a => a.Category).AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                moviesQuery = moviesQuery.Where(s => s.MovieName.Contains(searchString));
            }

            ViewBag.CurrentFilter = searchString;

            // Asenkron listeleme performansı artırır
            var movieList = await moviesQuery.ToListAsync();
            return View(movieList);
        }

        // GET: Movie/Create
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            // 🔥 KRİTİK DÜZELTME: Eskiden _context.Movies çekiliyordu, Kategorileri getirecek şekilde düzeltildi.
            ViewBag.Categories = await _context.Categories.ToListAsync();
            return View();
        }

        // POST: Movie/Create
        [HttpPost]
        [ValidateAntiForgeryToken] // Güvenlik için CSRF koruması ekledik
        public async Task<IActionResult> Create(Movie movie)
        {
            if (ModelState.IsValid)
            {
                _context.Movies.Add(movie);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            // 💡 SİGORTA: Eğer formda eksik/yanlış alan varsa ve sayfa post işleminden geri dönerse 
            // dropdown listesi patlamasın diye Kategorileri BURADA DA yeniden dolduruyoruz!
            ViewBag.Categories = await _context.Categories.ToListAsync();
            return View(movie);
        }

        // GET: Movie/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var movie = await _context.Movies.FindAsync(id);
            if (movie == null)
            {
                return NotFound();
            }

            // Düzenleme sayfasındaki dropdown'ı besliyoruz
            ViewBag.Categories = await _context.Categories.ToListAsync();
            return View(movie);
        }

        // POST: Movie/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Movie movie)
        {
            if (ModelState.IsValid)
            {
                _context.Movies.Update(movie);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            // Form doğrulanamadıysa dropdown'ın çökmesini önlemek için sigorta satırı
            ViewBag.Categories = await _context.Categories.ToListAsync();
            return View(movie);
        }

        // GET: Movie/Delete/5
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            // Silme ekranında hangi kategoriyi sileceğimizi göstermek isteyebiliriz, o yüzden Include ekledik
            var movie = await _context.Movies.Include(m => m.Category).FirstOrDefaultAsync(m => m.MovieID == id);

            if (movie == null)
            {
                return NotFound();
            }
            return View(movie);
        }

        // POST: Movie/Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Movie movie)
        {
            // Gönderilen nesne veritabanından tamamen temizlenir
            _context.Movies.Remove(movie);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}