using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace EcommerceAdminDashboard.Models.Domain
{
    public class Product
    {
       
        public int Id { get; set; }
        public string Name { get; set; } = "";

        // Specify the precision and scale for the Price property
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }
        public int StockQuantity { get; set; } = 0;

        //foreign key
        public int CategoryId { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public Category? category{ get; set; }

    
    }
}
