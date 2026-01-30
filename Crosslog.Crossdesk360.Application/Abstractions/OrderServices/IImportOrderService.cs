using Crosslog.Crossdesk360.Application.Features.Order.GetOrders;
using Crosslog.Crossdesk360.Application.Features.Product.AddUpdateMappingRecords;
using Crosslog.Crossdesk360.Application.Features.Product.GetImportModel;
using Crosslog.Crossdesk360.Application.Features.Product.ImportProducts;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Models;
using Crosslog.Crossdesk360.Domain.Results;

namespace Crosslog.Crossdesk360.Application.Abstractions.OrderServices
{
    public interface IImportOrderService
    {
        Task<List<StandardListResult>> GetImportModelAsync(GetImportModelQuery query, CancellationToken cancellationToken = default);
        Task<Result> ImportProductsAsync(ImportProductsCommand command, CancellationToken ctx = default);
        Task AddUpdateMappingRecordsAsync(AddUpdateMappingRecordsCommand command, CancellationToken cancellationToken = default);
        Task<List<StandardListResult>> GetMappingFieldsAsync(string type, CancellationToken cancellationToken = default);
        Task<MappingImportResult> GetMappingAsync(int mappingImportId, CancellationToken ctx = default);
    }
}
