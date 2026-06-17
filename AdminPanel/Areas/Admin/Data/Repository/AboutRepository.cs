using AdminPanel.Areas.Admin.Data.Interface;
using AdminPanel.Data;
using AdminPanel.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace AdminPanel.Areas.Admin.Data.Repository
{
    public class AboutRepository : IAboutRepository
    {
        private readonly AppDbContext _context;

        public AboutRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<List<About>> GetAllAsync()
        {
            return await _context.Abouts.ToListAsync();
        }
        public async Task<About?> GetByIdAsync(int id)
        {
            return await _context.Abouts.FirstOrDefaultAsync(x => x.AboutId == id);
        }
        public async Task AddAsync(About about)
        {
            await _context.Abouts.AddAsync(about);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateAsync(About about)
        {
            _context.Abouts.Update(about);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Abouts.FindAsync(id);
            if (entity != null)
            {
                _context.Abouts.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}
