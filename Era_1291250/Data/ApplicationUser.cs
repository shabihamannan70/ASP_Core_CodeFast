using Microsoft.AspNetCore.Identity;

namespace Era_1291250.Data
{
    public class ApplicationUser: IdentityUser
    {
        public string Name { get; set; } = default!;
        public string CellPhone { get; set; } = default!;
        public string Country { get; set; } = default!;
    }
}
