namespace Crosslog.Crossdesk360.Application.Features.Stockage.Retour.Results
{
    public class OrderingGroupEntity
    {
        #region Propriété
        public int OrderingGroupId
        {
            get; set;
        }
        public int GroupNumber
        {
            get; set;
        }
        public int CustomerId
        {
            get; set;
        }
        public int? LocationIdSource
        {
            get; set;
        }
        public string CustomerCode
        {
            get; set;
        }
        public string EventStock
        {
            get; set;
        }
        public int CustomsDeclarationId
        {
            get; set;
        }
        public int SupplierArrivalRetailId
        {
            get; set;
        }
        public string ProductCode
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
        public string ExternalCode
        {
            get; set;
        }
        public string ProductLotCode
        {
            get; set;
        }
        public string ProductVariantCode
        {
            get; set;
        }
        public string EventSource
        {
            get; set;
        }
        public int QuantityPicking
        {
            get; set;
        }
        public int QuantityReserve
        {
            get; set;
        }
        public int QuantityReserved
        {
            get; set;
        }
        public int QuantityRebut
        {
            get; set;
        }
        public int NbReference
        {
            get; set;
        }
        public int QuantityTransfert
        {
            get; set;
        }
        public string Login
        {
            get; set;
        }
        public DateTime CreatedDate
        {
            get; set;
        }
        public DateTime ReceiptTime
        {
            get; set;
        }
        public string ReceiptLogin
        {
            get; set;
        }
        public DateTime OrderedTime
        {
            get; set;
        }
        public DateTime? SupplierArrivalRetailDate
        {
            get; set;
        }
        public string OrderedLogin
        {
            get; set;
        }
        public string Sector
        {
            get; set;
        }
        public string CustomerGroupNames
        {
            get; set;
        }
        #endregion
    }
}
