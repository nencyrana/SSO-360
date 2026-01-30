namespace Crosslog.Crossdesk360.Domain.Results
{
    public class PickingResult
    {
        public int BurstId
        {
            get; set;
        }
        public int BurstModelId
        {
            get; set;
        }
        public int LotManaged
        {
            get; set;
        }
        public string OrderNumber
        {
            get; set;
        }
        public string ProductName
        {
            get; set;
        }
        public string ShowProductNameOnPreparing
        {
            get; set;
        }
        public string ProductCode
        {
            get; set;
        }
        public string ExternalCode
        {
            get; set;
        }
        public string BarCode
        {
            get; set;
        }
        public string BarCodeInternal
        {
            get; set;
        }
        public string Label
        {
            get; set;
        }
        public string Zone
        {
            get; set;
        }
        public string Sector
        {
            get; set;
        }
        public string Location
        {
            get; set;
        }
        public string ProductVariantLabel
        {
            get; set;
        }
        public int ProductVariantQuantity
        {
            get; set;
        }
        public int SerialNumberManagement
        {
            get; set;
        }
        public int PreparationInstruction
        {
            get; set;
        }
        public int LocationId
        {
            get; set;
        }
        public string Login
        {
            get; set;
        }
        public int Quantity
        {
            get; set;
        }
        public int CurrentQuantity
        {
            get; set;
        }
        public int CurrentOrderQuantity
        {
            get; set;
        }
        public string PickingOrder
        {
            get; set;
        }
        public int PickingBlocked
        {
            get; set;
        }
        public bool IsInLot
        {
            get; set;
        }
        public string DetailLabel { get; set; }
        public string DetailValue { get; set; }
        public List<ProductLotResult> Lots
        {
            get; set;
        }
        public List<ProductVariantResult> PickedVariants
        {
            get; set;
        }
        public List<ProductVariantResult> AvailableVariants
        {
            get; set;
        }
    }

    public class GetZoneResult
    {
        public int ZoneId { get; set; }
        public string Label { get; set; }
    }
    public class GeSectorResult
    {
        public int SectorId { get; set; }
        public string Label { get; set; }
    }
    public class PickingPageLoadResult
    {
        public List<PickingResult> PickingResults { get; set; } = [];
        public List<GetZoneResult?> Zones { get; set; } = [];
        public List<GeSectorResult> Sectors { get; set; } = [];
        public Dictionary<string, List<string>> DicoLocationReference { get; set; } = new();
        public Dictionary<string, string> DicoLocationProduct { get; set; } = new();
        public string NextLocation { get; set; }
        public int CustomerId { get; set; }
    }

}
