using Crosslog.Crossdesk360.Application.Features.SupplierArrival.GetSupplierArrivalContact;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.SupplierArrival.AddUpdateContact
{
    public class AddUpdateContactCommand : SupplierArrivalContactResult, IRequest<Result>
    {
    }
}
