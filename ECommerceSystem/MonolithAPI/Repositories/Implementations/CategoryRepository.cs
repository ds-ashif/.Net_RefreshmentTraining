using Microsoft.EntityFrameworkCore;
using MonolithAPI.Data;
using MonolithAPI.Models.Entities.Catalog;
using MonolithAPI.Repositories.Interfaces;

namespace MonolithAPI.Repositories.Implementations
{
    /// <summary>
    /// EF Core implementation of ICategoryRepository.
    /// All database access for categories goes through here.
    /// </summary>
    public class CategoryRepository : ICategoryRepository
    {
        #region Fields

        private readonly ApplicationDbContext _context;

        #endregion

        #region Constructor

        public CategoryRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        #endregion

        #region Public Methods

        /// <inheritdoc/>
        public async Task<IEnumerable<Category>> GetAllAsync()
        {
            // AsNoTracking improves read performance — we don't need change tracking for list queries.
            return await _context.Categories
                .AsNoTracking()
                .ToListAsync();
        }

        /// <inheritdoc/>
        public async Task<Category?> GetByIdAsync(int categoryId)
        {
            return await _context.Categories
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.CategoryId == categoryId);
        }

        /// <inheritdoc/>
        public async Task<Category?> GetByNameAsync(string name)
        {
            return await _context.Categories
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Name == name);
        }

        /// <inheritdoc/>
        public async Task AddAsync(Category category)
        {
            _context.Categories.Add(category);
        }

        /// <inheritdoc/>
        public async Task UpdateAsync(Category category)
        {
            _context.Categories.Update(category);
        }

        /// <inheritdoc/>
        public async Task DeleteAsync(Category category)
        {
            _context.Categories.Remove(category);
        }

        /// <inheritdoc/>
        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        #endregion
    }
}
