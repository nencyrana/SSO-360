using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.MonoProduct.Conditionnement.ConditionnementProductCodeChange
{
    public class ConditionnementProductCodeChangeCommand : IRequest<Result>
    {
        public int WarehouseId { get; set; }
        public string ProductCode { get; set; }
    }
}
