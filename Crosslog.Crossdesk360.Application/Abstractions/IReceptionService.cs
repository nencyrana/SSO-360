using Crosslog.Crossdesk360.Application.Features.GenerationEnsemble.GenerateOrderingGroup;
using Crosslog.Crossdesk360.Application.Features.Reception.GenerateOrderingGroup;
using Crosslog.Crossdesk360.Application.Features.Reception.GetCommandeFournisseurList;
using Crosslog.Crossdesk360.Application.Features.Reception.GetMaxAndToleratedQuantity;
using Crosslog.Crossdesk360.Application.Features.Reception.GetNewGroupNumber;
using Crosslog.Crossdesk360.Application.Features.Reception.GetProductAssortmentSector;
using Crosslog.Crossdesk360.Application.Features.Reception.HandleLotChange;
using Crosslog.Crossdesk360.Application.Features.Reception.HandleQuantityChange;
using Crosslog.Crossdesk360.Application.Features.Reception.UpdateCommandeFournisseurProduct;
using Crosslog.Crossdesk360.Application.Features.Reception.ValidateReception;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.Results;

namespace Crosslog.Crossdesk360.Application.Abstractions
{
    public interface IReceptionService
    {
        Task<List<string>> GenerateOrderingGroupAsync(GenerateOrderingGroupCommand command, CancellationToken cancellationToken);
        Task<GetCommandeFournisseurListResult> GetCommandeFournisseurListAsync(GetCommandeFournisseurListCommand command, CancellationToken cancellationToken);
        Task<string> HaveLockRecordAsync(string productCode, CancellationToken cancellationToken);
        Task<LigneCommandeFournisseurEntity> UpdateCommandeFournisseurProductAsync(UpdateCommandeFournisseurProductCommand command, CancellationToken cancellationToken);
        Task<string> GetMaxAndToleratedQuantityAsync(GetMaxAndToleratedQuantityQuery query, CancellationToken cancellationToken);
        Task<string> GetProductAssortmentSectorAsync(GetProductAssortmentSectorQuery query, CancellationToken cancellationToken);
        Task<ValidateReceptionResult> ValidateReceptionAsync(ValidateReceptionCommand command, CancellationToken cancellationToken);
        Task<HandleLotChangeResult> HandleLotChangeAsync(HandleLotChangeCommand command, CancellationToken cancellationToken);
        Task<HandleQuantityChangeResult> HandleQuantityChangeAsync(HandleQuantityChangeCommand command, CancellationToken cancellationToken);
        Task<string> GetNewGroupNumberAsync(GetNewGroupNumberCommand command, CancellationToken cancellationToken);
    }
}
