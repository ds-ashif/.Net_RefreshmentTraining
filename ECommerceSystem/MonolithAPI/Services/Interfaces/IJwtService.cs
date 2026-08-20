using MonolithAPI.Authentication;
using MonolithAPI.Models.Entities.Authentication;

namespace MonolithAPI.Services.Interfaces
{
    /// <summary>
    /// Contract for generating JWT tokens.
    /// Keeps JwtService swappable without changing AuthService.
    /// </summary>
    public interface IJwtService
    {
        /// <summary>
        /// Generates a signed JWT token for the given user.
        /// Returns the token string and its expiry time.
        /// </summary>
        LoginTokenResult GenerateToken(User user);
    }
}
