using AdminPanel.Models.Entities;

namespace AdminPanel.Areas.Admin.Data.Interface
{
    public interface IContactMessageRepository
    {
        Task<List<ContactMessage>> GetAllAsync();
        Task<ContactMessage> GetByIdAsync(int id);
        Task AddAsync(ContactMessage contactMessage);
        Task UpdateAsync(ContactMessage contactMessage);
        Task DeleteAsync(int id);
    }
}
