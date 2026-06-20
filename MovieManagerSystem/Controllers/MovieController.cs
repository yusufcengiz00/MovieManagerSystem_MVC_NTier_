using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieManagerSystem.Data.Data;
using MovieManagerSystem.Model;
using MovieManagerSystem.Models;
using OfficeOpenXml;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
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

        // PDF İndirme Butonunun Tetikleyeceği Metot
        [HttpGet]
        public async Task<IActionResult> ExportToPdf()
        {
            // QuestPDF Lisans Hatasını Engellemek İçin:
            QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;

            // 1. Veri tabanından ilişkili kategorisiyle birlikte güncel film listesini asenkron çekelim
            var movies = await _context.Movies.Include(m => m.Category).ToListAsync();

            // 2. QuestPDF ile PDF dökümanını tasarlayalım
            var pdfDocument = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(11).FontFamily("Arial"));

                    // Üst Bilgi (Header)
                    page.Header()
                        .Text("Film Listesi Raporu")
                        .SemiBold().FontSize(20).FontColor(Colors.Blue.Medium);

                    // İçerik (Tablo Oluşturma)
                    page.Content()
                        .PaddingTop(1, Unit.Centimetre)
                        .Table(table =>
                        {
                            // Sütun genişlikleri
                            table.ColumnsDefinition(columns =>
                            {
                                columns.ConstantColumn(50);  // ID
                                columns.RelativeColumn(2);   // Film Adı (Daha geniş)
                                columns.RelativeColumn(1);   // Kategori Adı
                            });

                            // Tablo Başlıkları (Header Row)
                            table.Header(header =>
                            {
                                header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("ID").Bold();
                                header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("Film Adı").Bold();
                                header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("Kategori").Bold();
                            });

                            // Veri Satırları (Döngü ile verileri basıyoruz)
                            foreach (var item in movies)
                            {
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(5).Text(item.MovieID.ToString());
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(5).Text(item.MovieName ?? "");

                                // Kategori boş gelme ihtimaline karşı güvenli bir kontrol ekledik
                                string categoryName = item.Category != null ? item.Category.CategoryName : "-";
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(5).Text(categoryName);
                            }
                        });

                    // Alt Bilgi (Footer)
                    page.Footer()
                        .AlignCenter()
                        .Text(x =>
                        {
                            x.Span("Sayfa ");
                            x.CurrentPageNumber();
                        });
                });
            });

            // 3. PDF'i byte dizisine çevirip tarayıcıya indirtme
            var pdfBytes = pdfDocument.GeneratePdf();
            return File(pdfBytes, "application/pdf", $"Film_Listesi_{DateTime.Now:yyyyMMdd}.pdf");
        }

        // Excel İndirme Butonunun Tetikleyeceği Metot
        [HttpGet]
        public async Task<IActionResult> ExportToExcel()
        {
            ExcelPackage.License.SetNonCommercialPersonal("Backend softito");

            // 2. Veri tabanından güncel listeyi asenkron çekelim
            var movies = await _context.Movies.Include(m => m.Category).ToListAsync();

            // 3. Bellekte (Memory) boş bir Excel dosyası oluştur
            using (var package = new ExcelPackage())
            {
                // Excel içinde "Film Listesi" adında bir sayfa aç
                var worksheet = package.Workbook.Worksheets.Add("Film Listesi");

                // 4. Tablo Başlıkları (1. Satır)
                worksheet.Cells[1, 1].Value = "Film ID";
                worksheet.Cells[1, 2].Value = "Film Adı";
                worksheet.Cells[1, 3].Value = "Kategori";

                // 5. Başlık Satırını Şıklaştır
                using (var range = worksheet.Cells[1, 1, 1, 3]) // 1. satır, 1'den 3. sütuna kadar seç
                {
                    range.Style.Font.Bold = true;
                    range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(41, 128, 185)); // Mavi arka plan
                    range.Style.Font.Color.SetColor(System.Drawing.Color.White); // Beyaz yazı
                    range.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                }

                // 6. Verileri Döngü ile Excel Satırlarına Bas
                int rowNumber = 2; // Veriler 2. satırdan başlayacak
                foreach (var item in movies)
                {
                    worksheet.Cells[rowNumber, 1].Value = item.MovieID;
                    worksheet.Cells[rowNumber, 2].Value = item.MovieName;
                    worksheet.Cells[rowNumber, 3].Value = item.Category != null ? item.Category.CategoryName : "-";

                    rowNumber++;
                }

                // 7. Sütun genişliklerini içeriğe göre otomatik ayarla
                if (worksheet.Dimension != null)
                {
                    worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
                }

                // 8. Excel dosyasını byte dizisine çevirip tarayıcıya fırlat
                var fileBytes = package.GetAsByteArray();
                string fileName = $"Film_Listesi_{DateTime.Now:yyyyMMdd}.xlsx";

                return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }
        }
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

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.Categories = await _context.Categories.ToListAsync();
            return View();
        }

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

            ViewBag.Categories = await _context.Categories.ToListAsync();
            return View(movie);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var movie = await _context.Movies.FindAsync(id);
            if (movie == null)
            {
                return NotFound();
            }

            ViewBag.Categories = await _context.Categories.ToListAsync();
            return View(movie);
        }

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

            ViewBag.Categories = await _context.Categories.ToListAsync();
            return View(movie);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var movie = await _context.Movies.Include(m => m.Category).FirstOrDefaultAsync(m => m.MovieID == id);

            if (movie == null)
            {
                return NotFound();
            }
            return View(movie);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Movie movie)
        {
            _context.Movies.Remove(movie);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}