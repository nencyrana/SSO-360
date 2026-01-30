using Crosslog.Crossdesk360.Application.Features.Declaration.TruckTextChanged;

namespace Crosslog.Crossdesk360.Application.Abstractions
{
    public interface IDeclarationService
    {
        Task<TruckTextChangedResult?> TruckTextChangedAsync(
        string truckTxt,
        string truckLicensePlateTxt,
        string truckLicenseSealNumberTxt,
        string printName,
        CancellationToken ctx = default);
    }
}
