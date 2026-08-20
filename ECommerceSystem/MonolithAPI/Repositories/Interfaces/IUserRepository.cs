using MonolithAPI.Models.Entities.Authentication;

namespace MonolithAPI.Repositories.Interfaces
{
    /// <summary>
    /// Data access contract for the Users table.
    /// AuthService depends on this interface, not the concrete class.
    /// </summary>
    public interface IUserRepository
    {
        /// <summary>Finds a user by email and includes their Role. Used during login.</summary>
        Task<User?> GetByEmailAsync(string email);

        /// <summary>Finds a user by their primary key.</summary>
        Task<User?> GetByIdAsync(int id);

        /// <summary>Stages a new user for insertion. Call SaveChangesAsync to commit.</summary>
        Task AddAsync(User user);

        /// <summary>Returns true if the email is already registered.</summary>
        Task<bool> EmailExistsAsync(string email);

        /// <summary>Persists any pending changes to the database.</summary>
        Task SaveChangesAsync();
    }
}
