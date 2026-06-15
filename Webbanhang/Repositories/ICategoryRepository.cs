using Webbanhang.Models;

namespace Webbanhang.Repositories
{
    public interface ICategoryRepository
    {
        Task<IEnumerable<Category>> GetAllAsync();
        Task<Category> GetByIdAsync(int id);
        Task Add(Category category);
        Task Update(Category category);
        Task Delete(int id);
    }
}
