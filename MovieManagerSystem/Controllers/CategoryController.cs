using Microsoft.AspNetCore.Mvc;
using MovieManagerSystem.Data.Data;
using MovieManagerSystem.Model;
using MovieManagerSystem.Models;
using OfficeOpenXml;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Project1.Controllers
{
    public class CategoryController : Controller
    {

        private readonly ApplicationDbContext _context;

        public CategoryController(ApplicationDbContext dbContext)

        { _context = dbContext; }

        // PDF İndirme Butonunun Tetikleyeceği Metot
        [HttpGet]
        public IActionResult ExportToPdf()
        {
            // 1. Veri tabanından güncel kategori listesini çekelim
            var categories = _context.Categories.ToList();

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
                        .Text("Kategori Listesi Raporu")
                        .SemiBold().FontSize(20).FontColor(Colors.Blue.Medium);

                    // İçerik (Tablo Oluşturma)
                    page.Content()
                        .PaddingTop(1, Unit.Centimetre)
                        .Table(table =>
                        {
                            // Sütun genişliklerini tanımlayalım
                            table.ColumnsDefinition(columns =>
                            {
                                columns.ConstantColumn(50);  // ID sütunu genişliği
                                columns.RelativeColumn();    // Kategori adı sütunu (esnek)
                            });

                            // Tablo Başlıkları (Header Row)
                            table.Header(header =>
                            {
                                header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("ID").Bold();
                                header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("Kategori Adı").Bold();
                            });

                            // Veri Satırları (Döngü ile verileri basıyoruz)
                            foreach (var item in categories)
                            {
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(5).Text(item.CategoryID.ToString());
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(5).Text(item.CategoryName);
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
            return File(pdfBytes, "application/pdf", $"Kategori_Listesi_{DateTime.Now:yyyyMMdd}.pdf");
        }

        [HttpGet]
        public IActionResult ExportToExcel()
        {
            ExcelPackage.License.SetNonCommercialPersonal("Backend softito");

            // 2. Veri tabanından güncel listenizi çekelim
            var categories = _context.Categories.ToList();

            // 3. Bellekte (Memory) boş bir Excel dosyası oluşturalım
            using (var package = new ExcelPackage())
            {
                // Excel içinde "Kategori Listesi" adında bir sayfa açalım
                var worksheet = package.Workbook.Worksheets.Add("Kategori Listesi");

                // 4. Tablo Başlıkları (1. Satır)
                worksheet.Cells[1, 1].Value = "Kategori ID";
                worksheet.Cells[1, 2].Value = "Kategori Adı";

                // 5. Başlık Satırını Şıklaştırmak (Arka plan rengi, kalın yazı vb.)
                using (var range = worksheet.Cells[1, 1, 1, 2]) // 1. satır, 1'den 2. sütuna kadar seç
                {
                    range.Style.Font.Bold = true; // Yazıyı kalın yapmak
                    range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid; // namespace hatası ihtimaline karşı tam yol yazıldı
                    range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(41, 128, 185)); // Mavi arka plan
                    range.Style.Font.Color.SetColor(System.Drawing.Color.White); // Beyaz yazı rengi
                    range.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center; // Ortala
                }

                // 6. Verileri Döngü ile Excel Satırlarına Basalım
                int rowNumber = 2; // Veriler 2. satırdan başlayacak
                foreach (var item in categories)
                {
                    worksheet.Cells[rowNumber, 1].Value = item.CategoryID;
                    worksheet.Cells[rowNumber, 2].Value = item.CategoryName;

                    rowNumber++;
                }

                // 7. Sütun genişliklerini içeriğe göre otomatik ayarla
                if (worksheet.Dimension != null)
                {
                    worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
                }

                // 8. Excel dosyasını byte dizisine çevirip tarayıcıya fırlat
                var fileBytes = package.GetAsByteArray();
                string fileName = $"Kategori_Listesi_{DateTime.Now:yyyyMMdd}.xlsx";

                return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }
        }

        public IActionResult Index(string searchString)
        {
            var categories = from u in _context.Categories
                           select u;

            // Eğer arama kutusuna bir şey yazılmışsa filtreleme yapıyoruz
            if (!String.IsNullOrEmpty(searchString))
            {
                categories = categories.Where(s => s.CategoryName.Contains(searchString));
            }

            // Arama kelimesini kutunun içinde çakılı kalsın diye ViewBag ile sayfaya geri gönderiyoruz
            ViewBag.CurrentFilter = searchString;

            // Filtrelenmiş listeyi ToList() diyerek sayfaya gönderiyoruz
            return View(categories.ToList());
        }
        [HttpGet]
        public IActionResult Create()
        {

            return View();
        }

        [HttpPost]
        public IActionResult Create(Category category)
        {
            _context.Categories.Add(category);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var category = _context.Categories.Find(id);
            if (category == null)
            {
                return NotFound();
            }
            return View(category);
        }

        [HttpPost]
        public IActionResult Edit(Category category)
        {
            _context.Categories.Update(category);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var category = _context.Categories.Find(id);

            if (category == null)
            {
                return NotFound();
            }
            return View(category);
        }

        [HttpPost]
        public IActionResult Delete(Category category)
        {
            _context.Remove(category);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

    }
}
