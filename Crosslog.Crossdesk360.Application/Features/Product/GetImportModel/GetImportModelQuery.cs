using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Product.GetImportModel
{
    public class GetImportModelQuery : IRequest<Result>
    {
        public int Type { get; set; }
    }
}
