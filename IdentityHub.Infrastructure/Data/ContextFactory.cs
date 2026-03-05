using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace IdentityHub.Infrastructure.Data;

public class ContextFactory : IDesignTimeDbContextFactory<Context>
{
    public Context CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<Context>();
        optionsBuilder.UseNpgsql(
            "Host=localhost;Port=5432;Database=identity_hub;Username=postgres;Password=teste",
            b => b.MigrationsAssembly(typeof(Context).Assembly.FullName)
        );

        return new Context(optionsBuilder.Options);
    }
}