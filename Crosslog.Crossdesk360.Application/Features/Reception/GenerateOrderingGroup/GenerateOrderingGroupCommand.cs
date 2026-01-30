using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using static Crosslog.Crossdesk360.Domain.Results.ReceptionResults;

namespace Crosslog.Crossdesk360.Application.Features.GenerationEnsemble.GenerateOrderingGroup
{
    public class GenerateOrderingGroupCommand: IRequest<Result>
    {
        public List<CommandeFournisseurResult> SelectedCF { get; set; } = new();
        public int? SupplierArrivalRetailId { get; set; }
        public List<string> SupplierOrderNumbers { get; set; } = new();
        public int ParcelCount { get; set; }
        public string PrinterName { get; set; } = string.Empty; 
    }
}
