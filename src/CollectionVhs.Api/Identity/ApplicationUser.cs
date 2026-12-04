using Microsoft.AspNetCore.Identity;

namespace CollectionVhs.Api.Identity;

public sealed class ApplicationUser : IdentityUser
{
    public string Name { get; set; } = string.Empty;
}
