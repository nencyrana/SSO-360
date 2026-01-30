using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Order.GetParameter
{
    public class GetParameterQuery: IRequest<Result>
    {
        public string OrderNumber { get; set; }
    }
}
