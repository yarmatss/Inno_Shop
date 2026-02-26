using Microsoft.AspNetCore.Identity;

namespace InnoShop.Identity.Domain.Entities;

public class Role : IdentityRole<Guid>
{
    // empty class is needed for IdentityDbContext to have role type with Guid as id
}