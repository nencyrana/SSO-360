using Crosslog.Crossdesk360.Application.Features.TriRamasse.Meuble.GetMeubleList;

namespace Crosslog.Crossdesk360.Application.Abstractions.TriRamasseServices
{
    public interface IMeubleService
    {
        Task<GetMeubleResults> GetMeubleListAsync(GetMeubleListQuery query, CancellationToken cancellationToken); 
    }
}
