using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieManagerSystem.Data.Data;
using MovieManagerSystem.Models;
using System.Linq;
using System.Threading.Tasks;

namespace MovieManagerSystem.Controllers
{
    public class ReportController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReportController(ApplicationDbContext dbContext)
        {
            _context = dbContext;
        }

        public async Task<IActionResult> Index()
        {
            var model = new ReportViewModel();

            // 1. SORGU (Join - 3 Tablo Birlikte): Tüm yorumlar, ait olduğu film ve o filmin kategorisi
            model.DetailedReviews = await (from r in _context.Reviews
                                           join m in _context.Movies on r.MovieID equals m.MovieID
                                           join c in _context.Categories on m.CategoryID equals c.CategoryID
                                           select new ReviewMovieCategoryDto
                                           {
                                               UserName = r.UserName,
                                               Comment = r.Comment,
                                               Rating = r.Rating,
                                               MovieName = m.MovieName,
                                               CategoryName = c.CategoryName
                                           }).ToListAsync();

            // 2. SORGU (Join): IMDB Puanı 8.0 ve üzeri olan en popüler filmlere yapılmış yorumlar
            model.TopMovieReviews = await (from r in _context.Reviews
                                           join m in _context.Movies on r.MovieID equals m.MovieID
                                           where m.MoviePoint >= 8.0
                                           select new TopMovieReviewDto
                                           {
                                               MovieName = m.MovieName,
                                               MoviePoint = m.MoviePoint,
                                               UserName = r.UserName,
                                               Comment = r.Comment
                                           }).ToListAsync();

            // 3. SORGU (Join): "IMAX" veya "3D" formatındaki (MovieType) filmlere yazılan incelemeler
            model.TypeReviews = await (from r in _context.Reviews
                                       join m in _context.Movies on r.MovieID equals m.MovieID
                                       where m.MovieType.Contains("IMAX") || m.MovieType.Contains("3D")
                                       select new TypeSpecificReviewDto
                                       {
                                           MovieName = m.MovieName,
                                           MovieType = m.MovieType,
                                           UserName = r.UserName,
                                           Comment = r.Comment
                                       }).ToListAsync();

            // 4. SORGU (Join + Group By): Kategori adına göre gruplayıp kullanıcıların verdiği ortalama puanı hesaplama
            model.CategoryAverageRatings = await (from r in _context.Reviews
                                                  join m in _context.Movies on r.MovieID equals m.MovieID
                                                  join c in _context.Categories on m.CategoryID equals c.CategoryID
                                                  group r by c.CategoryName into g
                                                  select new CategoryRatingDto
                                                  {
                                                      CategoryName = g.Key,
                                                      AverageRating = System.Math.Round(g.Average(x => x.Rating), 1),
                                                      TotalReviews = g.Count()
                                                  }).ToListAsync();

            // 5. SORGU (Serbest İstatistikler): Sistem geneli özet metrikler
            model.TotalMovies = await _context.Movies.CountAsync();
            model.TotalCategories = await _context.Categories.CountAsync();
            model.TotalReviewsCount = await _context.Reviews.CountAsync();
            model.GeneralAverageRating = model.TotalReviewsCount > 0
                ? System.Math.Round(await _context.Reviews.AverageAsync(x => x.Rating), 1)
                : 0;

            return View(model);
        }
    }
}