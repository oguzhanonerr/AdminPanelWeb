using AdminPanel.Models.Entities;

namespace AdminPanel.Areas.Admin.Data.Interface
{
    public interface IPrivacyRepository
    {
        Task<List<Privacy>> GetAllAsync();
        Task<Privacy> GetByIdAsync(int id);
        Task AddAsync(Privacy privacy);
        Task UpdateAsync(Privacy privacy);
        Task DeleteAsync(int id);
    }
}
