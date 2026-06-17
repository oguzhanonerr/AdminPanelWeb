using AdminPanel.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AdminPanel.Controllers
{
    public class SetupController : Controller
    {
        private readonly UserManager<AppUser> _userManager;

        public SetupController(
            UserManager<AppUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<IActionResult> CreateAdmin()
        {
            var user = new AppUser
            {
                UserName = "admin",
                Email = "admin@test.com",
                FullName = "Sistem Yöneticisi"
            };

            await _userManager.CreateAsync(
                user,
                "Admin123*");

            return Content("Admin oluşturuldu");
        }
    }
}
