using System.ComponentModel.DataAnnotations;

namespace ClothingMVC.Areas.AdminPanel.ViewModel
{
    public class ProductVM
    {
        [Required]
        public string title { get; set; }
        [Required, MaxLength(100)]

        public string description { get; set; }
        [Required]
        public decimal price { get; set; }
        public string? imageUrel { get; set; }
        public IFormFile? imageFile { get; set; }
    }
}
