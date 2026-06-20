using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieManagerSystem.Data.Data;
using MovieManagerSystem.Model;
using OfficeOpenXml;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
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
        [HttpGet]
        public async Task<IActionResult> ExportToPdf()
        {
            QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;

            var reviews = await _context.Reviews.Include(r => r.Movie).ToListAsync();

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
                        .Text("Film Yorumları Raporu")
                        .SemiBold().FontSize(20).FontColor(Colors.Blue.Medium);

                    // İçerik (Tablo Oluşturma)
                    page.Content()
                        .PaddingTop(1, Unit.Centimetre)
                        .Table(table =>
                        {

                            table.ColumnsDefinition(columns =>
                            {
                                columns.ConstantColumn(50);  // ID
                                columns.RelativeColumn(1);   // Kullanıcı Adı
                                columns.RelativeColumn(1);   // Film Adı
                                columns.RelativeColumn(2);   // Yorum İçeriği (Daha geniş)
                            });

                            table.Header(header =>
                            {
                                header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("ID").Bold();
                                header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("Kullanıcı").Bold();
                                header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("Film").Bold();
                                header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("Yorum").Bold();
                            });

                            foreach (var item in reviews)
                            {
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(5).Text(item.ReviewID.ToString());
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(5).Text(item.UserName ?? "");

                                // İlişkili film tablosundan film adını güvenli bir şekilde çekiyoruz
                                string movieName = item.Movie != null ? item.Movie.MovieName : "-";
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(5).Text(movieName);

                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(5).Text(item.Comment ?? "");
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
            return File(pdfBytes, "application/pdf", $"Yorum_Listesi_{DateTime.Now:yyyyMMdd}.pdf");
        }

        // Excel İndirme Butonunun Tetikleyeceği Metot
        [HttpGet]
        public async Task<IActionResult> ExportToExcel()
        {
            ExcelPackage.License.SetNonCommercialPersonal("Backend softito");

            var reviews = await _context.Reviews.Include(r => r.Movie).ToListAsync();

            using (var package = new ExcelPackage())
            {
                // Excel içinde "Yorum Listesi" adında bir sayfa aç
                var worksheet = package.Workbook.Worksheets.Add("Yorum Listesi");

                worksheet.Cells[1, 1].Value = "Yorum ID";
                worksheet.Cells[1, 2].Value = "Kullanıcı Adı";
                worksheet.Cells[1, 3].Value = "Film Adı";
                worksheet.Cells[1, 4].Value = "Yorum";

                using (var range = worksheet.Cells[1, 1, 1, 4]) // 1. satır, 1'den 4. sütuna kadar seç
                {
                    range.Style.Font.Bold = true;
                    range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(41, 128, 185)); // Mavi arka plan
                    range.Style.Font.Color.SetColor(System.Drawing.Color.White); // Beyaz yazı
                    range.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                }

                // Verileri Döngü ile Excel Satırlarına Basın
                int rowNumber = 2; // Veriler 2. satırdan başlayacak
                foreach (var item in reviews)
                {
                    worksheet.Cells[rowNumber, 1].Value = item.ReviewID;
                    worksheet.Cells[rowNumber, 2].Value = item.UserName;
                    worksheet.Cells[rowNumber, 3].Value = item.Movie != null ? item.Movie.MovieName : "-";
                    worksheet.Cells[rowNumber, 4].Value = item.Comment; // Kendi modelindeki yorum metni alanıyla (örn: CommentText) eşleştir.

                    rowNumber++;
                }

                // Sütun genişliklerini içeriğe göre otomatik ayarla
                if (worksheet.Dimension != null)
                {
                    worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
                }

                //  Excel dosyasını byte dizisine çevirip tarayıcıya fırlat
                var fileBytes = package.GetAsByteArray();
                string fileName = $"Yorum_Listesi_{DateTime.Now:yyyyMMdd}.xlsx";

                return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }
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