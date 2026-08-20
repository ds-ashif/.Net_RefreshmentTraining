using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using MonolithAPI.Models.Entities.Authentication;
using MonolithAPI.Services.Interfaces;

namespace MonolithAPI.Authentication
{
    /// <summary>
    /// Generates signed JWT tokens for authenticated users.
    /// The token carries the user's ID, email, full name, and role as claims.
    /// WorkflowService reads these same claims to authorise workflow actions.
    /// </summary>
    public class JwtService : IJwtService
    {
        #region Fields

        private readonly JwtSettings _jwtSettings;

        #endregion

        #region Constructor

        public JwtService(IOptions<JwtSettings> jwtSettings)
        {
            _jwtSettings = jwtSettings.Value;
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// Builds and signs a JWT for the given user.
        /// Returns the token string and its expiry time.
        /// </summary>
        public LoginTokenResult GenerateToken(User user)
        {
            var expiration = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationMinutes);

            // Claims are key-value pairs embedded inside the token.
            // The role claim is what [Authorize(Roles = "...")] checks.
            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new(JwtRegisteredClaimNames.Email, user.Email),
                new(ClaimTypes.Name, $"{user.FirstName} {user.LastName}"),
                new(ClaimTypes.Role, user.Role?.Name ?? string.Empty)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.SecretKey));

            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                claims: claims,
                expires: expiration,
                signingCredentials: credentials);

            return new LoginTokenResult
            {
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                Expiration = expiration
            };
        }

        #endregion
    }
}
