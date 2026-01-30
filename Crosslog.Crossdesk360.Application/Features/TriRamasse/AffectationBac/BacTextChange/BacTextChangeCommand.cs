using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.TriRamasse.AffectationBac.BacTextChange
{
    public class BacTextChangeCommand : IRequest<Result>
    {
        public int BurstId { get; set; }
        public string Bac {  get; set; }
        public string Emplacement { get; set; }
    }
}
