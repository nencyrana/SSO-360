using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.QuickAccess.GetBrandList
{
    public record GetBrandListQuery() : IRequest<Result>;
}
