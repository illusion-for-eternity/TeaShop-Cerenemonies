using Microsoft.AspNetCore.Identity;

namespace DataModel.IdentityEntities
{
    public class ApplicationUser : IdentityUser<Guid>
    {
        public string? PersonName { get; set; }
    }
}