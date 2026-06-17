using AdminPanel.Areas.Admin.Data.Interface;
using AdminPanel.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdminPanel.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class ContactController : Controller
    {
        private readonly IContactRepository _contactRepo;

        public ContactController(IContactRepository contactRepo)
        {
            _contactRepo = contactRepo;
        }

        public async Task<IActionResult> Index()
        {
            var list = await _contactRepo.GetAllAsync();
            var data = list.FirstOrDefault();

            if (data == null)
            {
                data = new Contact();
            }

            return View(data);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(Contact model)
        {
            // Veritabanındaki mevcut veriyi bul
            var dbContact = await _contactRepo.GetByIdAsync(model.ContactId);

            if (dbContact == null)
                return NotFound();

            if (string.IsNullOrWhiteSpace(model.ContactTitle))
            {
                ViewBag.Error = "Başlık boş bırakılamaz.";
                return View(dbContact);
            }

            if (string.IsNullOrWhiteSpace(model.ContactDescription))
            {
                ViewBag.Error = "Açıklama boş bırakılamaz.";
                return View(dbContact);
            }

            if (string.IsNullOrWhiteSpace(model.ContactEmail))
            {
                ViewBag.Error = "E-posta boş bırakılamaz.";
                return View(dbContact);
            }

            if (string.IsNullOrWhiteSpace(model.ContactPhone))
            {
                ViewBag.Error = "Telefon boş bırakılamaz.";
                return View(dbContact);
            }

            if (string.IsNullOrWhiteSpace(model.ContactAddress))
            {
                ViewBag.Error = "Adres boş bırakılamaz.";
                return View(dbContact);
            }

            if (string.IsNullOrWhiteSpace(model.ContactSocialMedia1))
            {
                ViewBag.Error = "Sosyal medya 1 boş bırakılamaz.";
                return View(dbContact);
            }

            if (string.IsNullOrWhiteSpace(model.ContactSocialMedia2))
            {
                ViewBag.Error = "Sosyal medya 2 boş bırakılamaz.";
                return View(dbContact);
            }
            if (string.IsNullOrWhiteSpace(model.ContactSocialMedia3))
            {
                ViewBag.Error = "Sosyal medya 3 boş bırakılamaz.";
                return View(dbContact);
            }
            if (string.IsNullOrWhiteSpace(model.ContactSocialMedia4))
            {
                ViewBag.Error = "Sosyal medya 4 boş bırakılamaz.";
                return View(dbContact);
            }

            

            // 6. Veritabanını tüm yeni verilerle güncelle
            dbContact.ContactTitle = model.ContactTitle;
            dbContact.ContactDescription = model.ContactDescription;
            dbContact.ContactEmail = model.ContactEmail;
            dbContact.ContactPhone = model.ContactPhone;
            dbContact.ContactAddress = model.ContactAddress;
            dbContact.ContactSocialMedia1 = model.ContactSocialMedia1;
            dbContact.ContactSocialMedia2 = model.ContactSocialMedia2;
            dbContact.ContactSocialMedia3 = model.ContactSocialMedia3;
            dbContact.ContactSocialMedia4 = model.ContactSocialMedia4;

            await _contactRepo.UpdateAsync(dbContact);

            TempData["SuccessContact"] = "İletişim Alanları başarıyla güncellendi.";
            return RedirectToAction("Index");
        }
    }
}
