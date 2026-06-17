using AdminPanel.Models.Entities;

namespace AdminPanel.Areas.Admin.Data.Interface
{
    public interface IGalleryRepository
    {
        Task<List<Gallery>> GetAllAsync();
        Task<Gallery> GetByIdAsync(int id);

        Task<List<Gallery>> GetAllWithCategoryAsync();

        Task AddAsync(Gallery gallery);
        Task UpdateAsync(Gallery gallery);
        Task DeleteAsync(int id);
    }
}
