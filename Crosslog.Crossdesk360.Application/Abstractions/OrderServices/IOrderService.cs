using Crosslog.Crossdesk360.Application.Features.Order.AddComment;
using Crosslog.Crossdesk360.Application.Features.Order.AddOrderLine;
using Crosslog.Crossdesk360.Application.Features.Order.AddSerial;
using Crosslog.Crossdesk360.Application.Features.Order.CancelOrder;
using Crosslog.Crossdesk360.Application.Features.Order.CancelPack;
using Crosslog.Crossdesk360.Application.Features.Order.CancelPacks;
using Crosslog.Crossdesk360.Application.Features.Order.CreateLitige;
using Crosslog.Crossdesk360.Application.Features.Order.CreateOrder;
using Crosslog.Crossdesk360.Application.Features.Order.DeleteSerial;
using Crosslog.Crossdesk360.Application.Features.Order.GenerateReturnLabel;
using Crosslog.Crossdesk360.Application.Features.Order.GetAvailableProductLots;
using Crosslog.Crossdesk360.Application.Features.Order.GetByOrderNumber;
using Crosslog.Crossdesk360.Application.Features.Order.GetCarrierIncoterms;
using Crosslog.Crossdesk360.Application.Features.Order.GetDocument;
using Crosslog.Crossdesk360.Application.Features.Order.GetDocumentById;
using Crosslog.Crossdesk360.Application.Features.Order.GetLinkedOrders;
using Crosslog.Crossdesk360.Application.Features.Order.GetLogisticProcedures;
using Crosslog.Crossdesk360.Application.Features.Order.GetNatureLitige;
using Crosslog.Crossdesk360.Application.Features.Order.GetOrderDocumentPdf;
using Crosslog.Crossdesk360.Application.Features.Order.GetOrderNumber;
using Crosslog.Crossdesk360.Application.Features.Order.GetOrders;
using Crosslog.Crossdesk360.Application.Features.Order.GetParameter;
using Crosslog.Crossdesk360.Application.Features.Order.GetSerials;
using Crosslog.Crossdesk360.Application.Features.Order.PrintSingleDocument;
using Crosslog.Crossdesk360.Application.Features.Order.RePrint;
using Crosslog.Crossdesk360.Application.Features.Order.Resend;
using Crosslog.Crossdesk360.Application.Features.Order.UpdateOrder;
using Crosslog.Crossdesk360.Application.Features.Order.ValidateProductLots;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Models;
using Crosslog.Crossdesk360.Domain.RequestModels;
using Crosslog.Crossdesk360.Domain.Results;
using static Crosslog.Crossdesk360.Application.Features.Order.GetOrders.GetOrdersResult;

namespace Crosslog.Crossdesk360.Application.Abstractions.OrderServices
{
    public interface IOrderService
    {
        Task<List<GetOrdersResult>> GetOrdersAsync(GetOrdersQuery query, CancellationToken cancellationToken = default);
        Task<GetOrdersResult> GetCustomerOrderAsync(GetByOrderNumberQuery query, CancellationToken ctx = default);
        Task<Result> GetDocumentAsync(GetDocumentQuery query, CancellationToken ctx = default);
        Task<Result> GetParameterAsync(GetParameterQuery query, CancellationToken ctx = default);
        Task<List<LitigeResult>> GetOrderLitigesAsync(string orderNumber, CancellationToken cancellationToken = default);
        Task<List<GetOrdersResult>> GetLinkedOrdersAsync(GetLinkedOrdersQuery query, CancellationToken cancellationToken = default);
        Task<List<LogisticProcedureResult>> GetLogisticProceduresAsync(GetLogisticProceduresQuery query, CancellationToken cancellationToken = default);

        Task<bool> CreateOrderAsync(CreateOrderCommand command, CancellationToken cancellationToken = default);
        Task<bool> AnonymizeCustomerOrderAsync(
            string orderNumber,
            CancellationToken ctx = default);
        Task<Result> SetOrderLockAsync(string orderNumber,
            string lockCode,
            string comment = "",
            CancellationToken ctx = default);
        Task<bool> UpdateOrderAsync(UpdateOrderCommand command, CancellationToken cancellationToken = default);
        Task<Result> AddCommentAsync(AddCommentCommand command, CancellationToken ctx);
        Task<Result> CancelOrderAsync(CancelOrderCommand command, CancellationToken cancellationToken = default);
        Task<GetNatureLitigeResult> GetNatureLitigeAsync(GetNatureLitigeQuery query, CancellationToken cancellationToken = default);
        Task<Result> CreateLitigeAsync(CreateLitigeCommand command, CancellationToken cancellationToken = default);
        Task<List<OrderLineResult>> GetProductsByLabelAsync(GetProductsByLabelQuery query, CancellationToken ctx);
        Task<List<OrderSerialNumber>> GetSerialsAsync(GetSerialsQuery query, CancellationToken ctx);
        Task DeleteSerialAsync(DeleteSerialCommand command, CancellationToken ctx);
        Task<Result> AddSerialAsync(AddSerialCommand command, CancellationToken ctx);
        Task<List<ProductLotResult>> GetAvailableProductLotsAsync(GetAvailableProductLotsQuery query, CancellationToken ctx);
        Task<bool> ValidateProductLotsAsync(ValidateProductLotsCommand command, CancellationToken ctx);
        Task<Result> PrintSingleDocumentAsync(PrintSingleDocumentCommand command, CancellationToken ctx = default);
        Task<Result> GetOrderDocumentPdfAsync(GetOrderDocumentPdfQuery query, CancellationToken ctx = default);
        Task<Result> CancelPackAsync(CancelPackCommand command, CancellationToken ctx = default);
        Task<Result> RePrintAsync(RePrintCommand command, CancellationToken ctx = default);
        Task<Result> GetDocumentByIdAsync(GetDocumentByIdQuery query, CancellationToken ctx = default);
        Task<bool> CancelPacksAsync(CancelPacksCommand command, CancellationToken ctx = default);
        Task<Result> GenerateReturnLabelAsync(GenerateReturnLabelCommand command, CancellationToken cancellationToken = default);
        Task<int> GetOrderNumberAsync(GetOrderNumberQuery query, CancellationToken ctx = default);
        Task<Result> ResendAsync(ResendCommand command, CancellationToken cancellationToken = default);
        Task<Result> CreateCustomerOrderAsync(int customerId, CreateOrderCommand customerOrder, string login, bool csvOrderType, bool stockManagment, CancellationToken cancellationToken);
        Task<bool> UpdateCustomerOrderAsync(int customerId, UpdateOrderCommand customerOrder, string login, bool csvOrderType, bool stockManagment, bool userInterface, CancellationToken cancellationToken);
        Task CreateLitigeEventAsync(int customerId, int claimId, string litigeState, string login, string comment, string orderState, string destinationEmail, CancellationToken cancellationToken = default);
        Task SendClaimPersonalizedMailAsync(SendClaimMailRequest request, CancellationToken cancellationToken = default);
        Task<string> GetOrderStateAsync(int customerId, string orderNumber, CancellationToken cancellationToken = default);
		Task<Result> CallPrintDocumentByIdAsync(string baseUrl,
            string printerName,
            int tray,
            Guid documentId,
            int copies,
            string username,
            string password);
        Task<BurstGlobal?> GetBurstGlobalByOrderNumberAsync(int customerId, string orderNumber, CancellationToken ctx);
        Task<Order?> GetOrderByNumberAsync(int customerId, string orderNumber, CancellationToken cancellationToken);
        Task<int> IsEuropeanCountryCodeAsync(string countryCode, CancellationToken cancellationToken = default);
        Task ResetOrderLineReservedQuantityAsync(int customerId, string orderNumber, bool saveChanges, CancellationToken cancellationToken = default);
    }
}
