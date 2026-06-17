using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MovieManagerSystem.Model
{
    public class Movie
    {
        [Key]
        public int MovieID { get; set; }

        [Required(ErrorMessage = "Film adı boş geçilemez.")]
        [StringLength(50, ErrorMessage = "Film adı en fazla {1} karakter olabilir.")]
        [DisplayName("Film Adı")]
        public string MovieName { get; set; }

        [Required(ErrorMessage = "Film puanı boş geçilemez.")]
        [Range(0, 10, ErrorMessage = "Film puanı 0 ile 10 arasında olmalıdır.")]
        [DisplayName("Film Puanı")]
        public int MoviePoint { get; set; }

        [Required(ErrorMessage = "Film türü boş geçilemez.")]
        [StringLength(30, ErrorMessage = "Film türü en fazla {1} karakter olabilir.")]
        [DisplayName("Film Türü")]
        public string MovieType { get; set; }

        [Required(ErrorMessage = "Yayın tarihi boş geçilemez.")]
        [DataType(DataType.Date)]
        [DisplayName("Yayın Tarihi")]
        public DateTime ReleaseYear { get; set; }

        // Kategori İlişkisi (Foreign Key)
        [Required(ErrorMessage = "Kategori seçimi zorunludur.")]
        [DisplayName("Kategori No")]
        public int CategoryID { get; set; }

        [ForeignKey("CategoryID")]
        public virtual Category? Category { get; set; }
    }
}