using Microsoft.EntityFrameworkCore;
using webapi.Domain.Users;

namespace webapi.Infrastructure;
public class AppDbContext : DbContext
{
    public DbSet<User> Users => Set<User>();

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }
}