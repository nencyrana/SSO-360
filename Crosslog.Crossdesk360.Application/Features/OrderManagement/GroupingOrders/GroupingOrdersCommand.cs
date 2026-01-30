using Crosslog.Crossdesk360.Application.Features.OrderManagement.GetOrdersForInstructionDocumentaire;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.OrderManagement.GroupingOrders
{
    public class GroupingOrdersCommand: IRequest<Result>
    {
        public List<SelectedItem> SelectedItems { get; set; } = new();
        public bool ShouldPalletize { get; set; }
        public List<GetOrdersForInstructionDocumentaireResult> Orders { get; set; } = new();
    }

    public class SelectedItem
    {
        public string Type { get; set; } = string.Empty;
        public int Value { get; set; }
    }
}
