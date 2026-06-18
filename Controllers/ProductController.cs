using EcommerceAdminDashboard.Data;
using EcommerceAdminDashboard.Models.Domain;
using EcommerceAdminDashboard.Models.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EcommerceAdminDashboard.Controllers
{
    [Authorize]
    public class ProductController : Controller
    {
        private readonly EcommerceDbContext _ecommerceDbContext;
        public ProductController(EcommerceDbContext ecommerceDbContext)
        {
            _ecommerceDbContext = ecommerceDbContext;
        }


        [HttpGet]
        public async Task<IActionResult> Index(string searchString, string category, int page = 1)
        {
            // 1. Keep track of what the user searched for and clicked
            ViewData["CurrentFilter"] = searchString;
            ViewData["CurrentCategory"] = category;

            // 2. Start with all products and include their categories
            var productsQuery = from p in _ecommerceDbContext.Products.Include(p => p.category)
                                select p;

            // 3. Filter by Search String (Name or Category)
            if (!string.IsNullOrEmpty(searchString))
            {
                productsQuery = productsQuery.Where(p => p.Name.Contains(searchString)
                             || (p.category != null && p.category.Name.Contains(searchString)));
            }

            // 4. Filter by Specific Category Clicked in the sidebar list
            if (!string.IsNullOrEmpty(category))
            {
                productsQuery = productsQuery.Where(p => p.category != null && p.category.Name == category);
            }

            // 5. Pagination Setup
            int pageSize = 5; // Changes how many items show up per page
            int totalItems = await productsQuery.CountAsync();
            int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

            // Safeguard page bounds so it never crashes on invalid page numbers
            if (page < 1) page = 1;
            if (page > totalPages && totalPages > 0) page = totalPages;

            // 6. Extract only the records needed for the current page
            var paginatedProducts = await productsQuery.OrderByDescending(p => p.CreatedDate)
                                                       .Skip((page - 1) * pageSize)
                                                       .Take(pageSize)
                                                       .ToListAsync();

            // 7. Send layout settings data variables back to the view
            ViewData["TotalPages"] = totalPages;
            ViewData["CurrentPage"] = page;

            return View(paginatedProducts);
        }



        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var vm = new ProductViewModel();
            {
                vm.Categories = await _ecommerceDbContext.category.ToListAsync();

            }


            return View(vm);
        }
        [HttpPost]
        public async Task<IActionResult> Create(ProductViewModel vm)
        {
            if (ModelState.IsValid)
            {
                // 1. Set a default image path in case they don't upload one
                string uniqueImagePath = "/images/default-product.png";

                // 2. Process the image file if it exists (Executed ONLY once)
                if (vm.ProductImage != null)
                {
                    // Define the storage path: wwwroot/images
                    string folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");

                    // Create the directory if it doesn't exist yet
                    if (!Directory.Exists(folder))
                    {
                        Directory.CreateDirectory(folder);
                    }

                    // Generate a unique filename to prevent overwriting files with the same name
                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + vm.ProductImage.FileName;
                    string filePath = Path.Combine(folder, uniqueFileName);

                    // Save the file to the disk
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await vm.ProductImage.CopyToAsync(fileStream);
                    }

                    // Set the path to save in your database column
                    uniqueImagePath = "/images/" + uniqueFileName;
                }

                // 3. Map everything into the new Product object safely
                var  newProduct = new Product
                {
                    Name = vm.Name,
                    Price = vm.Price,
                    CategoryId = vm.CategoryId,
                    StockQuantity = vm.StockQuantity,
                    Description = vm.Description,
                    ImageUrl = uniqueImagePath,
                    CreatedDate = DateTime.Now
                };

                // 4. Save to the database
                _ecommerceDbContext.Products.Add(newProduct);
                await _ecommerceDbContext.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            // 5. If form validation fails, reload categories and return to form safely
            vm.Categories = await _ecommerceDbContext.category.ToListAsync();
            return View(vm);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int Id)
        {
            // Find the product to be edited by Id 
            var ProductFound = await _ecommerceDbContext.Products.FirstOrDefaultAsync(x => x.Id == Id);
            if (ProductFound != null)
            {

                var vm = new ProductViewModel()
                {
                    Id = ProductFound.Id,
                    Name = ProductFound.Name,
                    Description = ProductFound.Description,
                    Price = ProductFound.Price,
                    CategoryId = ProductFound.CategoryId,
                    StockQuantity= ProductFound.StockQuantity,
                    ImageUrl = ProductFound.ImageUrl,
                    Categories = await _ecommerceDbContext.category.ToListAsync()
                };

                return View(vm);
            }

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Edit(ProductViewModel vm)
        {
            if (ModelState.IsValid)
            {
                var product = await _ecommerceDbContext.Products.FindAsync(vm.Id);
                if (product == null) return NotFound();

                // 1. Update text fields
                product.Name = vm.Name;
                product.Price = vm.Price;
                product.CategoryId = vm.CategoryId;
                product.StockQuantity = vm.StockQuantity;

                // 2. Process image upload if a NEW file was submitted
                if (vm.ProductImage != null)
                {
                    string folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");
                    if (!Directory.Exists(folder))
                    {
                        Directory.CreateDirectory(folder);
                    }

                    // 🛠️ DECLARE THE VARIABLE HERE SO IT EXISTS IN THIS METHOD:
                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + vm.ProductImage.FileName;
                    string filePath = Path.Combine(folder, uniqueFileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await vm.ProductImage.CopyToAsync(fileStream);
                    }

                    // Save the new image path
                    product.ImageUrl = "/images/" + uniqueFileName;
                }
                else
                {
                    // If they didn't upload a new file, keep their old image path intact
                    product.ImageUrl = vm.ImageUrl;
                }

                await _ecommerceDbContext.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            vm.Categories = await _ecommerceDbContext.category.ToListAsync();
            return View(vm);
        }



        [HttpGet]
        public async Task<IActionResult> Delete(int Id)
        {
            // Find the product to be deleted by Id
            var ProductFound = await _ecommerceDbContext.Products.FirstOrDefaultAsync(x => x.Id == Id);
            if (ProductFound != null)
            {
                _ecommerceDbContext.Products.Remove(ProductFound);
                await _ecommerceDbContext.SaveChangesAsync();
            }


            return RedirectToAction(nameof(Index));
        }
        





    }
}
