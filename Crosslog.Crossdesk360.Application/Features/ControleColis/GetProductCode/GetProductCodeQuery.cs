using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.ControleColis.GetProductCode
{
    public class GetProductCodeQuery: IRequest<Result>
    {
        public string ProductCode { get; set; }
    }
}
