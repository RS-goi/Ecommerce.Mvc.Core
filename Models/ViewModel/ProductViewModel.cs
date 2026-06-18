using EcommerceAdminDashboard.Models.Domain;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;


namespace EcommerceAdminDashboard.Models.ViewModel
{
    public class ProductViewModel
    {
        public int Id { get; set; }
        public string Name {  get; set; }  ="";   
       
        public decimal Price {  get; set; }      
        
        public string? Description { get; set; }

        [Required(ErrorMessage = "Stock quantity is required")]
        [Range(0, int.MaxValue, ErrorMessage = "Stock cannot be a negative number")]
        [Display(Name = "Stock Quantity")]
        public int StockQuantity { get; set; }

        [Required(ErrorMessage = "Please select a category")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid category")]
        public int CategoryId {  get; set; }
        
        public string? ImageUrl { get; set; }

        // This property will be used to handle the uploaded image file in the form
        public IFormFile? ProductImage { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        //used to populate the dropdown list of categories in the view
        public IEnumerable<Category>? Categories { get; set; } 
    }
}
