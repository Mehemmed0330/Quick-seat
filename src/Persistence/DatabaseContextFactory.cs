using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Persistence;

public class DatabaseContextFactory:IDesignTimeDbContextFactory<DatabaseContext>
{
    public DatabaseContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<DatabaseContext>();
        optionsBuilder.UseNpgsql("User ID=postgres;Password=mingo3@;Host=localhost;Port=5432;Database=db;");
        return new DatabaseContext(optionsBuilder.Options);
    }
}