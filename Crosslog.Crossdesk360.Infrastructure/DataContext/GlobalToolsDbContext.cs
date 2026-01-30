using Crosslog.Crossdesk360.Domain.Models.GlobalTools;
using Microsoft.EntityFrameworkCore;

namespace Crosslog.Crossdesk360.Infrastructure.DataContext
{
    public class GlobalToolsDbContext:DbContext
    {
        public GlobalToolsDbContext(DbContextOptions<GlobalToolsDbContext> options) : base(options)
        {

        }
        public DbSet<ShortLink> ShortLink { get; set; }
    }
}
