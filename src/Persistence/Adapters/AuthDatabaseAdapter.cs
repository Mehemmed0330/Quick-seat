using Application.Ports;
using Domain.Auth.Entities;

namespace Persistence.Adapters;

public class AuthDatabaseAdapter(DatabaseContext dbContext) : IAuthPort
{
    public  async Task<User> Add(User user)
    {
        var entry = dbContext.Users.Add(user);
        await dbContext.SaveChangesAsync();
        return entry.Entity;
    }
}