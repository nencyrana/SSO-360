using Crosslog.Crossdesk360.Domain.Models.CarrierPlateform;
using Microsoft.EntityFrameworkCore;

namespace Crosslog.Crossdesk360.Infrastructure.DataContext
{
    public class CarrierPlateformDbContext : DbContext
    {
        public CarrierPlateformDbContext(DbContextOptions<CarrierPlateformDbContext> options) : base(options)
        {

        }
        public DbSet<Brand> Brand { get; set; }
        public DbSet<EstablishmentCollect> EstablishmentCollect { get; set; }
        public DbSet<Pack> Pack { get; set; }
        public DbSet<Carrier> Carrier { get; set; }
        public DbSet<Customer> Customer { get; set; }
        public DbSet<Country> Country { get; set; }
        public DbSet<CollectParcel> CollectParcel { get; set; }
        public DbSet<Establishment> Establishment { get; set; }
        public DbSet<Collect> Collect { get; set; }
    }
}
