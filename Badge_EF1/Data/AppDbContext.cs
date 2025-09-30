using Badge_EF1.Models;
using Microsoft.EntityFrameworkCore;

namespace Badge_EF1.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }
    }
}
