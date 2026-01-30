using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Prelevment.GetPrelevementList
{
    public class GetPrelevementListQuery : IRequest<Result>
    {
        public int BurstId { get; set; }
        public string Zone { get; set; }
        public string Sector { get; set; }
    }
}
