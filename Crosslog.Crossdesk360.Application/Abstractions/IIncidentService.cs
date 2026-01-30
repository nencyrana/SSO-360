using Crosslog.Crossdesk360.Application.Features.Incidents.GetClaimsForCustomer;
using Crosslog.Crossdesk360.Domain.Results;
using Crosslog.Crossdesk360.Application.Features.Incidents.GetClaimList;
using Crosslog.Crossdesk360.Application.Features.Incidents.LoadLitige;
using Crosslog.Crossdesk360.Application.Features.Order.GetOrders;
using Crosslog.Crossdesk360.Domain.EFQueryResults;
using Crosslog.Crossdesk360.Application.Features.Incidents.EditPackageList;
using Microsoft.AspNetCore.Http;
using static Crosslog.Crossdesk360.Application.Features.Order.GetOrders.GetOrdersResult;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Application.Features.Incidents.AddClaimEvent;
using Crosslog.Crossdesk360.Application.Features.Incidents.UpdateClaimDestinataire;
using Crosslog.Crossdesk360.Application.Features.Incidents.CreateInvoiceRetailScheduled;
using Crosslog.Crossdesk360.Application.Features.Order.CreateLitige;
using Crosslog.Crossdesk360.Application.Features.Incidents.UpdateLitigeState;

namespace Crosslog.Crossdesk360.Application.Abstractions
{
    public interface IIncidentService
    {
        Task<List<StandardListResult>> GetClaimListAsync(GetClaimListQuery query, CancellationToken cancellationToken = default);
		Task<List<ClaimForCustomersEFQueryResult>> GetClaimsForCustomerAsync(GetClaimsForCustomerQuery query, CancellationToken ctx=default);
        Task<LoadLitigeResult> LoadLitigeAsync(string claim, CancellationToken ctx = default);
        Task SaveInvoiceClaimDocumentAsync(string claimId, string orderNumber, string documentOriginalId, IFormFile file, CancellationToken ctx = default);
        Task SendInvoiceEmailAsync(int claimId, string orderNumber, string customerName, CancellationToken ctx = default);
        Task AddClaimReminderAsync(int claimId, DateTime reminderDate, string reminderComment, CancellationToken ctx = default);
        Task<EditPackageListResult> GetEditPackageListAsync(int claimId, string claimMature, string orderNumber, CancellationToken ctx = default);
		Task<List<ClaimByStateResult>> GetClaimsForCustomerAndStateAsync(int customerId, int state, CancellationToken cancellationToken = default);
        Task<List<ItemListResult>> LoadReportAsync(int customerId, CancellationToken cancellationToken = default);
        Task<Result> AddClaimEventAsync(AddClaimEventCommand command, CancellationToken cancellationToken = default);
        Task<Result> UpdateClaimDestinataireAsync(UpdateClaimDestinataireCommand command, CancellationToken cancellationToken = default);
        Task<Result> CreateInvoiceRetailScheduledAsync(CreateInvoiceRetailScheduledCommand command, CancellationToken cancellationToken=default);
        Task<Result> UpdateLitigeStateAsync(UpdateLitigeStateCommand command, CancellationToken cancellationToken = default);
        Task ChangeClaimCategoryAsync(int claimId, int? categoryId, CancellationToken ctx = default);
        Task<byte[]> DownloadFactureAsync(int claimId, string orderNumber, CancellationToken ctx = default);
        Task<List<ItemListResult>> GetClaimsReportForCustomerAsync(CancellationToken cancellationToken = default);
        Task UpdateSelectedClaimRetailAsync(int claimId, List<PackResult> selectedValues, List<PackResult> unselectedValues, CancellationToken cancellationToken = default);

    }

}
