using Apbd_cw10_git__s27593.Models;
using Microsoft.EntityFrameworkCore;

namespace Apbd_cw10_git__s27593.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<AppUser> AppUsers { get; set; }

    public DbSet<UserNote> UserNotes { get; set; }
}