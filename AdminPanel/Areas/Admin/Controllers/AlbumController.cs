using AdminPanel.Areas.Admin.Data.Interface;
using AdminPanel.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdminPanel.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class AlbumController : Controller
    {
        private readonly IWebHostEnvironment _env;
        private readonly IAlbumRepository _repo;
        public AlbumController(IWebHostEnvironment env, IAlbumRepository repo)
        {
            _env = env;
            _repo = repo;
        }

        public async Task<IActionResult> Index()
        {
            var albums = await _repo.GetAllAsync();
            return View(albums);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Album album, IFormFile AlbumImage)
        {
            //Başlık Kontrolü
            if (string.IsNullOrEmpty(album.AlbumTitle))
            {
                return View(album);
            }

            //Resim Kontrolü
            if (AlbumImage == null || AlbumImage.Length == 0)
            {
                return View(album);
            }

            //İzin Verilen Uzantılar
            string[] allowedExtensions = { ".jpg", ".jpeg", ".png" };
            string extension = Path.GetExtension(AlbumImage.FileName).ToLower();

            if (!allowedExtensions.Contains(extension))
            {
                ModelState.AddModelError("", "Sadece .jpg, .jpeg ve .png uzantılı dosyalar yüklenebilir.");
                return View(album);
            }

            //Farklı Dosya Adı Oluşturma
            string randomFileName = Guid.NewGuid().ToString() + extension;

            // Yüklenen Resmi Dosyalara Kaydetme
            string folder = Path.Combine(_env.WebRootPath, "Storage", "Album");
            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }

            // Dosya Yolu
            string fullPath = Path.Combine(folder, randomFileName);

            // Fiziksel olarak kaydetme
            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                AlbumImage.CopyTo(stream);
            }

            // Veritabanına Kaydetme
            album.AlbumImage = "Storage/Album/" + randomFileName;

            await _repo.AddAsync(album);

            TempData["Success"] = "Albümler başarıyla oluşturuldu.";
            return RedirectToAction("Index", "Album", new { area = "Admin" });
        }
        public async Task<IActionResult> Edit(int id)
        {
            var album = await _repo.GetByIdAsync(id);
            if (album == null)
            {
                return NotFound();
            }
            return View(album);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Album album, IFormFile? AlbumImage)
        {
            var dbAlbum = await _repo.GetByIdAsync(id);

            if (dbAlbum == null)
                return NotFound();

            // Başlık kontrolü
            if (string.IsNullOrWhiteSpace(album.AlbumTitle))
            {
                ViewBag.Error = "Başlık boş bırakılamaz.";
                return View(dbAlbum);
            }

            // Eğer resim yüklenmemişse → sadece metinleri güncelle
            if (AlbumImage == null || AlbumImage.Length == 0)
            {
                dbAlbum.AlbumTitle = album.AlbumTitle;

                await _repo.UpdateAsync(dbAlbum);
                return RedirectToAction("Index");
            }

            // İzin verilen uzantılar
            string[] allowedExtensions = { ".jpg", ".jpeg", ".png" };
            string extension = Path.GetExtension(AlbumImage.FileName).ToLower();

            if (!allowedExtensions.Contains(extension))
            {
                ViewBag.Error = "Sadece JPG, JPEG veya PNG yükleyebilirsiniz.";
                return View(dbAlbum);
            }

            // Eski resmi sil
            if (!string.IsNullOrEmpty(dbAlbum.AlbumImage))
            {
                string oldPath = Path.Combine(_env.WebRootPath, dbAlbum.AlbumImage);

                if (System.IO.File.Exists(oldPath))
                    System.IO.File.Delete(oldPath);
            }

            // Yeni dosya ismi
            string randomFileName = Guid.NewGuid().ToString() + extension;
            string folder = Path.Combine(_env.WebRootPath, "Storage", "Album");

            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            string newPath = Path.Combine(folder, randomFileName);

            // Dosyayı kaydet
            using (var stream = new FileStream(newPath, FileMode.Create))
            {
                await AlbumImage.CopyToAsync(stream);
            }

            // Veritabanını güncelle
            dbAlbum.AlbumTitle = album.AlbumTitle;
            dbAlbum.AlbumImage = $"Storage/Album/{randomFileName}";

            await _repo.UpdateAsync(dbAlbum);

            TempData["Primary"] = "Albümler başarıyla güncellendi.";
            return RedirectToAction("Index", "Album", new { area = "Admin" });
        }
        public async Task<IActionResult> Delete(int id)
        {
            var deleteItem = await _repo.GetByIdAsync(id);

            if (deleteItem != null)
            {
                await _repo.DeleteAsync(id);
            }
            return RedirectToAction("Index", "Album", new { area = "Admin" });
        }
    }
}
