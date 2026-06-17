using AdminPanel.Areas.Admin.Data.Interface;
using AdminPanel.Areas.Admin.Data.Repository;
using AdminPanel.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Reflection;

namespace AdminPanel.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class NewsController : Controller
    {
        private readonly IWebHostEnvironment _env;
        private readonly INewsRepository _repo;
        public NewsController(IWebHostEnvironment env, INewsRepository repo)
        {
            _env = env;
            _repo = repo;
        }

        public async Task<IActionResult> Index()
        {
            var news = await _repo.GetAllAsync();
            return View(news);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(News news, IFormFile NewsImage)
        {
            //Başlık Kontrolü
            if (string.IsNullOrEmpty(news.NewsTitle))
            {
                return View(news);
            }

            //Açıklama Kontrolü
            if (string.IsNullOrEmpty(news.NewsDescription))
            {
                return View(news);
            }

            //Resim Kontrolü
            if (NewsImage == null || NewsImage.Length == 0)
            {
                return View(news);
            }

            //İzin Verilen Uzantılar
            string[] allowedExtensions = { ".jpg", ".jpeg", ".png" };
            string extension = Path.GetExtension(NewsImage.FileName).ToLower();

            if (!allowedExtensions.Contains(extension))
            {
                ModelState.AddModelError("NewsImage", "Sadece .jpg, .jpeg ve .png uzantılı dosyalar yüklenebilir.");
                return View(news);
            }

            //Farklı Dosya Adı Oluşturma
            string randomFileName = Guid.NewGuid().ToString() + extension;

            // Yüklenen Resmi Dosyalara Kaydetme
            string folder = Path.Combine(_env.WebRootPath, "Storage", "News");
            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }

            // Dosya Yolu
            string fullPath = Path.Combine(folder, randomFileName);

            // Fiziksel olarak kaydetme
            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                NewsImage.CopyTo(stream);
            }

            // Veritabanına Kaydetme
            news.NewsImage = "Storage/News/" + randomFileName;

            await _repo.AddAsync(news);

            TempData["Success"] = "Haber başarıyla eklendi.";
            return RedirectToAction("Index", "News", new { area = "Admin" });
        }
        public async Task<IActionResult> Edit(int id)
        {
            var news = await _repo.GetByIdAsync(id);
            if (news == null)
            {
                return NotFound();
            }
            return View(news);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, News news, IFormFile? NewsImage)
        {
            var dbNews = await _repo.GetByIdAsync(id);

            if (dbNews == null)
                return NotFound();

            // Başlık kontrolü
            if (string.IsNullOrWhiteSpace(news.NewsTitle))
            {
                ViewBag.Error = "Başlık boş bırakılamaz.";
                return View(dbNews);
            }

            // Eğer resim yüklenmemişse → sadece metinleri güncelle
            if (NewsImage == null || NewsImage.Length == 0)
            {
                dbNews.NewsTitle = news.NewsTitle;
                dbNews.NewsDescription = news.NewsDescription;

                await _repo.UpdateAsync(dbNews);
                return RedirectToAction("Index");
            }

            // İzin verilen uzantılar
            string[] allowedExtensions = { ".jpg", ".jpeg", ".png" };
            string extension = Path.GetExtension(NewsImage.FileName).ToLower();

            if (!allowedExtensions.Contains(extension))
            {
                ViewBag.Error = "Sadece JPG, JPEG veya PNG yükleyebilirsiniz.";
                return View(dbNews);
            }

            // Eski resmi sil
            if (!string.IsNullOrEmpty(dbNews.NewsImage))
            {
                string oldPath = Path.Combine(_env.WebRootPath, dbNews.NewsImage);

                if (System.IO.File.Exists(oldPath))
                    System.IO.File.Delete(oldPath);
            }

            // Yeni dosya ismi
            string randomFileName = Guid.NewGuid().ToString() + extension;
            string folder = Path.Combine(_env.WebRootPath, "Storage", "News");

            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            string newPath = Path.Combine(folder, randomFileName);

            // Dosyayı kaydet
            using (var stream = new FileStream(newPath, FileMode.Create))
            {
                await NewsImage.CopyToAsync(stream);
            }

            // Veritabanını güncelle
            dbNews.NewsTitle = news.NewsTitle;
            dbNews.NewsDescription = news.NewsDescription;
            dbNews.NewsImage = $"Storage/News/{randomFileName}";

            await _repo.UpdateAsync(dbNews);

            TempData["Success"] = "Haber başarıyla güncellendi.";
            return RedirectToAction("Index", "News", new { area = "Admin" });
        }
        public async Task<IActionResult> Delete(int id)
        {
            var deleteItem = await _repo.GetByIdAsync(id);

            if (deleteItem != null)
            {
                await _repo.DeleteAsync(id);
            }
            return RedirectToAction("Index", "News", new { area = "Admin" });
        }
    }
}
