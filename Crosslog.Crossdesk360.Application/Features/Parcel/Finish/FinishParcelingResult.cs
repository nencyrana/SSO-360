using Crosslog.Crossdesk360.Domain.Results;

namespace Crosslog.Crossdesk360.Application.Features.Parcel.Finish
{
    public class FinishParcelingResult
    {
        #region Propriete
        public Guid PackId
        {
            get; set;
        }
        public int CustomerId
        {
            get; set;
        }
        public int WarehouseId
        {
            get; set;
        }
        public string CustomerCode
        {
            get; set;
        }
        public string CustomerName
        {
            get; set;
        }
        public int OrderId
        {
            get; set;
        }
        public int CarrierId
        {
            get; set;
        }
        public int UserId
        {
            get; set;
        }
        public int PackStateId
        {
            get; set;
        }
        public string PackNumber
        {
            get; set;
        }
        public string? PackNumberExternal //null
        {
            get; set;
        }
        public string TrackingNumber
        {
            get; set;
        }
        public string TrackingUrl
        {
            get; set;
        }
        public string? TrackingNumberReturn//null
        {
            get; set;
        }
        public string? PackageInformation1//null
        {
            get; set;
        }
        public string? PackageInformation2//null
        {
            get; set;
        }
        public string OrderNumber
        {
            get; set;
        }
        public decimal WeightEstablished
        {
            get; set;
        }
        public decimal WeightEntered
        {
            get; set;
        }
        public string PackStateCodeExternal
        {
            get; set;
        }
        public string CarrierCode
        {
            get; set;
        }
        public string? CarrierName//null
        {
            get; set;
        }
        public string CollectName
        {
            get; set;
        }
        public string? Login//null
        {
            get; set;
        }
        public string? PackageTypeCode//null
        {
            get; set;
        }
        public string PackageTypeLabel
        {
            get; set;
        }
        public string WeightUnit
        {
            get; set;
        }
        public string ParcelBarCode
        {
            get; set;
        }
        public PackageTypeEntity PackageType
        {
            get; set;
        }
        public int TemporaryPackId
        {
            get; set;
        }
        public int MasterPackId
        {
            get; set;
        }
        public decimal Amount
        {
            get; set;
        }
        public string ParcelId
        {
            get; set;
        }
        public bool AddPackWeight
        {
            get; set;
        }
        public int GenerateTime
        {
            get; set;
        }
        public decimal Height
        {
            get; set;
        }
        public decimal Width
        {
            get; set;
        }
        public decimal Length
        {
            get; set;
        }
        public decimal Volume
        {
            get; set;
        }

        public int PackCount
        {
            get; set;
        }
        public int CarrierPackCount
        {
            get; set;
        }

        public string? CustomerGroupName//null
        {
            get; set;
        }

        public FinishParcelingResult[]? OrphansPacks//null
        {
            get; set;
        }
        public DateTime CreatedDate
        {
            get; set;
        }
        public DateTime? FinishPackTime//null
        {
            get; set;
        }
        public DateTime? MinFinishPackTime//null
        {
            get; set;
        }
        public DateTime? CarrierMinFinishPackTime
        {
            get; set;
        }
        public string? BtnSend//null
        {
            get; set;
        }
        public byte[] DocumentContent
        {
            get; set;
        }

        public DocumentContent[] Documents
        {
            get; set;
        }
        public List<PackRetailEntity> PackRetailEntities
        {
            get; set;
        }
        public List<PackEventEntity>? Events//null
        {
            get; set;
        }
        public decimal WeightVolume
        {
            get; set;
        }
        public DateTime? MasterPackCreatedDate { get; set; }

        public string? BtnUnloadMasterPack//null
        {
            get; set;
        }
        public DateTime? SortingTime { get; set; }
        #endregion
        public bool? IsPrintableOrder { get; set; }
        public decimal WeightTransmittedToCarrier
        {
            get; set;
        }

        #region Constructeur
        public FinishParcelingResult()
        {
            PackRetailEntities = new List<PackRetailEntity>();
            PackageType = new PackageTypeEntity();
        }
        #endregion

    }
    public class PackageTypeEntity
    {
        #region Propriete
        public int PackageTypeId { get; set; }
        public int PackageTypeCode { get; set; }
        public string Label { get; set; }
        public decimal Weight { get; set; }
        public decimal Volume { get; set; }
        public decimal Length { get; set; }
        public decimal Width { get; set; }
        public decimal Height { get; set; }
        public int Default { get; set; }
        #endregion

        #region Constructeur
        public PackageTypeEntity()
        {

        }
        #endregion
    }
    public class DocumentContent
    {
        public Guid DocumentId { get; set; }
        public Byte[] Content { get; set; }
        public string DocumentType { get; set; }
    }
    public class PackRetailEntity
    {
        public int PackRetailId
        {
            get; set;
        }
        public string ProductCode
        {
            get; set;
        }
        public int? Quantity
        {
            get; set;
        }
        public int? OrderLineNumber
        {
            get; set;
        }
        public string CustomsNomenclature
        {
            get; set;
        }
        public string OriginCountry
        {
            get; set;
        }
        public decimal? UnitWeight
        {
            get; set;
        }
        public ProductLotResult[] ProductLotResults
        {
            get; set;
        }
        public ProductVariantResult[] ProductVariantResults { get; set; }
    }
    public class PackEventEntity
    {
        #region Propriete
        public string Code { get; set; }
        public DateTime Date { get; set; }
        #endregion
        #region Constructeur
        public PackEventEntity()
        {
        }
        #endregion
    }

    public class LoginRequest
    {
        public string username { get; set; }
        public string password { get; set; }
    }
}
