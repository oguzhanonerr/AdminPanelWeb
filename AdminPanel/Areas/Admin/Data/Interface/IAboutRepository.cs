using AdminPanel.Models.Entities;

namespace AdminPanel.Areas.Admin.Data.Interface
{
    public interface IAboutRepository
    {
        Task<List<About>> GetAllAsync();
        Task<About> GetByIdAsync(int id);
        Task AddAsync(About about);
        Task UpdateAsync(About about);
        Task DeleteAsync(int id);
    }
}
