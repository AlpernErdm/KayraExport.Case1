using System.ComponentModel.DataAnnotations;

namespace ProductManager.API.Core.Models
{
    public class CreateProductDto
    {
        [Required(ErrorMessage = "Product name is required.")]
        [StringLength(100, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [Required]
        [Range(0.01, 100000.00, ErrorMessage = "Price must be between 0.01 and 100,000.00.")]
        public decimal Price { get; set; }
    }
}
