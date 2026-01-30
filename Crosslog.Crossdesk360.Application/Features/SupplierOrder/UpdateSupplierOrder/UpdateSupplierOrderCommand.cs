using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Results;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.SupplierOrder.UpdateSupplierOrder
{
    public class UpdateSupplierOrderCommand: SupplierOrderResult, IRequest<Result>
    {
    }
}
