using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Repository;
using Crosslog.Crossdesk360.Infrastructure.DataContext;

namespace Crosslog.Crossdesk360.Infrastructure.Repositories
{
    public class CarrierPlateformRepository : Repository<CarrierPlateformDbContext>, ICarrierPlateformRepository
    {
        public CarrierPlateformRepository(CarrierPlateformDbContext context) : base(context)
        {
        }
    }
}
