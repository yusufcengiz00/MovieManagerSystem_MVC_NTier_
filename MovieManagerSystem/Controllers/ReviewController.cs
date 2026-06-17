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

        // GET: Review/Index
        public async Task<IActionResult> Index(string searchString)
        {
            // İlişkili Film (Movie) tablosunu da yükleyerek (Include) sorguyu hazırlıyoruz
            var reviewsQuery = _context.Reviews.Include(r => r.Movie).AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                reviewsQuery = reviewsQuery.Where(s => s.UserName.Contains(searchString));
            }

            ViewBag.CurrentFilter = searchString;

            // Yarım kalan asenkron listeleme hatasını düzelttik
            var reviewList = await reviewsQuery.ToListAsync();
            return View(reviewList);
        }

        // GET: Review/Create
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            // 🔥 KRİTİK ÇÖZÜM: Yorum eklerken Foreign Key hatası almamak için 
            // Dropdown'a doldurulacak filmleri asenkron çekiyoruz.
            ViewBag.Movies = await _context.Movies.ToListAsync();
            return View();
        }

        // POST: Review/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Review review)
        {
            // .NET'in ilişkili Movie nesnesini boş görüp IsValid=false yapmasını engelliyoruz
            ModelState.Remove("Movie");

            if (ModelState.IsValid)
            {
                _context.Reviews.Add(review);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            // 💡 SİGORTA: Model geçersiz çıkarsa dropdown patlamasın diye filmleri tekrar dolduruyoruz
            ViewBag.Movies = await _context.Movies.ToListAsync();
            return View(review);
        }

        // GET: Review/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            // Büyük harfli ReviewID alanına göre arama yapıyoruz
            var review = await _context.Reviews.FirstOrDefaultAsync(r => r.ReviewID == id);
            if (review == null)
            {
                return NotFound();
            }

            // Düzenleme sayfasındaki Film seçim dropdown'ını besliyoruz
            ViewBag.Movies = await _context.Movies.ToListAsync();
            return View(review);
        }

        // POST: Review/Edit/5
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

        // GET: Review/Delete/5
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            // Silme ekranında hangi filme ait olduğunu göstermek için Include kullandık
            var review = await _context.Reviews.Include(r => r.Movie).FirstOrDefaultAsync(r => r.ReviewID == id);

            if (review == null)
            {
                return NotFound();
            }
            return View(review);
        }

        // POST: Review/Delete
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