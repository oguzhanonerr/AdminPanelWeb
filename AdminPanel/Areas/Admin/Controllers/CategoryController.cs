using AdminPanel.Areas.Admin.Data.Interface;
using AdminPanel.Areas.Admin.Data.Repository;
using AdminPanel.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdminPanel.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class CategoryController : Controller
    {
        private readonly IWebHostEnvironment _env;
        private readonly ICategoryRepository _repo;
        public CategoryController(IWebHostEnvironment env, ICategoryRepository repo)
        {
            _env = env;
            _repo = repo;
        }

        public async Task<IActionResult> Index()
        {
            var categories = await _repo.GetAllAsync();
            return View(categories);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Category category, IFormFile CategoryImage)
        {
            //Başlık Kontrolü
            if (string.IsNullOrEmpty(category.CategoryName))
            {
                return View(category);
            }

            //Resim Kontrolü
            if (CategoryImage == null || CategoryImage.Length == 0)
            {
                return View(category);
            }

            //İzin Verilen Uzantılar
            string[] allowedExtensions = { ".jpg", ".jpeg", ".png" };
            string extension = Path.GetExtension(CategoryImage.FileName).ToLower();

            if (!allowedExtensions.Contains(extension))
            {
                ModelState.AddModelError("", "Sadece .jpg, .jpeg ve .png uzantılı dosyalar yüklenebilir.");
                return View(category);
            }

            //Farklı Dosya Adı Oluşturma
            string randomFileName = Guid.NewGuid().ToString() + extension;

            // Yüklenen Resmi Dosyalara Kaydetme
            string folder = Path.Combine(_env.WebRootPath, "Storage", "Category");
            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }

            // Dosya Yolu
            string fullPath = Path.Combine(folder, randomFileName);

            // Fiziksel olarak kaydetme
            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                CategoryImage.CopyTo(stream);
            }

            // Veritabanına Kaydetme
            category.CategoryImage = "Storage/Category/" + randomFileName;

            await _repo.AddAsync(category);

            TempData["Success"] = "Kategori başarıyla oluşturuldu.";
            return RedirectToAction("Index", "Category", new { area = "Admin" });
        }
        public async Task<IActionResult> Edit(int id)
        {
            var category = await _repo.GetByIdAsync(id);
            if (category == null)
            {
                return NotFound();
            }
            return View(category);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Category category, IFormFile? CategoryImage)
        {
            var dbCategory = await _repo.GetByIdAsync(id);

            if (dbCategory == null)
                return NotFound();

            // Başlık kontrolü
            if (string.IsNullOrWhiteSpace(category.CategoryName))
            {
                ViewBag.Error = "Başlık boş bırakılamaz.";
                return View(dbCategory);
            }

            // Eğer resim yüklenmemişse → sadece metinleri güncelle
            if (CategoryImage == null || CategoryImage.Length == 0)
            {
                dbCategory.CategoryName = category.CategoryName;

                await _repo.UpdateAsync(dbCategory);
                return RedirectToAction("Index");
            }

            // İzin verilen uzantılar
            string[] allowedExtensions = { ".jpg", ".jpeg", ".png" };
            string extension = Path.GetExtension(CategoryImage.FileName).ToLower();

            if (!allowedExtensions.Contains(extension))
            {
                ViewBag.Error = "Sadece JPG, JPEG veya PNG yükleyebilirsiniz.";
                return View(dbCategory);
            }

            // Eski resmi sil
            if (!string.IsNullOrEmpty(dbCategory.CategoryImage))
            {
                string oldPath = Path.Combine(_env.WebRootPath, dbCategory.CategoryImage);

                if (System.IO.File.Exists(oldPath))
                    System.IO.File.Delete(oldPath);
            }

            // Yeni dosya ismi
            string randomFileName = Guid.NewGuid().ToString() + extension;
            string folder = Path.Combine(_env.WebRootPath, "Storage", "Category");

            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            string newPath = Path.Combine(folder, randomFileName);

            // Dosyayı kaydet
            using (var stream = new FileStream(newPath, FileMode.Create))
            {
                await CategoryImage.CopyToAsync(stream);
            }

            // Veritabanını güncelle
            dbCategory.CategoryName = category.CategoryName;
            dbCategory.CategoryImage = $"Storage/Category/{randomFileName}";

            await _repo.UpdateAsync(dbCategory);

            TempData["Primary"] = "Kategori başarıyla güncellendi.";
            return RedirectToAction("Index", "Category", new { area = "Admin" });
        }
        public async Task<IActionResult> Delete(int id)
        {
            var deleteItem = await _repo.GetByIdAsync(id);

            if (deleteItem != null)
            {
                await _repo.DeleteAsync(id);
            }
            return RedirectToAction("Index", "Category", new { area = "Admin" });
        }
    }
}
