using System.ComponentModel.DataAnnotations.Schema;

namespace EcommerceAdminDashboard.Models.Domain
{
    public class Order
    {
        public int Id { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerEmail { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.Now;
        public bool Ispending { get; set; } = true; // True = pending, False = completed

    }
}
