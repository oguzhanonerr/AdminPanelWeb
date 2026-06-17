using AdminPanel.Areas.Admin.Data.Interface;
using AdminPanel.Data;
using AdminPanel.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace AdminPanel.Areas.Admin.Data.Repository
{
    public class AlbumRepository : IAlbumRepository
    {
        private readonly AppDbContext _context;

        public AlbumRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<List<Album>> GetAllAsync()
        {
            return await _context.Albums.ToListAsync();
        }
        public async Task<Album?> GetByIdAsync(int id)
        {
            return await _context.Albums.FirstOrDefaultAsync(x => x.AlbumId == id);
        }
        public async Task AddAsync(Album album)
        {
            await _context.Albums.AddAsync(album);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateAsync(Album album)
        {
            _context.Albums.Update(album);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Albums.FindAsync(id);
            if (entity != null)
            {
                _context.Albums.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}
