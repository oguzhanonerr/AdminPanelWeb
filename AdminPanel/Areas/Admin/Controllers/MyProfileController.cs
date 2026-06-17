using AdminPanel.Areas.Admin.Data.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdminPanel.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class MyProfileController : Controller
    {
        private readonly IProfileRepository _repo;

        public MyProfileController(IProfileRepository repo)
        {
            _repo = repo;
        }

        public async Task<IActionResult> Index()
        {
            var profile = (await _repo.GetAllAsync()).FirstOrDefault();

            return View(profile);
        }
    }
}
