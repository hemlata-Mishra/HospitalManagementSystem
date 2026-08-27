using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalManagementSystem.Models
{
    public class Medicine
    {
        [Key]
        public int MedicineId { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public string Category { get; set; } = "Tablet"; // Tablet, Syrup, Injection, etc.

        public int StockQuantity { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }

        // Convenience property to match views expecting 'Price'
        [NotMapped]
        public decimal Price
        {
            get => UnitPrice;
            set => UnitPrice = value;
        }

        public string? Manufacturer { get; set; } = string.Empty;
    }
}