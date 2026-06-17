using AdminPanel.Models.Entities;

namespace AdminPanel.Areas.Admin.Data.Interface
{
    public interface IProfileRepository
    {
        Task<List<Profile>> GetAllAsync();
        Task<Profile> GetByIdAsync(int id);
        Task AddAsync(Profile profile);
        Task UpdateAsync(Profile profile);
        Task DeleteAsync(int id);
    }
}
