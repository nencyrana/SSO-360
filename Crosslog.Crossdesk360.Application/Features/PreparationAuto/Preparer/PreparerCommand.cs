using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.PreparationAuto.Preparer
{
    public class PreparerCommand : IRequest<Result>
    {
        public int BurstId { get; set; }
        public string PackageType { get; set; }
        public string PrintDocument { get; set; }
    }
}
