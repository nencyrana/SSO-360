using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Domain.Results
{
    public class ProductRetailResult
    {
        public string BarCode { get; set; }
        public string BarCodeInternal { get; set; }
        public string ProductCode { get; set; }
        public string ProductCodeExternal { get; set; }
        public string ProductBillingType { get; set; }
        public string ProductLocationType { get; set; }
        public int Quantity { get; set; }
        public int QuantityRebut { get; set; }
        public int QuantityReserve { get; set; }
        public int QuantityReceipt { get; set; }
        public int QuantityReserveReceipt { get; set; }
        public int QuantityRebutReceipt { get; set; }
        public int QuantityTransfertReceipt { get; set; }
        public int MaxPicking { get; set; }
        public int ResupplyThreshold { get; set; }
        public string? PickingSector { get; set; }
        public int? ProductAssortmentId { get; set; }
        public string? Model { get; set; }
        public string? Size { get; set; }
        public string? Color { get; set; }
        public decimal UnitPriceTTC { get; set; }
        public decimal? WeeeAmount { get; set; }
        public string Title { get; set; }
        public int? CodeTVA { get; set; }
        public bool HaveLot { get; set; }
        public decimal? Weight { get; set; }
        public string? PackageCode { get; set; }
    }
}
