using DatingApp.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;

namespace DatingApp.Data
{
    public class AppDbContext : DbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
           
        }
              public DbSet<AppUser> users { get; set; }
    }
}
