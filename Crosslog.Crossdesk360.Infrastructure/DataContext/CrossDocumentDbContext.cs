using Crosslog.Crossdesk360.Domain.Models.CrossDocument;
using Microsoft.EntityFrameworkCore;

namespace Crosslog.Crossdesk360.Infrastructure.DataContext
{
    public class CrossDocumentDbContext : DbContext
    {
        public CrossDocumentDbContext(DbContextOptions<CrossDocumentDbContext> options) : base(options)
        {

        }
        public DbSet<Document> Document { get; set; }
    }
}
