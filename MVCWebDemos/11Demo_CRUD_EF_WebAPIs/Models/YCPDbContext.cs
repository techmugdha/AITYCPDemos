using Microsoft.EntityFrameworkCore;

namespace _11Demo_CRUD_EF_WebAPIs.Models
{
    public class YCPDbContext:DbContext
    {
        public DbSet<Emp> emps { get; set; }
        public YCPDbContext(DbContextOptions options):base(options)
        {
            
        }
    }
}
