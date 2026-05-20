using System.ComponentModel.DataAnnotations;

namespace KütüphaneTakip.Models
{
    public class BorrowRecord
    {
        public int Id { get; set; }

        [Required]
        public int BookId { get; set; }

        public Book? Book { get; set; }

        [Required(ErrorMessage = "Ödünç alan kişi zorunludur.")]
        [StringLength(100)]
        [Display(Name = "Ödünç Alan Kişi")]
        public string BorrowerName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ödünç alma tarihi zorunludur.")]
        [Display(Name = "Ödünç Alma Tarihi")]
        public DateTime BorrowDate { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Teslim tarihi zorunludur.")]
        [Display(Name = "Beklenen Teslim Tarihi")]
        public DateTime ReturnDate { get; set; }

        [Display(Name = "Teslim Edildi mi?")]
        public bool IsReturned { get; set; } = false;
    }
}
