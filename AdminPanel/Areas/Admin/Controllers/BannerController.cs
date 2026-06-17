using AdminPanel.Areas.Admin.Data.Interface;
using AdminPanel.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AdminPanel.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class BannerController : Controller
    {
        private readonly IBannerRepository _bannerRepository;
        private readonly IWebHostEnvironment _env;
        public BannerController(IBannerRepository bannerRepository, IWebHostEnvironment env)
        {
            _bannerRepository = bannerRepository;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            var banners = await _bannerRepository.GetAllAsync();
            return View(banners);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Banner banner, IFormFile BannerImage)
        {
            //Başlık Kontrolü
            if (string.IsNullOrEmpty(banner.BannerName))
            {
                return View(banner);
            }
            //Açıklama Kontrolü
            if (string.IsNullOrEmpty(banner.BannerDescription))
            {
                return View(banner);
            }

            //Resim Kontrolü
            if (BannerImage == null || BannerImage.Length == 0)
            {
                return View(banner);
            }

            //İzin Verilen Uzantılar
            string[] allowedExtensions = { ".jpg", ".jpeg", ".png" };
            string extension = Path.GetExtension(BannerImage.FileName).ToLower();

            if (!allowedExtensions.Contains(extension))
            {
                ModelState.AddModelError("", "Sadece .jpg, .jpeg ve .png uzantılı dosyalar yüklenebilir.");
                return View(banner);
            }

            //Farklı Dosya Adı Oluşturma
            string randomFileName = Guid.NewGuid().ToString() + extension;

            // Yüklenen Resmi Dosyalara Kaydetme
            string folder = Path.Combine(_env.WebRootPath, "Storage", "Banner");
            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }

            // Dosya Yolu
            string fullPath = Path.Combine(folder, randomFileName);

            // Fiziksel olarak kaydetme
            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                BannerImage.CopyTo(stream);
            }

            // Veritabanına Kaydetme
            banner.BannerImage = "Storage/Banner/" + randomFileName;

            await _bannerRepository.AddAsync(banner);

            return RedirectToAction("Index", "Banner", new { area = "Admin" });
        }
        public async Task<IActionResult> Edit(int id)
        {
            var banner = await _bannerRepository.GetByIdAsync(id);
            return View(banner);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Banner banner, IFormFile? BannerImage)
        {
            var dbBanner = await _bannerRepository.GetByIdAsync(id);

            if (dbBanner == null)
                return NotFound();

            // Başlık kontrolü
            if (string.IsNullOrWhiteSpace(banner.BannerName))
            {
                ViewBag.Error = "Başlık boş bırakılamaz.";
                return View(dbBanner);
            }

            // Eğer resim yüklenmemişse → sadece metinleri güncelle
            if (BannerImage == null || BannerImage.Length == 0)
            {
                dbBanner.BannerName = banner.BannerName;
                dbBanner.BannerDescription = banner.BannerDescription;

                await _bannerRepository.UpdateAsync(dbBanner);
                return RedirectToAction("Index");
            }

            // İzin verilen uzantılar
            string[] allowedExtensions = { ".jpg", ".jpeg", ".png" };
            string extension = Path.GetExtension(BannerImage.FileName).ToLower();

            if (!allowedExtensions.Contains(extension))
            {
                ViewBag.Error = "Sadece JPG, JPEG veya PNG yükleyebilirsiniz.";
                return View(dbBanner);
            }

            // Eski resmi sil
            if (!string.IsNullOrEmpty(dbBanner.BannerImage))
            {
                string oldPath = Path.Combine(_env.WebRootPath, dbBanner.BannerImage);

                if (System.IO.File.Exists(oldPath))
                    System.IO.File.Delete(oldPath);
            }

            // Yeni dosya ismi
            string randomFileName = Guid.NewGuid().ToString() + extension;
            string folder = Path.Combine(_env.WebRootPath, "Storage", "Banner");

            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            string newPath = Path.Combine(folder, randomFileName);

            // Dosyayı kaydet
            using (var stream = new FileStream(newPath, FileMode.Create))
            {
                await BannerImage.CopyToAsync(stream);
            }

            // Veritabanını güncelle
            dbBanner.BannerName = banner.BannerName;
            dbBanner.BannerDescription = banner.BannerDescription;
            dbBanner.BannerImage = $"Storage/Banner/{randomFileName}";

            await _bannerRepository.UpdateAsync(dbBanner);

            return RedirectToAction("Index", "Banner", new { area = "Admin" });
        }
        public async Task<IActionResult> Delete(int id)
        {
            var deleteItem = await _bannerRepository.GetByIdAsync(id);

            if (deleteItem != null)
            {
                await _bannerRepository.DeleteAsync(id);
            }
            return RedirectToAction("Index", "Banner", new { area = "Admin" });
        }
    }
}
