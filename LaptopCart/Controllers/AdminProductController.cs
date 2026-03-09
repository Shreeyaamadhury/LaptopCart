using LaptopCart.Data;
using LaptopCart.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using System.Reflection.Metadata.Ecma335;

namespace LaptopCart.Controllers
{
    public class AdminProductController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;
        public AdminProductController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
         _webHostEnvironment = webHostEnvironment;

        }

        public IActionResult Index()
        {
            return View(_context.Products.ToList());
        } 
        public IActionResult Create()
        {
            return View();
        }
        public async Task<IActionResult> Edit(int id)

        {
           var product = await _context.Products.FindAsync(id);
            return View(product);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(Product product)
        {
            if (ModelState.IsValid)
            {
                _context.Products.Update(product);
                await _context.SaveChangesAsync();

                return RedirectToAction("Index");
            }

            return View(product);
        }
        public async Task<IActionResult> Delete(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        } 

        [HttpPost]
        public async Task<IActionResult>Create(Product product)
        {
            if (product.ImageFile != null && product.ImageFile.Length > 0)
            {
                // Get the wwwroot path from the environment
                string wwwRootPath = _webHostEnvironment.WebRootPath;

                // Clean and generate a unique filename
                string originalFileName = Path.GetFileNameWithoutExtension(product.ImageFile.FileName)
                                                .Replace(" ", "_"); // Remove spaces
                string extension = Path.GetExtension(product.ImageFile.FileName);
                string uniqueFileName = $"{originalFileName}_{Guid.NewGuid():N}{extension}";

                // Ensure the /images folder exists
                string imagesFolder = Path.Combine(wwwRootPath, "images");
                if (!Directory.Exists(imagesFolder))
                {
                    Directory.CreateDirectory(imagesFolder);
                }

                // Path to save the image physically
                string filePath = Path.Combine(imagesFolder, uniqueFileName);
                // Save file to server
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await product.ImageFile.CopyToAsync(stream);
                }

                // Save relative path (for Razor <img src=...>)
                product.ImagePath = "/images/" + uniqueFileName;

                // [Optional] Verify file was saved — useful for debugging
                string confirmPath = Path.Combine(wwwRootPath, product.ImagePath.TrimStart('/'));
                if (!System.IO.File.Exists(confirmPath))
                {
                    throw new FileNotFoundException("Image was not saved correctly", confirmPath);
                }
            }
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
    }
}
