using JWT_Bearer.Models;
using Microsoft.EntityFrameworkCore;

namespace JWT_Bearer.Data {
    public class AppDbContext : DbContext {

        public AppDbContext(DbContextOptions<AppDbContext> options) :base (options)   { }

        public DbSet<Users> Users { get; set; }
        public DbSet<Emp> Emp { get; set; }
        
    }
}
