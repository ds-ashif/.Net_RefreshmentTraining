using Microsoft.AspNetCore.Identity;
using MonolithAPI.Models.Entities.Authentication;

namespace MonolithAPI.Authentication
{
    /// <summary>
    /// Wraps ASP.NET Core's built-in PasswordHasher to hash and verify passwords.
    /// We never store plain-text passwords — only the hashed value goes into the database.
    /// </summary>
    public class PasswordHasher
    {
        #region Fields

        private readonly PasswordHasher<User> _hasher = new();

        #endregion

        #region Public Methods

        /// <summary>
        /// Produces a hashed version of the given password for the user.
        /// The hash is unique per user because ASP.NET Core includes a salt.
        /// </summary>
        public string HashPassword(User user, string password)
        {
            return _hasher.HashPassword(user, password);
        }

        /// <summary>
        /// Checks whether the provided plain-text password matches the stored hash.
        /// Returns true only on a successful match.
        /// </summary>
        public bool VerifyPassword(User user, string hashedPassword, string password)
        {
            var result = _hasher.VerifyHashedPassword(user, hashedPassword, password);
            return result == PasswordVerificationResult.Success;
        }

        #endregion
    }
}
