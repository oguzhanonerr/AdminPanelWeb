using AdminPanel.Areas.Admin.Data.Interface;
using AdminPanel.Areas.Admin.Data.Repository;
using AdminPanel.Models.Entities;
using AdminPanel.Models.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdminPanel.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class GalleryController : Controller
    {
        private readonly IWebHostEnvironment _env;
        private readonly IGalleryRepository _galleryRepo;
        private readonly IAlbumRepository _albumRepo;
        public GalleryController(IWebHostEnvironment env, IGalleryRepository galleryRepo, IAlbumRepository albumRepo)
        {
            _env = env;
            _galleryRepo = galleryRepo;
            _albumRepo = albumRepo;
        }

        public async Task<IActionResult> Index()
        {
            var galleries = await _galleryRepo.GetAllAsync();
            return View(galleries);
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var album = await _albumRepo.GetAllAsync();

            ViewBag.Album = album;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AlbumViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Album = await _albumRepo.GetAllAsync();
                return View(model);
            }

            if (model.GalleryImage == null || model.GalleryImage.Length == 0)
            {
                ModelState.AddModelError("", "Resim zorunlu");
                ViewBag.Album = await _albumRepo.GetAllAsync();
                return View(model);
            }

            string[] allowedExtensions = { ".jpg", ".jpeg", ".png" };
            string extension = Path.GetExtension(model.GalleryImage.FileName).ToLower();

            if (!allowedExtensions.Contains(extension))
            {
                ModelState.AddModelError("", "Sadece jpg/jpeg/png");
                ViewBag.Album = await _albumRepo.GetAllAsync();
                return View(model);
            }

            string fileName = Guid.NewGuid() + extension;

            string path = Path.Combine(_env.WebRootPath, "Storage", "Gallery");

            if (!Directory.Exists(path))
                Directory.CreateDirectory(path);

            string fullPath = Path.Combine(path, fileName);

            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await model.GalleryImage.CopyToAsync(stream);
            }

            var gallery = new Gallery
            {
                GalleryName = model.GalleryName,
                GalleryImage = "Storage/Gallery/" + fileName,
                AlbumId = model.AlbumId
            };

            await _galleryRepo.AddAsync(gallery);

            return RedirectToAction("Index", "Gallery", new { area = "Admin" });
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var gallery = await _galleryRepo.GetByIdAsync(id);
            if (gallery == null) return NotFound();

            ViewBag.Albums = await _albumRepo.GetAllAsync();

            var model = new AlbumEditViewModel
            {
                GalleryId = gallery.GalleryId,
                GalleryName = gallery.GalleryName,
                AlbumId = gallery.AlbumId,
                ExistingGalleryImagePath = gallery.GalleryImage
            };

            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(AlbumEditViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Albums = await _albumRepo.GetAllAsync();
                return View(model);
            }

            var existingProduct = await _galleryRepo.GetByIdAsync(model.GalleryId);
            if (existingProduct == null) return NotFound();

            if (model.GalleryImage != null && model.GalleryImage.Length > 0)
            {
                string[] allowedExtensions = { ".jpg", ".jpeg", ".png" };
                string extension = Path.GetExtension(model.GalleryImage.FileName).ToLower();

                if (!allowedExtensions.Contains(extension))
                {
                    ModelState.AddModelError("", "Sadece jpg/jpeg/png formatları desteklenir.");
                    ViewBag.Albums = await _albumRepo.GetAllAsync();
                    return View(model);
                }

                string fileName = Guid.NewGuid() + extension;
                string path = Path.Combine(_env.WebRootPath, "Storage", "Gallery");

                if (!Directory.Exists(path))
                    Directory.CreateDirectory(path);

                string fullPath = Path.Combine(path, fileName);

                // Yeni resmi sunucuya kaydet
                using (var stream = new FileStream(fullPath, FileMode.Create))
                {
                    await model.GalleryImage.CopyToAsync(stream);
                }

                if (!string.IsNullOrEmpty(existingProduct.GalleryImage))
                {
                    string oldPath = Path.Combine(_env.WebRootPath, existingProduct.GalleryImage);
                    if (System.IO.File.Exists(oldPath))
                    {
                        System.IO.File.Delete(oldPath);
                    }
                }

                // Yeni resmin yolunu nesneye ata
                existingProduct.GalleryImage = "Storage/Gallery/" + fileName;
            }
            existingProduct.GalleryName = model.GalleryName;
            existingProduct.AlbumId = model.AlbumId;

            await _galleryRepo.UpdateAsync(existingProduct);

            return RedirectToAction("Index", "Gallery", new { area = "Admin" });
        }
        public async Task<IActionResult> DeleteAsync(int id)
        {
            var deleteItem = await _galleryRepo.GetByIdAsync(id);

            if (deleteItem != null)
            {
                await _galleryRepo.DeleteAsync(id);
            }
            return RedirectToAction("Index", "Gallery", new { area = "Admin" });
        }
    }
}
