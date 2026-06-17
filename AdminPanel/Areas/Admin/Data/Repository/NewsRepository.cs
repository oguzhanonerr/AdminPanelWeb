using AdminPanel.Areas.Admin.Data.Interface;
using AdminPanel.Data;
using AdminPanel.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace AdminPanel.Areas.Admin.Data.Repository
{
    public class NewsRepository : INewsRepository
    {
        private readonly AppDbContext _context;

        public NewsRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<List<News>> GetAllAsync()
        {
            return await _context.News.ToListAsync();
        }
        public async Task<News?> GetByIdAsync(int id)
        {
            return await _context.News.FirstOrDefaultAsync(x => x.NewsId == id);
        }
        public async Task AddAsync(News news)
        {
            await _context.News.AddAsync(news);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateAsync(News news)
        {
            _context.News.Update(news);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteAsync(int id)
        {
            var entity = await _context.News.FindAsync(id);
            if (entity != null)
            {
                _context.News.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}
