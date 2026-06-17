using AdminPanel.Areas.Admin.Data.Interface;
using AdminPanel.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdminPanel.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly IWebHostEnvironment _env;
        private readonly IProfileRepository _repo;
        public ProfileController(IWebHostEnvironment env, IProfileRepository repo)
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
                data = new Profile();
            }

            return View(data);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(Profile model, IFormFile? ProfileImage)
        {
            // Veritabanındaki mevcut veriyi bul
            var dbProfile = await _repo.GetByIdAsync(model.ProfileId);

            if (dbProfile == null)
                return NotFound();

            // 1. Başlık Kontrolü
            if (string.IsNullOrWhiteSpace(model.ProfileDescription))
            {
                ViewBag.Error = "Açıklama boş bırakılamaz.";
                return View(dbProfile);
            }

            // 2. Eğer resim yüklenmemişse → Sadece metinleri güncelle
            if (ProfileImage == null || ProfileImage.Length == 0)
            {
                dbProfile.ProfileName = model.ProfileName;
                dbProfile.ProfileLocation = model.ProfileLocation;
                dbProfile.ProfileAbout = model.ProfileAbout;
                dbProfile.ProfileProjects = model.ProfileProjects;
                dbProfile.ProfileMail = model.ProfileMail;
                dbProfile.ProfilePhone = model.ProfilePhone;
                dbProfile.ProfileDescription = model.ProfileDescription;
                dbProfile.ProfileSocialMedia = model.ProfileSocialMedia;
                dbProfile.ProfileSocialMedia2 = model.ProfileSocialMedia2;
                dbProfile.ProfileSocialMedia3 = model.ProfileSocialMedia3;
                dbProfile.ProfileSocialMedia4 = model.ProfileSocialMedia4;

                await _repo.UpdateAsync(dbProfile);
                TempData["Success"] = "Profil metinleri başarıyla güncellendi (Resim değiştirilmedi).";
                return RedirectToAction("Index");
            }

            // 3. Resim yüklenmişse uzantı kontrolü yap
            string[] allowedExtensions = { ".jpg", ".jpeg", ".png" };
            string extension = Path.GetExtension(ProfileImage.FileName).ToLower();

            if (!allowedExtensions.Contains(extension))
            {
                ViewBag.Error = "Sadece JPG, JPEG veya PNG yükleyebilirsiniz.";
                return View(dbProfile);
            }

            // 4. Eski resmi sil (Eğer veritabanında eski bir resim yolu varsa)
            if (!string.IsNullOrEmpty(dbProfile.ProfileImage))
            {
                string oldPath = Path.Combine(_env.WebRootPath, dbProfile.ProfileImage);

                if (System.IO.File.Exists(oldPath))
                    System.IO.File.Delete(oldPath);
            }

            // 5. Yeni resmi kaydet
            string randomFileName = Guid.NewGuid().ToString() + extension;
            string folder = Path.Combine(_env.WebRootPath, "Storage", "Profile");

            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            string newPath = Path.Combine(folder, randomFileName);

            using (var stream = new FileStream(newPath, FileMode.Create))
            {
                await ProfileImage.CopyToAsync(stream);
            }

            // 6. Veritabanını tüm yeni verilerle güncelle
            dbProfile.ProfileName = model.ProfileName;
            dbProfile.ProfileLocation = model.ProfileLocation;
            dbProfile.ProfileAbout = model.ProfileAbout;
            dbProfile.ProfileProjects = model.ProfileProjects;
            dbProfile.ProfileMail = model.ProfileMail;
            dbProfile.ProfilePhone = model.ProfilePhone;
            dbProfile.ProfileDescription = model.ProfileDescription;
            dbProfile.ProfileSocialMedia = model.ProfileSocialMedia;
            dbProfile.ProfileSocialMedia2 = model.ProfileSocialMedia2;
            dbProfile.ProfileSocialMedia3 = model.ProfileSocialMedia3;
            dbProfile.ProfileSocialMedia4 = model.ProfileSocialMedia4;
            dbProfile.ProfileImage = $"Storage/Profile/{randomFileName}";

            await _repo.UpdateAsync(dbProfile);

            TempData["Success"] = "Profil içerikleri ve resmi başarıyla güncellendi.";
            return RedirectToAction("Index");
        }
    }
}
