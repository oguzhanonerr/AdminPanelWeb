using AdminPanel.Areas.Admin.Data.Interface;
using AdminPanel.Data;
using AdminPanel.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace AdminPanel.Areas.Admin.Data.Repository
{
    public class GalleryRepository : IGalleryRepository
    {
        private readonly AppDbContext _context;

        public GalleryRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<List<Gallery>> GetAllAsync()
        {
            return await _context.Galleries
        .Include(x => x.Album) 
        .ToListAsync();
        }

        public async Task<List<Gallery>> GetAllWithCategoryAsync()
        {
            return await _context.Galleries
                .Include(x => x.AlbumId)
                .ToListAsync();
        }

        public async Task<Gallery> GetByIdAsync(int id)
        {
            return await _context.Galleries.FindAsync(id);
        }

        public async Task AddAsync(Gallery gallery)
        {
            await _context.Galleries.AddAsync(gallery);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Gallery gallery)
        {
            _context.Galleries.Update(gallery);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var gallery = await _context.Galleries.FindAsync(id);
            if (gallery != null)
            {
                _context.Galleries.Remove(gallery);
                await _context.SaveChangesAsync();
            }
        }
    }
}
