using AdminPanel.Areas.Admin.Data.Interface;
using AdminPanel.Data;
using AdminPanel.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace AdminPanel.Areas.Admin.Data.Repository
{
    public class ContactMessageRepository : IContactMessageRepository
    {
        private readonly AppDbContext _context;

        public ContactMessageRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<List<ContactMessage>> GetAllAsync()
        {
            return await _context.ContactMessages.ToListAsync();
        }
        public async Task<ContactMessage?> GetByIdAsync(int id)
        {
            return await _context.ContactMessages.FirstOrDefaultAsync(x => x.ContactMessageId == id);
        }
        public async Task AddAsync(ContactMessage contactMessage)
        {
            await _context.ContactMessages.AddAsync(contactMessage);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateAsync(ContactMessage contactMessage)
        {
            _context.ContactMessages.Update(contactMessage);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteAsync(int id)
        {
            var entity = await _context.ContactMessages.FindAsync(id);
            if (entity != null)
            {
                _context.ContactMessages.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}
