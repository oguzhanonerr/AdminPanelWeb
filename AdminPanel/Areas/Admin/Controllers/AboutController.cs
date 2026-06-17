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
    public class AboutController : Controller
    {
        private readonly IWebHostEnvironment _env;
        private readonly IAboutRepository _repo;
        public AboutController(IWebHostEnvironment env, IAboutRepository repo)
        {
            _env = env;
            _repo = repo;
        }

        public async Task<IActionResult> Index()
        {
            var list = await _repo.GetAllAsync();
            var data = list.FirstOrDefault();

            if (data == null)
            {
                data = new About();
            }

            return View(data);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(About model, IFormFile? AboutImage)
        {
            // Veritabanındaki mevcut veriyi bul
            var dbAbout = await _repo.GetByIdAsync(model.AboutId);

            if (dbAbout == null)
                return NotFound();

            // 1. Başlık Kontrolü
            if (string.IsNullOrWhiteSpace(model.AboutTitle))
            {
                ViewBag.Error = "Başlık boş bırakılamaz.";
                return View(dbAbout); 
            }

            // 2. Eğer resim yüklenmemişse → Sadece metinleri güncelle
            if (AboutImage == null || AboutImage.Length == 0)
            {
                dbAbout.AboutTitle = model.AboutTitle;
                dbAbout.AboutDescription = model.AboutDescription;

                await _repo.UpdateAsync(dbAbout);
                TempData["Success"] = "Hakkımızda metinleri başarıyla güncellendi (Resim değiştirilmedi).";
                return RedirectToAction("Index");
            }

            // 3. Resim yüklenmişse uzantı kontrolü yap
            string[] allowedExtensions = { ".jpg", ".jpeg", ".png" };
            string extension = Path.GetExtension(AboutImage.FileName).ToLower();

            if (!allowedExtensions.Contains(extension))
            {
                ViewBag.Error = "Sadece JPG, JPEG veya PNG yükleyebilirsiniz.";
                return View(dbAbout);
            }

            // 4. Eski resmi sil (Eğer veritabanında eski bir resim yolu varsa)
            if (!string.IsNullOrEmpty(dbAbout.AboutImage))
            {
                string oldPath = Path.Combine(_env.WebRootPath, dbAbout.AboutImage);

                if (System.IO.File.Exists(oldPath))
                    System.IO.File.Delete(oldPath);
            }

            // 5. Yeni resmi kaydet
            string randomFileName = Guid.NewGuid().ToString() + extension;
            string folder = Path.Combine(_env.WebRootPath, "Storage", "About");

            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            string newPath = Path.Combine(folder, randomFileName);

            using (var stream = new FileStream(newPath, FileMode.Create))
            {
                await AboutImage.CopyToAsync(stream);
            }

            // 6. Veritabanını tüm yeni verilerle güncelle
            dbAbout.AboutTitle = model.AboutTitle;
            dbAbout.AboutDescription = model.AboutDescription;
            dbAbout.AboutImage = $"Storage/About/{randomFileName}"; 

            await _repo.UpdateAsync(dbAbout);

            TempData["Success"] = "Hakkımızda içerikleri ve resmi başarıyla güncellendi.";
            return RedirectToAction("Index");
        }
    }
}
