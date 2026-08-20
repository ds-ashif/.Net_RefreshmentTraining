using MonolithAPI.Helpers.Constants;
using MonolithAPI.Models.Entities.Authentication;

namespace MonolithAPI.Data
{
    /// <summary>
    /// Seeds essential reference data into ECommerceDB on application startup.
    /// Only runs once — skipped if the Roles table already has data.
    /// </summary>
    public static class SeedData
    {
        /// <summary>
        /// Inserts the three application roles if they don't already exist.
        /// Called from Program.cs inside a scoped service scope before the app starts serving requests.
        /// </summary>
        public static void SeedRoles(ApplicationDbContext context)
        {
            if (context.Roles.Any())
                return;

            var roles = new List<Role>
            {
                new() { Name = UserRoles.Admin },
                new() { Name = UserRoles.ProductManager },
                new() { Name = UserRoles.ContentExecutive }
            };

            context.Roles.AddRange(roles);
            context.SaveChanges();
        }
    }
}
