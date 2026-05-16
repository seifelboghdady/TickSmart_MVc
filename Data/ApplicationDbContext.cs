using Microsoft.EntityFrameworkCore;
using asp_project.Models;

namespace asp_project.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {

        }

        public DbSet<User> Users { get; set; }

        public DbSet<Category> Categories { get; set; }
        
        public DbSet<Event> Events { get; set; }
    }
}