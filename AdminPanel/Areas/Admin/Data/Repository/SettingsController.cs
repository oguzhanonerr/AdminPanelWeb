using AdminPanel.Areas.Admin.Data.Interface;
using AdminPanel.Data;
using AdminPanel.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace AdminPanel.Areas.Admin.Data.Repository
{
    public class SettingsController : ISettingsRepository
    {
        private readonly AppDbContext _context;

        public SettingsController(AppDbContext context)
        {
            _context = context;
        }
        public async Task<List<Settings>> GetAllAsync()
        {
            return await _context.Settings.ToListAsync();
        }
        public async Task<Settings?> GetByIdAsync(int id)
        {
            return await _context.Settings.FirstOrDefaultAsync(x => x.SettingsId == id);
        }
        public async Task AddAsync(Settings settings)
        {
            await _context.Settings.AddAsync(settings);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateAsync(Settings settings)
        {
            _context.Settings.Update(settings);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Settings.FindAsync(id);
            if (entity != null)
            {
                _context.Settings.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}
