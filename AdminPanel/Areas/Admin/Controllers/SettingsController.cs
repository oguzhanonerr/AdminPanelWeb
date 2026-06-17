using AdminPanel.Areas.Admin.Data.Interface;
using AdminPanel.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdminPanel.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class SettingsController : Controller
    {
        private readonly ISettingsRepository _repo;
        private readonly IWebHostEnvironment _env;
        public SettingsController(ISettingsRepository repo, IWebHostEnvironment env)
        {
            _repo = repo;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            var list = await _repo.GetAllAsync();
            var data = list.FirstOrDefault();

            if (data == null)
            {
                data = new Settings();
            }

            return View(data);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(Settings model, IFormFile? SiteLogo, IFormFile? SiteFavicon)
        {
            var dbSettings = await _repo.GetByIdAsync(model.SettingsId);

            if (dbSettings == null)
                return NotFound();

            // Sadece dolu gelen alanları güncelle
            if (!string.IsNullOrWhiteSpace(model.SiteTitle))
                dbSettings.SiteTitle = model.SiteTitle;

            if (!string.IsNullOrWhiteSpace(model.SiteDescription))
                dbSettings.SiteDescription = model.SiteDescription;

            if (!string.IsNullOrWhiteSpace(model.SiteKeywords))
                dbSettings.SiteKeywords = model.SiteKeywords;

            string[] allowedExtensions = { ".jpg", ".jpeg", ".png", ".ico" };

            string folder = Path.Combine(_env.WebRootPath, "Storage", "Settings");

            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            // LOGO GÜNCELLE
            if (SiteLogo != null && SiteLogo.Length > 0)
            {
                string extension = Path.GetExtension(SiteLogo.FileName).ToLower();

                if (!allowedExtensions.Contains(extension))
                {
                    ViewBag.Error = "Logo için sadece JPG, JPEG, PNG veya ICO yükleyebilirsiniz.";
                    return View(dbSettings);
                }

                if (!string.IsNullOrEmpty(dbSettings.SiteLogo))
                {
                    string oldPath = Path.Combine(_env.WebRootPath, dbSettings.SiteLogo);

                    if (System.IO.File.Exists(oldPath))
                        System.IO.File.Delete(oldPath);
                }

                string fileName = $"{Guid.NewGuid()}{extension}";
                string newPath = Path.Combine(folder, fileName);

                using (var stream = new FileStream(newPath, FileMode.Create))
                {
                    await SiteLogo.CopyToAsync(stream);
                }

                dbSettings.SiteLogo = $"Storage/Settings/{fileName}";
            }

            // FAVICON GÜNCELLE
            if (SiteFavicon != null && SiteFavicon.Length > 0)
            {
                string extension = Path.GetExtension(SiteFavicon.FileName).ToLower();

                if (!allowedExtensions.Contains(extension))
                {
                    ViewBag.Error = "Favicon için sadece JPG, JPEG, PNG veya ICO yükleyebilirsiniz.";
                    return View(dbSettings);
                }

                if (!string.IsNullOrEmpty(dbSettings.SiteFavicon))
                {
                    string oldPath = Path.Combine(_env.WebRootPath, dbSettings.SiteFavicon);

                    if (System.IO.File.Exists(oldPath))
                        System.IO.File.Delete(oldPath);
                }

                string fileName = $"{Guid.NewGuid()}{extension}";
                string newPath = Path.Combine(folder, fileName);

                using (var stream = new FileStream(newPath, FileMode.Create))
                {
                    await SiteFavicon.CopyToAsync(stream);
                }

                dbSettings.SiteFavicon = $"Storage/Settings/{fileName}";
            }

            await _repo.UpdateAsync(dbSettings);

            TempData["SuccessSettings"] = "Ayarlar başarıyla güncellendi.";
            return RedirectToAction("Index");
        }
    }
}
