using Crosslog.Crossdesk360.Application.Features.ControleColis.AffectTemporaryPack;
using Crosslog.Crossdesk360.Application.Features.ControleColis.GetControlPack;

namespace Crosslog.Crossdesk360.Application.Abstractions
{
    public interface IControleColisService
    {
        Task<GetControlPackResult> GetControlPackAsync(string boxNumber, string productCode, CancellationToken cancellationToken = default);
        Task<string> UpdateControlPackAsync(ControlPackResult controlPack, bool global, string productCode, bool isDatabind = false, CancellationToken cancellationToken = default);
        Task<AffectTemporaryPackResult> AffectTemporaryPackAsync(AffectTemporaryPackCommand command, CancellationToken cancellationToken);
        Task<string> GetProductCodeAsync(string productCode, bool throwExceptionIfNotFound = true, CancellationToken cancellationToken = default);
    }
}
