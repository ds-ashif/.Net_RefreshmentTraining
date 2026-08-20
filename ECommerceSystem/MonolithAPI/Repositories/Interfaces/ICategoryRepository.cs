using MonolithAPI.Models.Entities.Catalog;

namespace MonolithAPI.Repositories.Interfaces
{
    /// <summary>
    /// Data access contract for the Categories table.
    /// CategoryService depends on this — not on the concrete class.
    /// </summary>
    public interface ICategoryRepository
    {
        Task<IEnumerable<Category>> GetAllAsync();
        Task<Category?> GetByIdAsync(int categoryId);
        Task<Category?> GetByNameAsync(string name);
        Task AddAsync(Category category);
        Task UpdateAsync(Category category);
        Task DeleteAsync(Category category);
        Task SaveChangesAsync();
    }
}
