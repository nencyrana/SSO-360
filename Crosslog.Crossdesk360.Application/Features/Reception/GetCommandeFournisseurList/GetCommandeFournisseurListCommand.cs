using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Reception.GetCommandeFournisseurList
{
    public class GetCommandeFournisseurListCommand: IRequest<Result>
    {
        #region Property
        public string Number { get; set; }
        public string SupplierName { get; set; }
        public List<string> ProductsCodes { get; set; }
        public string ProductLabel { get; set; }
        public int ArrivalId { get; set; }
        #endregion

        #region Constructor
        public GetCommandeFournisseurListCommand()
        {
            Number = string.Empty;
            SupplierName = string.Empty;
            ProductsCodes = new List<string>();
            ProductLabel = string.Empty;
        }
        #endregion
    }
}
