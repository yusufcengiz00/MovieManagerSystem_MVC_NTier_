using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace MovieManagerSystem.Model
{
    public class Category
    {
        [Key]
        public int CategoryID { get; set; }

        [Required(ErrorMessage = "Kategori adı boş geçilemez.")]
        [StringLength(25, ErrorMessage = "Kategori adı en fazla {1} karakter olabilir.")]
        [DisplayName("Kategori Adı")]
        public string CategoryName { get; set; }

        // Bir kategoride birden fazla film bulunabilir (İlişki Tanımı)
        // virtual kullanmamız, Lazy Loading (tembel yükleme) mekanizması için önemlidir.
        public virtual ICollection<Movie> Movies { get; set; }
    }
}