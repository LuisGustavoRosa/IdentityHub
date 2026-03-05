using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace IdentityHub.Infrastructure.Data;

public class Context : IdentityDbContext<IdentityUser<Guid>, IdentityRole<Guid>, Guid>
{
    public Context(DbContextOptions<Context> options) : base(options)
    {
        
    }
}
