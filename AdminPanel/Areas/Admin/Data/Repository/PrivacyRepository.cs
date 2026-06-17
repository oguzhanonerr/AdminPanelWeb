using AdminPanel.Areas.Admin.Data.Interface;
using AdminPanel.Data;
using AdminPanel.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace AdminPanel.Areas.Admin.Data.Repository
{
    public class PrivacyRepository : IPrivacyRepository
    {
        private readonly AppDbContext _context;

        public PrivacyRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<List<Privacy>> GetAllAsync()
        {
            return await _context.Privacies.ToListAsync();
        }
        public async Task<Privacy?> GetByIdAsync(int id)
        {
            return await _context.Privacies.FirstOrDefaultAsync(x => x.PrivacyId == id);
        }
        public async Task AddAsync(Privacy privacy)
        {
            await _context.Privacies.AddAsync(privacy);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateAsync(Privacy privacy)
        {
            _context.Privacies.Update(privacy);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Privacies.FindAsync(id);
            if (entity != null)
            {
                _context.Privacies.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}
