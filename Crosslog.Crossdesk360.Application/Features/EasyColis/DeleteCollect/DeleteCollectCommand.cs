using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.EasyColis.DeleteCollect
{
    public class DeleteCollectCommand : IRequest<Result>
    {
        public string CollectNumber { get; set; }
    }
}
