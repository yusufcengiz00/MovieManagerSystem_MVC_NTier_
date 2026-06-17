using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MovieManagerSystem.Model
{
    public class Review
    {
        [Key]
        public int ReviewID { get; set; }

        [Required(ErrorMessage = "Kullanıcı adı boş geçilemez.")]
        [StringLength(50, ErrorMessage = "Kullanıcı adı en fazla {1} karakter olabilir.")]
        [DisplayName("Kullanıcı Adı")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Yorum alanı boş geçilemez.")]
        [StringLength(500, ErrorMessage = "Yorum en fazla {1} karakter olabilir.")]
        [DisplayName("Yorum")]
        public string Comment { get; set; }

        [Required(ErrorMessage = "Puan alanı boş geçilemez.")]
        [Range(1, 5, ErrorMessage = "Puan 1 ile 5 arasında olmalıdır.")]
        [DisplayName("Değerlendirme Puanı")]
        public int Rating { get; set; }

        // Film İlişkisi (Foreign Key)
        [Required(ErrorMessage = "Yorumun ait olduğu film belirtilmelidir.")]
        [DisplayName("Film No")]
        public int MovieID { get; set; }

        [ForeignKey("MovieID")]
        public virtual Movie Movie { get; set; } // Tip adı ve değişken adı tekil (Movie) yapıldı
    }
}