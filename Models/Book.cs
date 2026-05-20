using System.ComponentModel.DataAnnotations;

namespace KütüphaneTakip.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Kitap adı zorunludur.")]
        [StringLength(200)]
        [Display(Name = "Kitap Adı")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Yazar adı zorunludur.")]
        [StringLength(100)]
        [Display(Name = "Yazar")]
        public string Author { get; set; } = string.Empty;

        [StringLength(20)]
        public string ISBN { get; set; } = string.Empty;

        [Required(ErrorMessage = "Toplam stok zorunludur.")]
        [Range(0, 10000, ErrorMessage = "Stok 0-10000 arasında olmalıdır.")]
        [Display(Name = "Toplam Stok")]
        public int TotalStock { get; set; }

        [Required]
        [Range(0, 10000)]
        [Display(Name = "Mevcut Stok")]
        public int AvailableStock { get; set; }

        // Navigation property
        public ICollection<BorrowRecord> BorrowRecords { get; set; } = new List<BorrowRecord>();
    }
}
