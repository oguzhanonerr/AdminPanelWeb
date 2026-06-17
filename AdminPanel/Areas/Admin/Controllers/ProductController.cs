using AdminPanel.Areas.Admin.Data.Interface;
using AdminPanel.Areas.Admin.Data.Repository;
using AdminPanel.Models.Entities;
using AdminPanel.Models.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Reflection;

namespace AdminPanel.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class ProductController : Controller
    {
        private readonly IWebHostEnvironment _env;
        private readonly IProductRepository _productRepo;
        private readonly ICategoryRepository _categoryRepository;

        public ProductController(IProductRepository productRepo, ICategoryRepository categoryRepository, IWebHostEnvironment env)
        {
            _productRepo = productRepo;
            _categoryRepository = categoryRepository;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            var products = await _productRepo.GetAllWithCategoryAsync();
            return View(products);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var categories = await _categoryRepository.GetAllAsync();

            ViewBag.Categories = categories;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = await _categoryRepository.GetAllAsync();
                return View(model);
            }

            if (model.ProductImage == null || model.ProductImage.Length == 0)
            {
                ModelState.AddModelError("", "Resim zorunlu");
                ViewBag.Categories = await _categoryRepository.GetAllAsync();
                return View(model);
            }

            string[] allowedExtensions = { ".jpg", ".jpeg", ".png" };
            string extension = Path.GetExtension(model.ProductImage.FileName).ToLower();

            if (!allowedExtensions.Contains(extension))
            {
                ModelState.AddModelError("", "Sadece jpg/jpeg/png");
                ViewBag.Categories = await _categoryRepository.GetAllAsync();
                return View(model);
            }

            string fileName = Guid.NewGuid() + extension;

            string path = Path.Combine(_env.WebRootPath, "Storage", "Product");

            if (!Directory.Exists(path))
                Directory.CreateDirectory(path);

            string fullPath = Path.Combine(path, fileName);

            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await model.ProductImage.CopyToAsync(stream);
            }

            var product = new Product
            {
                ProductName = model.ProductName,
                ProductDescription = model.ProductDescription,
                CategoryId = model.CategoryId,
                ProductImage = "Storage/Product/" + fileName
            };

            await _productRepo.AddAsync(product);

            return RedirectToAction("Index","Product", new { area = "Admin" });
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _productRepo.GetByIdAsync(id);
            if (product == null) return NotFound();

            ViewBag.Categories = await _categoryRepository.GetAllAsync();

            var model = new ProductEditViewModel
            {
                ProductId = product.ProductId,
                ProductName = product.ProductName,
                ProductDescription = product.ProductDescription,
                CategoryId = product.CategoryId,
                ExistingImagePath = product.ProductImage
            };

            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ProductEditViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = await _categoryRepository.GetAllAsync();
                return View(model);
            }

            var existingProduct = await _productRepo.GetByIdAsync(model.ProductId);
            if (existingProduct == null) return NotFound();

            if (model.ProductImage != null && model.ProductImage.Length > 0)
            {
                string[] allowedExtensions = { ".jpg", ".jpeg", ".png" };
                string extension = Path.GetExtension(model.ProductImage.FileName).ToLower();

                if (!allowedExtensions.Contains(extension))
                {
                    ModelState.AddModelError("", "Sadece jpg/jpeg/png formatları desteklenir.");
                    ViewBag.Categories = await _categoryRepository.GetAllAsync();
                    return View(model);
                }

                string fileName = Guid.NewGuid() + extension;
                string path = Path.Combine(_env.WebRootPath, "Storage", "Product");

                if (!Directory.Exists(path))
                    Directory.CreateDirectory(path);

                string fullPath = Path.Combine(path, fileName);

                // Yeni resmi sunucuya kaydet
                using (var stream = new FileStream(fullPath, FileMode.Create))
                {
                    await model.ProductImage.CopyToAsync(stream);
                }

                if (!string.IsNullOrEmpty(existingProduct.ProductImage))
                {
                    string oldPath = Path.Combine(_env.WebRootPath, existingProduct.ProductImage);
                    if (System.IO.File.Exists(oldPath))
                    {
                        System.IO.File.Delete(oldPath);
                    }
                }

                // Yeni resmin yolunu nesneye ata
                existingProduct.ProductImage = "Storage/Product/" + fileName;
            }
            existingProduct.ProductName = model.ProductName;
            existingProduct.ProductDescription = model.ProductDescription;
            existingProduct.CategoryId = model.CategoryId;

            await _productRepo.UpdateAsync(existingProduct);

            return RedirectToAction("Index", "Product", new { area = "Admin" });
        }
        public async Task<IActionResult> DeleteAsync(int id)
        {
            var deleteItem = await _productRepo.GetByIdAsync(id);

            if (deleteItem != null)
            {
                await _productRepo.DeleteAsync(id);
            }
            return RedirectToAction("Index", "Category", new { area = "Admin" });
        }
    }
}
