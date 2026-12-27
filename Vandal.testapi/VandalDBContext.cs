using Microsoft.EntityFrameworkCore;

namespace Vandal.testapi
{
    public class VandalDBContext : DbContext
    {
        public VandalDBContext(DbContextOptions<VandalDBContext> options) : base(options)
        {
        }
        public DbSet<Models.Product> Products { get; set; }
    }
}
