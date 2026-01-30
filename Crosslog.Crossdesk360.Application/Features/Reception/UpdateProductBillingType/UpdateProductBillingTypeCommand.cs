using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Reception.UpdateProductBillingType
{
    public class UpdateProductBillingTypeCommand: IRequest<Result>
    {
        public string ProductCode { get; set; }
        public int ProductBillingType { get; set; }
    }
}
