using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.Results;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Reception.ValidateReception
{
    public class ValidateReceptionCommand: IRequest<Result>
    {
        public int QuantityPicking { get; set; }
        public int QuantityReserve { get; set; }
        public int QuantityCrossdocking { get; set; }
        public decimal Weight { get; set; }
        public string BarCodeInternal { get; set; }
        public LigneCommandeFournisseurEntity CurrentLigneCommandeFournisseur { get; set; }
        public int ParcelQuantity { get; set; }
        public string PrinterName { get; set; }
        public DateTime? DateLot { get; set; }
        public string LotCode { get; set; }
        public int GroupNumberField { get; set; }
        public int ParcelLotQuantity { get; set; }
        public int GroupNumberReserveField { get; set; }
        public int SupplierArrivalRetailId { get; set; }
        public string ProductVariantCode { get; set; }
        public bool DynamicCF { get; set; }
        public string Sector { get; set; }
    }
}
