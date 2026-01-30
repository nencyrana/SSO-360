using Crosslog.Crossdesk360.Domain.Models.CrossFlow;
using Microsoft.EntityFrameworkCore;

namespace Crosslog.Crossdesk360.Infrastructure.DataContext
{
    public class CrossFlowDbContext : DbContext
    {
        public CrossFlowDbContext(DbContextOptions<CrossFlowDbContext> options) : base(options)
        {

        }

        public DbSet<ProductCrossFlow> Product { get; set; }
        public DbSet<CustomerCrossFlow> Customer { get; set; }
        public DbSet<CustomerParameterValueCrossFlow> CustomerParameterValueCrossFlow { get; set; }
        public DbSet<CustomerParameterCrossFlow> CustomerParameterCrossFlow { get; set; }
    }
}
