using Microsoft.EntityFrameworkCore;
using SafeVaultAspNet.Models;

namespace SafeVaultAspNet.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Record> Records { get; set; }
    }
}
