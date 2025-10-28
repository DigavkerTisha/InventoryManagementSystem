using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryManagementSystem.Models
{
    public class Item
    {
        public int Id { get; set; }

        [Required, StringLength(150)]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }  // Nullable

        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Quantity must be >= 0")]
        public int Quantity { get; set; }

        [Required]
        [Range(0.01, 100000, ErrorMessage = "Price must be > 0")]
        public decimal Price { get; set; }

        // Foreign Key
        [Required(ErrorMessage = "Select a category")]
        public int CategoryId { get; set; }

        // Navigation Property (nullable to avoid binding issues)
        public Category? Category { get; set; }
    }
}
