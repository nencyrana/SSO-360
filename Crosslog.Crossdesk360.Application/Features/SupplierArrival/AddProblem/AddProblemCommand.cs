using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.SupplierArrival.AddProblem
{
    public class AddProblemCommand: IRequest<Result>
    {
        public List<int> ArrivalRetailIds { get; set; } = new();
        public string Comment { get; set; } = string.Empty;
    }
}
