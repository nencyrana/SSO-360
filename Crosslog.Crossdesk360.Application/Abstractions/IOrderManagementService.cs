using Crosslog.Crossdesk360.Application.Features.OrderManagement.CancelOrderOnBlockingInstruction;
using Crosslog.Crossdesk360.Application.Features.OrderManagement.CancelPartialOrder;
using Crosslog.Crossdesk360.Application.Features.OrderManagement.DeleteOrderInstructionDocument;
using Crosslog.Crossdesk360.Application.Features.OrderManagement.DeletePackInstructionDocument;
using Crosslog.Crossdesk360.Application.Features.OrderManagement.DeletePalletInstructionDocument;
using Crosslog.Crossdesk360.Application.Features.OrderManagement.GetDocumentsByType;
using Crosslog.Crossdesk360.Application.Features.OrderManagement.GetOrderLinesPartial;
using Crosslog.Crossdesk360.Application.Features.OrderManagement.GetOrdersForInstructionDocumentaire;
using Crosslog.Crossdesk360.Application.Features.OrderManagement.GetOrdersForPartialExpedition;
using Crosslog.Crossdesk360.Application.Features.OrderManagement.GetOrdersStatesForInstructionsDocuments;
using Crosslog.Crossdesk360.Application.Features.OrderManagement.GroupingOrders;
using Crosslog.Crossdesk360.Application.Features.OrderManagement.SetAuthorizationNumberPallet;
using Crosslog.Crossdesk360.Application.Features.OrderManagement.SetOrderAuthorizationNumber;
using Crosslog.Crossdesk360.Application.Features.OrderManagement.SetOrderToSendAsPartial;
using Crosslog.Crossdesk360.Application.Features.OrderManagement.SetOrderUploadPackDocumentType;
using Crosslog.Crossdesk360.Application.Features.OrderManagement.SetOrderUploadPalletDocumentType;
using Crosslog.Crossdesk360.Application.Features.OrderManagement.UngroupOrder;
using Crosslog.Crossdesk360.Application.Features.OrderManagement.UnlockBlockingOrderDocumentInstruction;
using Crosslog.Crossdesk360.Application.Features.OrderManagement.UpdatePickupRequest;
using Crosslog.Crossdesk360.Application.Features.OrderManagement.UploadDocumentOrder;
using Crosslog.Crossdesk360.Application.Features.OrderManagement.UploadDocumentOrderPack;
using Crosslog.Crossdesk360.Application.Features.OrderManagement.UploadPackFile;
using Crosslog.Crossdesk360.Application.Features.OrderManagement.ValidatePalletization;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.Results;

namespace Crosslog.Crossdesk360.Application.Abstractions
{
    public interface IOrderManagementService
    {
        Task<List<GetOrdersForPartialExpeditionResult>> GetOrdersForPartialExpeditionAsync(GetOrdersForPartialExpeditionQuery query, CancellationToken cancellationToken = default);
        Task<List<GetOrderLinesPartialResult>> GetOrderLinesPartialAsync(GetOrderLinesPartialQuery query, CancellationToken cancellationToken = default);
        Task SetOrderToSendAsPartialAsync(SetOrderToSendAsPartialCommand command, CancellationToken cancellationToken = default);
        Task CancelPartialOrderAsync(CancelPartialOrderCommand command, CancellationToken cancellationToken = default);
        Task<List<GetOrdersStatesForInstructionDocumentaireResult>> GetOrdersStatesForInstructionDocumentaireAsync(CancellationToken cancellationToken = default);
        Task<List<GetOrdersForInstructionDocumentaireResult>> GetOrdersForInstructionDocumentaireAsync(GetOrdersForInstructionDocumentaireQuery query, CancellationToken cancellationToken = default);
        Task UnlockBlockingOrderDocumentInstructionAsync(UnlockBlockingOrderDocumentInstructionCommand command, CancellationToken cancellationToken = default);
        Task UploadDocumentOrderAsync(UploadDocumentOrderCommand command, CancellationToken cancellationToken = default);
        Task<GetDocumentsByTypeResult> GetDocumentsByTypeAsync(GetDocumentsByTypeQuery query, CancellationToken cancellationToken = default);
        Task SetOrderAuthorizationNumberAsync(SetOrderAuthorizationNumberCommand command, CancellationToken cancellationToken = default);
        Task DeleteOrderInstructionDocumentAsync(DeleteOrderInstructionDocumentCommand command, CancellationToken cancellationToken = default);
        Task GroupingOrdersAsync(GroupingOrdersCommand command, CancellationToken cancellationToken = default);
        Task UngroupOrderAsync(UngroupOrderCommand command, CancellationToken cancellationToken = default);
        Task ValidatePalletizationAsync(ValidatePalletizationCommand command, CancellationToken cancellationToken = default);
        Task<string> CancelOrderOnBlockingInstructionAsync(CancelOrderOnBlockingInstructionCommand command, CancellationToken cancellationToken = default);
        Task SetOrderUploadPackDocumentTypeAsync(SetOrderUploadPackDocumentTypeCommand command, CancellationToken cancellationToken = default);
        Task UploadPackFileAsync(UploadPackFileCommand command, CancellationToken cancellationToken = default);
        Task UpdatePickupRequestAsync(UpdatePickupRequestCommand command, CancellationToken cancellationToken = default);
        Task SetAuthorizationNumberPalletAsync(SetAuthorizationNumberPalletCommand command, CancellationToken cancellationToken = default);
        Task SetOrderUploadPalletDocumentTypeAsync(SetOrderUploadPalletDocumentTypeCommand command, CancellationToken cancellationToken = default);
        Task DeleteOrderInstructionDocumentForGroupAsync(DeleteOrderInstructionDocumentForGroupCommand command, CancellationToken cancellationToken = default);
        Task DeletePalletInstructionDocumentAsync(DeletePalletInstructionDocumentCommand command, CancellationToken cancellationToken);
        Task UploadDocumentOrderPackAsync(UploadDocumentOrderPackCommand command, CancellationToken cancellationToken);
        Task<bool> IsCarrierServiceManagedByCustomerAsync(int orderId, CancellationToken cancellationToken = default);
        Task CreateEnsembleAsync(OrderingGroupEntity orderingGroupEntity, CancellationToken cancellationToken = default);
        Task<int> GetBurstIdAsync(int customerId, string orderNumber, CancellationToken cancellationToken = default);


    }
}
