using AdminPanel.Areas.Admin.Data.Interface;
using AdminPanel.Data;
using AdminPanel.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace AdminPanel.Areas.Admin.Data.Repository
{
    public class BannerRepository : IBannerRepository
    {
        private readonly AppDbContext _context;

        public BannerRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<List<Banner>> GetAllAsync()
        {
            return await _context.Banners.ToListAsync();
        }

        // GET BY ID
        public async Task<Banner?> GetByIdAsync(int id)
        {
            return await _context.Banners.FirstOrDefaultAsync(x => x.BannerId == id);
        }

        public async Task AddAsync(Banner banner)
        {
            await _context.Banners.AddAsync(banner);
            await _context.SaveChangesAsync();
        }

        // UPDATE
        public async Task UpdateAsync(Banner banner)
        {
            _context.Banners.Update(banner);
            await _context.SaveChangesAsync();
        }

        // DELETE
        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Banners.FindAsync(id);
            if (entity != null)
            {
                _context.Banners.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}
