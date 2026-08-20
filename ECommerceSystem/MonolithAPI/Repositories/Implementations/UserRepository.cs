using Microsoft.EntityFrameworkCore;
using MonolithAPI.Data;
using MonolithAPI.Models.Entities.Authentication;
using MonolithAPI.Repositories.Interfaces;

namespace MonolithAPI.Repositories.Implementations
{
    /// <summary>
    /// EF Core implementation of IUserRepository.
    /// All database access for users goes through here.
    /// </summary>
    public class UserRepository : IUserRepository
    {
        #region Fields

        private readonly ApplicationDbContext _context;

        #endregion

        #region Constructor

        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        #endregion

        #region Public Methods

        /// <inheritdoc/>
        public async Task<User?> GetByEmailAsync(string email)
        {
            // Include Role so the JWT service can embed the role name in the token.
            return await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        /// <inheritdoc/>
        public async Task<User?> GetByIdAsync(int id)
        {
            return await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        /// <inheritdoc/>
        public async Task AddAsync(User user)
        {
            _context.Users.Add(user);
        }

        /// <inheritdoc/>
        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _context.Users.AnyAsync(u => u.Email == email);
        }

        /// <inheritdoc/>
        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        #endregion
    }
}
