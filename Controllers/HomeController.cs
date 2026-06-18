using EcommerceAdminDashboard.Data;
using EcommerceAdminDashboard.Models.Domain;
using EcommerceAdminDashboard.Models.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EcommerceAdminDashboard.Controllers
{
    
    public class HomeController : Controller
    {
        private EcommerceDbContext ecommerceDb;
        public HomeController(EcommerceDbContext ecommerceDb)
        {
            this.ecommerceDb = ecommerceDb;
        }
        public async Task<IActionResult> Index()
        {

            var product = await ecommerceDb.Products.ToListAsync();
            return View(product);
        }
    }
}
