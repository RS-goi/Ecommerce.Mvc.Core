using EcommerceAdminDashboard.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata.Ecma335;

namespace EcommerceAdminDashboard.Controllers
{
    public class OrderController : Controller
    {
        private readonly ILogger<OrderController> _logger;
        private readonly EcommerceDbContext _context;

        public OrderController(ILogger<OrderController> logger, EcommerceDbContext context)
        {
            _logger = logger;
            this._context = context;
        }

        // GET:All Orders
        [HttpGet]
        public async Task <IActionResult> Index()=>
            View(await _context.Orders.OrderByDescending(o=>o.OrderDate).ToListAsync());

        // GET: Pending Orders only
        [HttpGet]
        public async Task<IActionResult> Pending() =>
            View(await _context.Orders.Where(o => o.Ispending).OrderByDescending(o => o.OrderDate).ToListAsync());


       
            // POST: Mark Order Completed
            [HttpPost]
            public async Task<IActionResult> ProcessOrder(int id)
            {
                // Find the order by ID
                var order = await _context.Orders.FindAsync(id);
                if (order != null)
                {
                    order.Ispending = false; // Mark complete
                    await _context.SaveChangesAsync();
                }
                return RedirectToAction(nameof(Pending));
            }
        



    }
}
