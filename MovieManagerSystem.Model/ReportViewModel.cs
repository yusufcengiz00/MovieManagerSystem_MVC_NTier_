using System.Collections.Generic;

namespace MovieManagerSystem.Models
{
    // Group By sorgusunun sonucunu taşımak için özel alt sınıf
    public class CategoryRatingDto
    {
        public string CategoryName { get; set; }
        public double AverageRating { get; set; }
        public int TotalReviews { get; set; }
    }

    // 5 adet rapor sorgusunun model yapısı
    public class ReportViewModel
    {
        // Rapor 1: Tüm Detaylar (Yorum + Film + Kategori)
        public List<ReviewMovieCategoryDto> DetailedReviews { get; set; }

        // Rapor 2: En Yüksek Puanlı Filmin Yorumları
        public List<TopMovieReviewDto> TopMovieReviews { get; set; }

        // Rapor 3: Belirli Bir Türdeki Filmlerin Yorumları (Örn: 3D veya IMAX)
        public List<TypeSpecificReviewDto> TypeReviews { get; set; }

        // Rapor 4: Kategori Bazlı Ortalama Yorum Puanları (Join + Group By)
        public List<CategoryRatingDto> CategoryAverageRatings { get; set; }

        // Rapor 5: Serbest İstatistikler (Toplamlar / Sayaçlar)
        public int TotalMovies { get; set; }
        public int TotalCategories { get; set; }
        public int TotalReviewsCount { get; set; }
        public double GeneralAverageRating { get; set; }
    }

    // DTO Sınıfları (Sorgu sonuçlarını taşımak için)
    public class ReviewMovieCategoryDto
    {
        public string UserName { get; set; }
        public string Comment { get; set; }
        public int Rating { get; set; }
        public string MovieName { get; set; }
        public string CategoryName { get; set; }
    }

    public class TopMovieReviewDto
    {
        public string MovieName { get; set; }
        public double MoviePoint { get; set; }
        public string UserName { get; set; }
        public string Comment { get; set; }
    }

    public class TypeSpecificReviewDto
    {
        public string MovieName { get; set; }
        public string MovieType { get; set; }
        public string UserName { get; set; }
        public string Comment { get; set; }
    }
}