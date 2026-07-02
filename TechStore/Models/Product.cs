using System.ComponentModel.DataAnnotations;
using TechStore.Enums;

namespace TechStore.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Product Name")]
        public string Name { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Description")]
        public string Description { get; set; } = string.Empty;

        [Required]
        [Range(0.01, 100000)]
        public decimal Price { get; set; }

        [Required]
        public Category Category { get; set; }

        [Required]
        [Range(0, 1000)]
        public int Stock { get; set; }

        [Display(Name = "Release Date")]
        [DataType(DataType.Date)]
        public DateTime ReleaseDate { get; set; }

        [Display(Name = "Image URL")]
        public string? ImageUrl { get; set; }
    }
}