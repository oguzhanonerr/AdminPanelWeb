using AdminPanel.Areas.Admin.Data.Interface;
using AdminPanel.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdminPanel.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class PrivacyController : Controller
    {
        private readonly IPrivacyRepository _repo;

        public PrivacyController(IPrivacyRepository repo)
        {
            _repo = repo;
        }

        public async Task<IActionResult> Index()
        {
            var list = await _repo.GetAllAsync();
            var data = list.FirstOrDefault();

            if (data == null)
            {
                data = new Privacy();
            }

            return View(data);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(Privacy model)
        {
            var dbPrivacy = await _repo.GetByIdAsync(model.PrivacyId);

            if (dbPrivacy == null)
                return NotFound();

            // Vizyon
            if (!string.IsNullOrWhiteSpace(model.Vision))
                dbPrivacy.Vision = model.Vision;

            // Misyon
            if (!string.IsNullOrWhiteSpace(model.Mission))
                dbPrivacy.Mission = model.Mission;

            // KVKK Alanı
            if (!string.IsNullOrWhiteSpace(model.Pdpl))
                dbPrivacy.Pdpl = model.Pdpl;

            // Gizlilik Politikası
            if (!string.IsNullOrWhiteSpace(model.PrivacyPolicy))
                dbPrivacy.PrivacyPolicy = model.PrivacyPolicy;

            await _repo.UpdateAsync(dbPrivacy);

            TempData["SuccessPrivacy"] = "Gizlilik bilgileri başarıyla güncellendi.";
            return RedirectToAction("Index");
        }
    }
}
