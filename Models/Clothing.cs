using System.ComponentModel.DataAnnotations;

namespace ClothingMVC.Models
{
    public class Clothing:BaseModel
    {
        [Required]
        public string Title { get; set; }
        [Required,MaxLength(100)]

        public string Description { get; set; }
        [Required]
        public decimal Price { get; set; }
        public string ImageUrel { get; set; }
    }
}
