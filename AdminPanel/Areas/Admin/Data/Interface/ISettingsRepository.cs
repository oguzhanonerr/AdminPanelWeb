using AdminPanel.Models.Entities;

namespace AdminPanel.Areas.Admin.Data.Interface
{
    public interface ISettingsRepository
    {
        Task<List<Settings>> GetAllAsync();
        Task<Settings> GetByIdAsync(int id);
        Task AddAsync(Settings settings);
        Task UpdateAsync(Settings settings);
        Task DeleteAsync(int id);
    }
}
