using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieManagerSystem.Data.Data;
using MovieManagerSystem.Models;
using OfficeOpenXml;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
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

        [HttpGet]
        public async Task<IActionResult> ExportToPdf()
        {
            QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;

            var detailedReviews = await (from r in _context.Reviews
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

            var categoryAverages = await (from r in _context.Reviews
                                          join m in _context.Movies on r.MovieID equals m.MovieID
                                          join c in _context.Categories on m.CategoryID equals c.CategoryID
                                          group r by c.CategoryName into g
                                          select new CategoryRatingDto
                                          {
                                              CategoryName = g.Key,
                                              AverageRating = System.Math.Round(g.Average(x => x.Rating), 1),
                                              TotalReviews = g.Count()
                                          }).ToListAsync();

            // 2. QuestPDF ile Çoklu Rapor Tasarımı
            var pdfDocument = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(1.5f, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(10).FontFamily("Arial"));

                    // Başlık
                    page.Header()
                        .Text("Sistem Genel Raporu")
                        .SemiBold().FontSize(22).FontColor(Colors.Blue.Medium);

                    page.Content().PaddingTop(0.5f, Unit.Centimetre).Column(column =>
                    {
                        // --- BÖLÜM 1: KATEGORİ İSTATİSTİKLERİ ---
                        column.Item().Text("Kategori Ortalamaları").Bold().FontSize(14).FontColor(Colors.Grey.Darken3);
                        column.Item().PaddingTop(5).PaddingBottom(15).Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn();
                                columns.ConstantColumn(100);
                                columns.ConstantColumn(100);
                            });

                            table.Header(header =>
                            {
                                header.Cell().Background(Colors.Blue.Lighten4).Padding(5).Text("Kategori Adı").Bold();
                                header.Cell().Background(Colors.Blue.Lighten4).Padding(5).Text("Ort. Puan").Bold();
                                header.Cell().Background(Colors.Blue.Lighten4).Padding(5).Text("Toplam Yorum").Bold();
                            });

                            foreach (var cat in categoryAverages)
                            {
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(5).Text(cat.CategoryName);
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(5).Text(cat.AverageRating.ToString());
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(5).Text(cat.TotalReviews.ToString());
                            }
                        });

                        // --- BÖLÜM 2: DETAYLI YORUM LİSTESİ ---
                        column.Item().Text("Detaylı Yorum Listesi").Bold().FontSize(14).FontColor(Colors.Grey.Darken3);
                        column.Item().PaddingTop(5).Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(1); // Kullanıcı
                                columns.RelativeColumn(1.5f); // Film
                                columns.RelativeColumn(1); // Kategori
                                columns.ConstantColumn(40);  // Puan
                                columns.RelativeColumn(2); // Yorum
                            });

                            table.Header(header =>
                            {
                                header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("Kullanıcı").Bold();
                                header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("Film").Bold();
                                header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("Kategori").Bold();
                                header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("Puan").Bold();
                                header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("Yorum").Bold();
                            });

                            foreach (var item in detailedReviews)
                            {
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(5).Text(item.UserName ?? "");
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(5).Text(item.MovieName ?? "");
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(5).Text(item.CategoryName ?? "");
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(5).Text(item.Rating.ToString());
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(5).Text(item.Comment ?? "");
                            }
                        });
                    });

                    page.Footer().AlignCenter().Text(x => { x.Span("Sayfa "); x.CurrentPageNumber(); });
                });
            });

            var pdfBytes = pdfDocument.GeneratePdf();
            return File(pdfBytes, "application/pdf", $"Sistem_Raporu_{DateTime.Now:yyyyMMdd}.pdf");
        }

        // Excel İndirme Butonunun Tetikleyeceği Metot (Çoklu Sayfa/Sheet Yapısı)
        [HttpGet]
        public async Task<IActionResult> ExportToExcel()
        {
            ExcelPackage.License.SetNonCommercialPersonal("Backend softito");

            using (var package = new ExcelPackage())
            {
                // --- ÇALIŞMA SAYFASI 1: DETAYLI YORUMLAR ---
                var ws1 = package.Workbook.Worksheets.Add("Detaylı Yorumlar");
                var detailedReviews = await (from r in _context.Reviews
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

                ws1.Cells[1, 1].Value = "Kullanıcı Adı";
                ws1.Cells[1, 2].Value = "Film Adı";
                ws1.Cells[1, 3].Value = "Kategori";
                ws1.Cells[1, 4].Value = "Puan";
                ws1.Cells[1, 5].Value = "Yorum";

                using (var range = ws1.Cells[1, 1, 1, 5])
                {
                    range.Style.Font.Bold = true;
                    range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(41, 128, 185));
                    range.Style.Font.Color.SetColor(System.Drawing.Color.White);
                }

                int row1 = 2;
                foreach (var item in detailedReviews)
                {
                    ws1.Cells[row1, 1].Value = item.UserName;
                    ws1.Cells[row1, 2].Value = item.MovieName;
                    ws1.Cells[row1, 3].Value = item.CategoryName;
                    ws1.Cells[row1, 4].Value = item.Rating;
                    ws1.Cells[row1, 5].Value = item.Comment;
                    row1++;
                }
                if (ws1.Dimension != null) ws1.Cells[ws1.Dimension.Address].AutoFitColumns();


                // --- ÇALIŞMA SAYFASI 2: POPÜLER FİLM YORUMLARI (IMDB >= 8) ---
                var ws2 = package.Workbook.Worksheets.Add("Popüler Film Yorumları");
                var topReviews = await (from r in _context.Reviews
                                        join m in _context.Movies on r.MovieID equals m.MovieID
                                        where m.MoviePoint >= 8.0
                                        select new TopMovieReviewDto
                                        {
                                            MovieName = m.MovieName,
                                            MoviePoint = m.MoviePoint,
                                            UserName = r.UserName,
                                            Comment = r.Comment
                                        }).ToListAsync();

                ws2.Cells[1, 1].Value = "Film Adı";
                ws2.Cells[1, 2].Value = "IMDB Puanı";
                ws2.Cells[1, 3].Value = "Kullanıcı";
                ws2.Cells[1, 4].Value = "Yorum";

                using (var range = ws2.Cells[1, 1, 1, 4])
                {
                    range.Style.Font.Bold = true;
                    range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(39, 174, 96)); // Yeşil Tasarım
                    range.Style.Font.Color.SetColor(System.Drawing.Color.White);
                }

                int row2 = 2;
                foreach (var item in topReviews)
                {
                    ws2.Cells[row2, 1].Value = item.MovieName;
                    ws2.Cells[row2, 2].Value = item.MoviePoint;
                    ws2.Cells[row2, 3].Value = item.UserName;
                    ws2.Cells[row2, 4].Value = item.Comment;
                    row2++;
                }
                if (ws2.Dimension != null) ws2.Cells[ws2.Dimension.Address].AutoFitColumns();


                // --- ÇALIŞMA SAYFASI 3: KATEGORİ ORTALAMALARI ---
                var ws3 = package.Workbook.Worksheets.Add("Kategori Ortalamaları");
                var categoryAveragesExcel = await (from r in _context.Reviews
                                                   join m in _context.Movies on r.MovieID equals m.MovieID
                                                   join c in _context.Categories on m.CategoryID equals c.CategoryID
                                                   group r by c.CategoryName into g
                                                   select new CategoryRatingDto
                                                   {
                                                       CategoryName = g.Key,
                                                       AverageRating = System.Math.Round(g.Average(x => x.Rating), 1),
                                                       TotalReviews = g.Count()
                                                   }).ToListAsync();

                ws3.Cells[1, 1].Value = "Kategori Adı";
                ws3.Cells[1, 2].Value = "Ortalama Kullanıcı Puanı";
                ws3.Cells[1, 3].Value = "Toplam İnceleme Sayısı";

                using (var range = ws3.Cells[1, 1, 1, 3])
                {
                    range.Style.Font.Bold = true;
                    range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(142, 68, 173)); // Mor Tasarım
                    range.Style.Font.Color.SetColor(System.Drawing.Color.White);
                }

                int row3 = 2;
                foreach (var item in categoryAveragesExcel)
                {
                    ws3.Cells[row3, 1].Value = item.CategoryName;
                    ws3.Cells[row3, 2].Value = item.AverageRating;
                    ws3.Cells[row3, 3].Value = item.TotalReviews;
                    row3++;
                }
                if (ws3.Dimension != null) ws3.Cells[ws3.Dimension.Address].AutoFitColumns();


                // 8. Dosyayı indir
                var fileBytes = package.GetAsByteArray();
                string fileName = $"Sistem_Detayli_Raporu_{DateTime.Now:yyyyMMdd}.xlsx";

                return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }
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