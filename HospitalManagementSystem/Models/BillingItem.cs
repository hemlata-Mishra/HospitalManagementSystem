using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalManagementSystem.Models
{
    public class BillingItem
    {
        [Key]
        public int BillingItemId { get; set; }

        [Required]
        public int BillingId { get; set; }

        [ForeignKey("BillingId")]
        public virtual Billing? Billing { get; set; }

        [Required]
        public string ItemName { get; set; } = string.Empty;

        public int Quantity { get; set; } = 1;

        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPrice => Quantity * UnitPrice;
    }
}