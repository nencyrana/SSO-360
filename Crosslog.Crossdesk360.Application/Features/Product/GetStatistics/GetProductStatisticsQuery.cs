using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Product.GetStatistics
{
    public class GetProductStatisticsQuery : IRequest<Result>
    {
        public string ProductCode { get; set; }
    }
}
