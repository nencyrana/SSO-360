using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Preparation.LoadRafaleContent
{
    public class LoadRafaleContentQuery : IRequest<Result>
    {
        public int RafaleId { get; set; }
    }
}
