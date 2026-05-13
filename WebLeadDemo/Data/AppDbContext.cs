using Microsoft.EntityFrameworkCore;
using WebLeadDemo.Models;
namespace WebLeadDemo.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Lead> Leads => Set<Lead>();
    }
}
