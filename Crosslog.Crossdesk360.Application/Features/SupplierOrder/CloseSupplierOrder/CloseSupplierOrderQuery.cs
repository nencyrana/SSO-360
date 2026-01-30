using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.SupplierOrder.CloseSupplierOrder
{
    public class CloseSupplierOrderQuery : IRequest<Result>
    {
        public string OrderNumber { get; set; }
        public string State { get; set; }
        public bool IsClose { get; set; }
    }

    public class CreateSupplierOrderEventQuery
    {
        public int CustomerId { get; set; }

        public string OrderNumber { get; set; }

        public string Code { get; set; }

        public DateTime CreatedDate { get; set; }

        public string CreatedLogin { get; set; }

        public string Comment { get; set; }

        public string State { get; set; }
    }

}
