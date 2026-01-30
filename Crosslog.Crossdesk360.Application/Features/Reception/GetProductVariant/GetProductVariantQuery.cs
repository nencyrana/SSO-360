using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Reception.GetProductVariant
{
    public class GetProductVariantQuery: IRequest<Result>
    {
        public string ProductCode { get; set; } = string.Empty;
    }
}
