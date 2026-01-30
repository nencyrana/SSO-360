using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Crosslog.Crossdesk360.Infrastructure.Services
{
    public class TransfertPaletteService(IGlobalCustomerRepository repository,ICustomExceptionService customExceptionService): ITransfertPaletteService
    {
        public async Task MasterPackIdCibleTextChangedAsync(int masterpackIdSource, int masterpackIdCible ,CancellationToken cancellationToken = default)
        {
            if(await PaletteHaveTruckAsync(masterpackIdCible , cancellationToken))
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.PalletAlreadyAttachedToTruck,cancellationToken);
            }
            await TransferPaletteAsync(masterpackIdSource, masterpackIdCible, false ,cancellationToken);
            
            await repository.SaveChangesAsync(cancellationToken);
        }
        private async Task<bool> PaletteHaveTruckAsync(int masterpackIdCible,CancellationToken cancellationToken = default)
        {
            var truckId = await repository.GetQuery<MasterPack>()
                .Where(m => m.MasterPackId == masterpackIdCible)
                .Select(m => m.TruckId)
                .AnyAsync(cancellationToken);
            // If truckId exists → false, else → true
            return truckId;
        }
        private async Task TransferPaletteAsync(int masterpackIdSource,int masterpackIdCible,bool saveChanges = true ,CancellationToken cancellationToken = default)
        {
            Pack? pack = await repository.GetQuery<Pack>()
                .Where(p => p.MasterPackId == masterpackIdSource)
                .FirstOrDefaultAsync(cancellationToken);
            if (pack == null)
                return;
            pack.MasterPackId = masterpackIdCible;
            await repository.UpdateAsync(pack , saveChanges, cancellationToken);
        }
    }
}
