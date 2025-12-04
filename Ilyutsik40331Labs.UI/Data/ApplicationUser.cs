using Microsoft.AspNetCore.Identity;

namespace Ilyutsik40331Labs.UI.Data
{
    public class ApplicationUser : IdentityUser
    {
        // Аватар пользователя
        public byte[]? Avatar { get; set; }
    }
}
