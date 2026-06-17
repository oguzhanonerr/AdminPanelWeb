using AdminPanel.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AdminPanel.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly AppDbContext _context;

        public DashboardController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.MessageCount = await _context.ContactMessages.CountAsync();
            ViewBag.NewsCount = await _context.News.CountAsync();
            ViewBag.ProductCount = await _context.Products.CountAsync();
            ViewBag.GalleryCount = await _context.Galleries.CountAsync();

            var messages = await _context.ContactMessages
                .OrderByDescending(x => x.ContactMessageId)
                .Take(5)
                .ToListAsync();

            return View(messages);
        }
    }
}
