using AdminPanel.Areas.Admin.Data.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdminPanel.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class ContactMessageController : Controller
    {
        private readonly IContactMessageRepository _contactRepo;

        public ContactMessageController(IContactMessageRepository contactRepo)
        {
            _contactRepo = contactRepo;
        }

        public async Task<IActionResult> Index()
        {
            var messages = await _contactRepo.GetAllAsync();

            return View(messages);
        }

        public async Task<IActionResult> Detail(int id)
        {
            var message = await _contactRepo.GetByIdAsync(id);

            if (message == null)
                return NotFound();

            return View(message);
        }

        public async Task<IActionResult> Delete(int id)
        {
            await _contactRepo.DeleteAsync(id);

            return RedirectToAction(nameof(Index));
        }
    }
}
