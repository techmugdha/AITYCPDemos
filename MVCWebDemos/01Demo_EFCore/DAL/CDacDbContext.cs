using _01Demo_EFCore.Models;
using Microsoft.EntityFrameworkCore;

namespace _01Demo_EFCore.DAL
{
    public class CDacDbContext:DbContext
    {
        public DbSet<Customer> customers { get; set; }
        public CDacDbContext(DbContextOptions options):base(options)
        {
            
        }
    }
}
