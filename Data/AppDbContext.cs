using Microsoft.EntityFrameworkCore;
using short_link_aspnet.Models;

namespace short_link_aspnet.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<UrlModel> Url { get; set; }
    }
}
