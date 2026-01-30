namespace Crosslog.Crossdesk360.Domain.Models
{
    public class OrderDetail
    {
        public string OrderNumber { get; set; }
        public int CustomerId { get; set; }
        public string CarrierName { get; set; }
        public string CarrierCode { get; set; }
        public string CollectName { get; set; }
        public int? BurstGlobalId { get; set; }
        public int? TemporaryPackId { get; set; }
        public int? BurstGlobalGroupId { get; set; }
        public int? ProcessType { get; set; }
        public string OrderNature { get; set; }
        public decimal? Gauge { get; set; }

    }
    public class Parceling
    {
        public int ProductId { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string ProductType { get; set; }
        public string PictureUrl { get; set; }
        public string BarCode { get; set; }
        public string ExternalCode { get; set; }
        public string BarCodeInternal { get; set; }
        public int Quantity { get; set; }
        public string? ProductBarCode { get; set; }
        public string? ProductLotCode { get; set; }
        public string? ProductVariantCode { get; set; }
        public int? ProductVariantQuantity { get; set; }
        public int? PickingLotQuantity { get; set; }

    }
    public class ParcelingCustomer
    {
        public int CustomerId { get; set; }
        public string Name { get; set; }
        public string ImageURL { get; set; }
        public string Code { get; set; }
        public int PackageTypeId { get; set; }
        public int PackageTypeCategoryId { get; set; }
        public int PackageTypeCode { get; set; }
        public string Label { get; set; }
        public string Comment { get; set; }
        public decimal Weight { get; set; }
        public decimal Volume { get; set; }
        public decimal Length { get; set; }
        public decimal Width { get; set; }
        public decimal Height { get; set; }
        public int PickAndPack { get; set; }
        public int ByDefault { get; set; }
        public int Type { get; set; }
    }
    public class ParcelingCustomerEntity
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string ImageURL { get; set; }

        public List<ParcelingPackageTypeCustomerEntity> PackageTypes { get; set; }
    }
    public class ParcelingPackageTypeCustomerEntity
    {
        public int PackageTypeCode
        {
            get; set;
        }
        public string Label
        {
            get; set;
        }
        public string Comment
        {
            get; set;
        }
        public decimal Weight
        {
            get; set;
        }
        public decimal Volume
        {
            get; set;
        }
        public decimal Length
        {
            get; set;
        }
        public decimal Width
        {
            get; set;
        }
        public decimal Height
        {
            get; set;
        }
        public int PickAndPack
        {
            get; set;
        }
        public int ByDefault
        {
            get; set;
        }
        public int Type
        {
            get; set;
        }
    }
    public class OrderLines
    {
        public ProductData Product { get; set; }
        public int? Quantity { get; set; }

        public OrderLines()
        {
            Product = new ProductData();
        }
    }
    public class ProductData
    {

        public int ProductId { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string ProductType { get; set; }
        public string PictureUrl { get; set; }
        public string BarCode { get; set; }
        public string ExternalCode { get; set; }
        public string BarCodeInternal { get; set; }
        public List<string> ProductBarCode { get; set; }
        public List<ParcellingPickingLotEntity> PickingLotEntity { get; set; }
        public List<ParcellingProductVariantEntity> ProductVariantEntity { get; set; }

        public ProductData()
        {
            ProductBarCode = new List<string>();
            PickingLotEntity = new List<ParcellingPickingLotEntity>();
            ProductVariantEntity = new List<ParcellingProductVariantEntity>();
        }
    }
    public class ParcellingPickingLotEntity
    {
        public string ProductLotCode { get; set; }
        public string? ProductCode { get; set; }
        public int? Quantity { get; set; }
    }
    public class ParcellingProductVariantEntity
    {
        public string ProductVariantCode { get; set; }
        public int? ProductVariantQuantity { get; set; }
    }
    public class ParcellingProductVariantEntityComparer : IEqualityComparer<ParcellingProductVariantEntity>
    {
        public bool Equals(ParcellingProductVariantEntity x, ParcellingProductVariantEntity y)
        {
            return x is null && y is null ? true :
                   x is null || y is null ? false :
                   x.ProductVariantCode == y.ProductVariantCode;
        }

        public int GetHashCode(ParcellingProductVariantEntity entity) => entity?.ProductVariantCode?.GetHashCode() ?? 0;
    }
    public class ParcellingPickingLotEntityComparer : IEqualityComparer<ParcellingPickingLotEntity>
    {
        public bool Equals(ParcellingPickingLotEntity x, ParcellingPickingLotEntity y)
        {
            return x is null && y is null ? true :
                   x is null || y is null ? false :
                   x.ProductLotCode == y.ProductLotCode;
        }

        public int GetHashCode(ParcellingPickingLotEntity entity) => entity?.ProductLotCode?.GetHashCode() ?? 0;
    }
}
