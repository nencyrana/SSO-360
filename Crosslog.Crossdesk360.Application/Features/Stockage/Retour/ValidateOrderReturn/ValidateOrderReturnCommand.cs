using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.Results;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Stockage.Retour.ValidateOrderReturn
{
    public class ValidateOrderReturnCommand : IRequest<Result>
    {
        public int OrderReturnId { get; set; }
        public string OrderNumber { get; set; }
        public string ProductCode { get; set; }
        public string QualityCode { get; set; }
        public string Comment { get; set; }
        public int Quantity { get; set; }
        public string GroupNumber { get; set; }
        public string CustomerName { get; set; }
        public string ReturnNumber { get; set; }
        public int State { get; set; }
        public string MotiveCode { get; set; }
        public string PrinterName { get; set; }
        public string Etiquette { get; set; }
    }
    public class ValidateRetourRetailRequest
    {
        public int CustomerId { get; set; }
        public OrderReturnResult OrderReturnResult { get; set; }
        public OrderReturnResult.LineResult LineResult { get; set; }
        public OrderReturnResult.LineResult.LineInformationResult[] LineInformationResult { get; set; }
        public string GroupNumber { get; set; }
        public string Login { get; set; }
        public int Quantity { get; set; }
    }
}
