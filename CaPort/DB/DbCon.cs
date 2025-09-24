using Microsoft.EntityFrameworkCore;

namespace CaPort.DB
{
    public class DbCon : DbContext
    {
        public DbCon(DbContextOptions<DbCon> options) : base(options)
        {
        }
        public DbSet<WebSite> WebSites { get; set; }
    }
}
