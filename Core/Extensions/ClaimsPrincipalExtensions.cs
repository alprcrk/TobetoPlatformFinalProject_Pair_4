using System.Security.Claims;

namespace Core.Extensions
{
    public static class ClaimsPrincipalExtensions
    {
        public static List<string> Claims(this ClaimsPrincipal claimsPrincipal, string claimType)
        {
            var result = claimsPrincipal?.FindAll(claimType)?.Select(x => x.Value).ToList();
            return result ?? new List<string>();
        }

        public static List<string> ClaimRoles(this ClaimsPrincipal claimsPrincipal)
        {
            return claimsPrincipal.Claims(ClaimTypes.Role);
        }

        /// <summary>Token'daki kullanıcı Id'si (NameIdentifier); yoksa null.</summary>
        public static Guid? GetUserId(this ClaimsPrincipal claimsPrincipal)
        {
            var value = claimsPrincipal?.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? claimsPrincipal?.FindFirst("nameid")?.Value;
            return Guid.TryParse(value, out var id) ? id : null;
        }

        public static string? GetEmail(this ClaimsPrincipal claimsPrincipal)
        {
            return claimsPrincipal?.FindFirst(ClaimTypes.Email)?.Value
                ?? claimsPrincipal?.FindFirst("email")?.Value;
        }

        public static bool IsAdmin(this ClaimsPrincipal claimsPrincipal)
        {
            return claimsPrincipal.ClaimRoles().Contains("admin");
        }
    }
}
