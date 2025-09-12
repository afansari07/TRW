using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TRW.Core.Entities.AppUser;

namespace TRW.Infrastructure.Datas;

public class TRWDbContext : IdentityDbContext<ApplicationUser>
{
    public TRWDbContext(DbContextOptions<TRWDbContext> opt) : base(opt)
    {
        
    }

    public DbSet<ApplicationUser> ApplicationUsers { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        
        base.OnModelCreating(builder);
    }
}
