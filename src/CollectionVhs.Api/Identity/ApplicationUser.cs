using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace CollectionVhs.Api.Identity;

public sealed class ApplicationUser : IdentityUser
{
    [Required]
    [MaxLength(120)]
    public string Name { get; set; } = string.Empty;
}
