using Crosslog.Crossdesk360.Domain;
using Crosslog.Crossdesk360.Domain.Models;
using Crosslog.Crossdesk360.Domain.Models.GlobalTools;
using Microsoft.EntityFrameworkCore;

namespace Crosslog.Crossdesk360.Infrastructure.DataContext
{
    public class GlobalCustomerDbContext : DbContext
    {
        public GlobalCustomerDbContext(DbContextOptions<GlobalCustomerDbContext> options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<AuthenticationUser>(entity =>
            {
                entity.Property(e => e.NeverTracking).HasDefaultValue(0);
                entity.Property(e => e.Connected).HasDefaultValue(0);
                entity.Property(e => e.ChangePassword).HasDefaultValue(0);
                entity.Property(e => e.PasswordNumberAttempt).HasDefaultValue(0);
                entity.Property(e => e.Skin).HasDefaultValue((short)0);
                entity.Property(e => e.Homepage).HasDefaultValue("");
                entity.Property(e => e.TraceWebService).HasDefaultValue(0);
                entity.Property(e => e.Internal).HasDefaultValue(0);
                entity.Property(e => e.TraceFlow).HasDefaultValue((short)1);
                entity.Property(e => e.AgreementLevel).HasDefaultValue((short)0);
            });

            modelBuilder.Entity<Product>(entity =>
            {
                // Configure primary key
                entity.HasKey(e => e.ProductId);

                // Configure properties
                entity.Property(e => e.CustomerId)
                    .IsRequired();

                entity.Property(e => e.ProductCode)
                    .HasMaxLength(70)
                    .IsRequired(false); // Nullable

                entity.Property(e => e.ProductCodeSecondary)
                    .HasMaxLength(70)
                    .IsRequired(false); // Nullable

                entity.Property(e => e.CreatedDate)
                    .IsRequired(false); // Nullable

                entity.Property(e => e.UpdatedDate)
                    .IsRequired(false); // Nullable

                entity.Property(e => e.TvaCode)
                    .HasDefaultValue(0);

                entity.Property(e => e.BarCode)
                    .HasMaxLength(60)
                    .HasDefaultValue(string.Empty);

                entity.Property(e => e.ProductName)
                    .HasMaxLength(120)
                    .HasDefaultValue(string.Empty);

                entity.Property(e => e.UnitPriceIncludingTva)
                    .HasColumnType("decimal(8,2)")
                    .IsRequired(false); // Nullable

                entity.Property(e => e.Supplier)
                    .HasMaxLength(30)
                    .IsRequired(false); // Nullable

                entity.Property(e => e.Department)
                    .HasMaxLength(20)
                    .IsRequired(false); // Nullable

                entity.Property(e => e.Family)
                    .HasMaxLength(20)
                    .IsRequired(false); // Nullable

                entity.Property(e => e.SubFamily)
                    .HasMaxLength(20)
                    .IsRequired(false); // Nullable

                entity.Property(e => e.Quantity)
                    .HasDefaultValue(0);

                entity.Property(e => e.ReservedQuantity)
                    .HasDefaultValue(0);

                entity.Property(e => e.Description)
                    .HasMaxLength(1000)
                    .IsRequired(false); // Nullable

                entity.Property(e => e.Weight)
                    .HasColumnType("decimal(8,3)")
                    .HasDefaultValue(0.000m);

                entity.Property(e => e.Type)
                    .HasMaxLength(1)
                    .HasDefaultValue('P');

                entity.Property(e => e.AlertThreshold)
                    .HasDefaultValue(0);

                entity.Property(e => e.Nature)
                    .HasMaxLength(1)
                    .HasDefaultValue('0');

                entity.Property(e => e.WarehouseCode)
                    .HasMaxLength(3)
                    .HasDefaultValue(string.Empty);

                entity.Property(e => e.RubbishQuantity)
                    .HasDefaultValue(0);

                entity.Property(e => e.ExternalCode)
                    .HasMaxLength(30)
                    .HasDefaultValue(string.Empty);

                entity.Property(e => e.ReceiptFlag)
                    .HasMaxLength(1)
                    .HasDefaultValue('0');

                entity.Property(e => e.SerialNumberManagement)
                    .HasDefaultValue(0);

                entity.Property(e => e.PictureUrl)
                    .HasMaxLength(200)
                    .IsRequired(false); // Nullable

                entity.Property(e => e.CalculatedWeight)
                    .HasColumnType("decimal(8,3)")
                    .HasDefaultValue(0.000m);

                entity.Property(e => e.Comment)
                    .HasColumnType("tinytext")
                    .IsRequired(false); // Nullable

                entity.Property(e => e.UnitPurchasePrice)
                    .HasColumnType("decimal(8,2)")
                    .HasDefaultValue(0.00m);

                entity.Property(e => e.Volume)
                    .HasColumnType("decimal(8,3)")
                    .HasDefaultValue(0.000m);

                entity.Property(e => e.Length)
                    .HasColumnType("decimal(8,3)")
                    .HasDefaultValue(0.000m);

                entity.Property(e => e.Width)
                    .HasColumnType("decimal(8,3)")
                    .HasDefaultValue(0.000m);

                entity.Property(e => e.Height)
                    .HasColumnType("decimal(8,3)")
                    .HasDefaultValue(0.000m);

                entity.Property(e => e.AvailabilityTypeCode)
                    .HasDefaultValue(0);

                entity.Property(e => e.ProductLifeCycleCode)
                    .HasMaxLength(1)
                    .HasDefaultValue('0');

                entity.Property(e => e.WeeeAmount)
                    .HasColumnType("decimal(8,2)")
                    .IsRequired(false); // Nullable

                entity.Property(e => e.CategoryTypeCode)
                    .HasDefaultValue(0);

                entity.Property(e => e.GaugeUnit)
                    .HasMaxLength(3)
                    .IsRequired(false); // Nullable

                entity.Property(e => e.LotManaged)
                    .IsRequired(false); // Nullable

                entity.Property(e => e.BarCodeInternal)
                    .HasMaxLength(60)
                    .IsRequired(false); // Nullable

                entity.Property(e => e.ReceiptQuantity)
                    .HasDefaultValue(0);

                entity.Property(e => e.ReceiptReserveQuantity)
                    .HasDefaultValue(0);

                entity.Property(e => e.ReceiptRubbishQuantity)
                    .HasDefaultValue(0);

                entity.Property(e => e.ReceiptTransfertQuantity)
                    .HasDefaultValue(0);

                entity.Property(e => e.ResupplyThreshold)
                    .HasDefaultValue(0);

                entity.Property(e => e.PickingQuantity)
                    .HasDefaultValue(0);

                entity.Property(e => e.PackingTypeCode)
                    .HasMaxLength(20)
                    .IsRequired(false); // Nullable

                entity.Property(e => e.ProductCodeInformation)
                    .HasMaxLength(20)
                    .IsRequired(false); // Nullable

                entity.Property(e => e.DefaultLocationType)
                    .HasMaxLength(1)
                    .IsRequired(false); // Nullable

                entity.Property(e => e.LastPickingDate)
                    .IsRequired(false); // Nullable

                entity.Property(e => e.PickingType)
                    .HasMaxLength(1)
                    .HasDefaultValue('P');

                entity.Property(e => e.ExpiredDay)
                    .IsRequired(false); // Nullable

                entity.Property(e => e.ProductBillingTypeId)
                    .IsRequired(false); // Nullable

                entity.Property(e => e.MultiPack)
                    .HasDefaultValue(0);

                entity.Property(e => e.Model)
                    .HasMaxLength(20)
                    .IsRequired(false); // Nullable

                entity.Property(e => e.Size)
                    .HasMaxLength(15)
                    .IsRequired(false); // Nullable

                entity.Property(e => e.Color)
                    .HasMaxLength(30)
                    .IsRequired(false); // Nullable

                entity.Property(e => e.Reconditioning)
                    .HasDefaultValue(0);

                entity.Property(e => e.StockRatio)
                    .HasColumnType("decimal(8,2)")
                    .IsRequired(false); // Nullable

                entity.Property(e => e.SerialNumber)
                    .HasDefaultValue(0);

                entity.Property(e => e.GasVolume)
                    .HasColumnType("decimal(6,3)")
                    .HasDefaultValue(0.000m);

                entity.Property(e => e.AlcoholVolume)
                    .HasColumnType("decimal(6,3)")
                    .HasDefaultValue(0.000m);

                entity.Property(e => e.PickingSector)
                    .HasMaxLength(6)
                    .IsRequired(false); // Nullable

                entity.Property(e => e.CustomsNomenclature)
                    .HasMaxLength(17)
                    .IsRequired(false); // Nullable

                entity.Property(e => e.OriginCountry)
                    .HasMaxLength(2)
                    .IsRequired(false); // Nullable

                entity.Property(e => e.ProductAssortmentId)
                    .IsRequired(false); // Nullable

                entity.Property(e => e.PreparationInstruction)
                    .HasDefaultValue(0);

                entity.Property(e => e.SecurityQuantity)
                    .HasDefaultValue(0);

                entity.Property(e => e.DangerousIdentificationNumber)
                    .HasMaxLength(10)
                    .IsRequired(false); // Nullable

                entity.Property(e => e.DangerousRiskSymbol)
                    .HasMaxLength(10)
                    .IsRequired(false); // Nullable

                entity.Property(e => e.DangerousTechnicalName)
                    .HasMaxLength(30)
                    .IsRequired(false); // Nullable

                entity.Property(e => e.DangerousPackingInstruction)
                    .HasMaxLength(40)
                    .IsRequired(false); // Nullable

                entity.Property(e => e.ProductSupplierId)
                    .IsRequired(false); // Nullable

                entity.Property(e => e.MidFactory)
                    .HasMaxLength(20)
                    .IsRequired(false); // Nullable

                modelBuilder.Entity<SupplierOrder>()
                    .HasMany(o => o.SupplierOrderRetails)
                    .WithOne()
                    .HasForeignKey(r => new { r.CustomerId, r.OrderNumber })
                    .HasPrincipalKey(o => new { o.CustomerId, o.OrderNumber });

                modelBuilder.Entity<SupplierOrder>()
                    .HasMany(o => o.StockEvent)
                    .WithOne()
                    .HasForeignKey(e => new { e.CustomerId, e.MovementId })
                    .HasPrincipalKey(o => new { o.CustomerId, o.OrderNumber });
            });
        }

        public DbSet<CustomerParameter> CustomerParameters { get; set; }
        public DbSet<CustomerParameterSetting> CustomerParameterSettings { get; set; }
        public DbSet<AuthenticationUser> AuthenticationUser { get; set; }
        public DbSet<OrderReturn> OrderReturn { get; set; }
        public DbSet<OrderReturnMotive> OrderReturnMotive { get; set; }
        public DbSet<OrderReturnProductQuality> OrderReturnProductQuality { get; set; }
        public DbSet<OrderBox> OrderBox { get; set; }
        public DbSet<Order> Order { get; set; }
        public DbSet<Carrier> Carrier { get; set; }
        public DbSet<BurstGlobal> BurstGlobal { get; set; }
        public DbSet<RecordLock> RecordLock { get; set; }
        public DbSet<Pack> Pack { get; set; }
        public DbSet<PackReturn> PackReturn { get; set; }
        public DbSet<DeliveryAddress> DeliveryAddress { get; set; }
        public DbSet<Country> Country { get; set; }
        public DbSet<Province> Province { get; set; }
        public DbSet<OrderLine> OrderLine { get; set; }
        public DbSet<OrderSerialNumber> OrderSerialNumber { get; set; }
        public DbSet<Brand> Brand { get; set; }
        public DbSet<OrderNature> orderNature { get; set; }
        public DbSet<PreparationZone> PreparationZone { get; set; }
        public DbSet<PrinterAddress> PrinterAddress { get; set; }
        public DbSet<Domain.Models.Warehouse> Warehouse { get; set; }
        public DbSet<OrderState> OrderState { get; set; }
        public DbSet<OrderReturnEvent> OrderReturnEvent { get; set; }
        public DbSet<OrderReturnRetailInformation> OrderReturnRetailInformation { get; set; }
        public DbSet<ProductLot> ProductLot { get; set; }
        public DbSet<OrderingGroup> OrderingGroup { get; set; }
        public DbSet<Customer> Customer { get; set; }
        public DbSet<Event> Event { get; set; }
        public DbSet<StockVerification> StockVerification { get; set; }
        public DbSet<Location> Location { get; set; }
        public DbSet<CarrierIncoterm> CarrierIncoterm { get; set; }
        public DbSet<OrderDocument> OrderDocument { get; set; }
        public DbSet<OrderParameter> OrderParameter { get; set; }
        public DbSet<OrderGroup> OrderGroup { get; set; }
        public DbSet<BillingAddress> BillingAddress { get; set; }
        public DbSet<PackRetail> PackRetail { get; set; }
        public DbSet<TaxRate> TaxRate { get; set; }
        public DbSet<OrderExpeditor> OrderExpeditor { get; set; }
        public DbSet<OrderLineComplement> OrderLineComplement { get; set; }
        public DbSet<OrderLineLot> OrderLineLot { get; set; }
        public DbSet<OrderLogisticProcedure> OrderLogisticProcedure { get; set; }
        public DbSet<LogisticProcedure> LogisticProcedure { get; set; }
        public DbSet<PackageType> PackageType { get; set; }
        public DbSet<City> City { get; set; }
        public DbSet<OrderNatureIntegrationRule> OrderNatureIntegrationRule { get; set; }
        public DbSet<CarrierServiceError> CarrierServiceError { get; set; }
        public DbSet<CarrierService> CarrierService { get; set; }
        public DbSet<CarrierDelay> CarrierDelay { get; set; }
        public DbSet<CarrierOption> CarrierOption { get; set; }
        public DbSet<CarrierParameter> CarrierParameter { get; set; }
        public DbSet<CountryIncoterm> CountryIncoterm { get; set; }
        public DbSet<StockMovement> StockMovement { get; set; }
        public DbSet<AuthenticationUserBrand> AuthenticationUserBrand { get; set; }
        public DbSet<ClaimNature> ClaimNature { get; set; }
        public DbSet<ClaimRecipient> ClaimRecipient { get; set; }
        public DbSet<ClaimRetail> ClaimRetail { get; set; }
        public DbSet<Claim> Claim { get; set; }
        public DbSet<ClaimEvent> ClaimEvent { get; set; }
        public DbSet<ClaimType> ClaimType { get; set; }
        public DbSet<Counter> Counter { get; set; }
        public DbSet<TemporaryPack> TemporaryPack { get; set; }
        public DbSet<StockSupport> StockSupport { get; set; }
        public DbSet<StockSupportType> StockSupportType { get; set; }
        public DbSet<StockSupportProduct> StockSupportProduct { get; set; }
        public DbSet<CustomerTransportPlanRule> CustomerTransportPlanRule { get; set; }
        public DbSet<ProductType> ProductType { get; set; }
        public DbSet<ProductLifecycle> ProductLifecycle { get; set; }
        public DbSet<CategoryType> CategoryType { get; set; }
        public DbSet<ProductVariant> ProductVariant { get; set; }
        public DbSet<ProductNature> ProductNature { get; set; }
        public DbSet<Trace> Trace { get; set; }
        public DbSet<Language> Language { get; set; }
        public DbSet<ProductSupplier> ProductSupplier { get; set; }
        public DbSet<ProductBundle> ProductBundle { get; set; }
        public DbSet<MappingImport> MappingImport { get; set; }
        public DbSet<MappingImportRetail> MappingImportRetail { get; set; }
        public DbSet<MappingField> MappingField { get; set; }
        public DbSet<MappingImportCarrier> MappingImportCarrier { get; set; }
        public DbSet<ProductAssortment> ProductAssortment { get; set; }
        public DbSet<Truck> Truck { get; set; }
        public DbSet<TruckRetail> TruckRetail { get; set; }
        public DbSet<MasterPack> MasterPack { get; set; }
        public DbSet<OrderGrouping> OrderGrouping { get; set; }
        public DbSet<EasyColisCommunication> EasyColisCommunication { get; set; }
        public DbSet<ClaimState> ClaimState { get; set; }
        public DbSet<ProductBillingType> ProductBillingType { get; set; }
        public DbSet<ClaimReminder> ClaimReminder { get; set; }
        public DbSet<ClaimCategory> ClaimCategory { get; set; }
        public DbSet<CustomerParameterValue> CustomerParameterValue { get; set; }
        public DbSet<ProductBarCode> ProductBarCode { get; set; }
        public DbSet<CarrierInternalHub> CarrierInternalHub { get; set; }
        public DbSet<CustomerGroup> CustomerGroup { get; set; }
        public DbSet<CustomerGroupCustomer> CustomerGroupCustomer { get; set; }
        public DbSet<BurstPack> BurstPack { get; set; }
        public DbSet<StockEvent> StockEvent { get; set; }
        public DbSet<SupplierArrivalContact> SupplierArrivalContact { get; set; }
        public DbSet<SupplierArrival> SupplierArrival { get; set; }
        public DbSet<SupplierArrivalRetail> SupplierArrivalRetail { get; set; }
        public DbSet<SupplierArrivalCommunication> SupplierArrivalCommunication { get; set; }
        public DbSet<SupplierOrder> SupplierOrder { get; set; }
        public DbSet<BurstRetail> BurstRetail { get; set; }
        public DbSet<Burst> Burst { get; set; }
        public DbSet<PickingLot> PickingLot { get; set; }
        public DbSet<SortingLocation> SortingLocation { get; set; }
        public DbSet<SupplierOrderRetail> SupplierOrderRetail { get; set; }
        public DbSet<SupplierOrderEvent> SupplierOrderEvent { get; set; }
        public DbSet<CustomsDeclaration> CustomsDeclaration { get; set; }
        public DbSet<ProductSerialNumber> ProductSerialNumber { get; set; }
        public DbSet<SupplierOrderState> SupplierOrderState { get; set; }
        public DbSet<StockState> StockState { get; set; }
        public DbSet<BurstDocking> BurstDocking { get; set; }
        public DbSet<InvoiceCounter> InvoiceCounter { get; set; }
        public DbSet<OrderingGroupPack> OrderingGroupPack { get; set; }
        public DbSet<TracingGeneric> TracingGeneric { get; set; }
        public DbSet<TracingGenericCustomer> TracingGenericCustomer { get; set; }
        public DbSet<TracingGenericType> TracingGenericType { get; set; }
        public DbSet<LocationType> LocationType { get; set; }
        public DbSet<ProductAssortmentRetail> ProductAssortmentRetail { get; set; }
        public DbSet<ProductBillingTypeEvent> ProductBillingTypeEvent { get; set; }
        public DbSet<ProductVariantAction> ProductVariantAction { get; set; }
        public DbSet<Restock> Restock { get; set; }
		public DbSet<Inventory> Inventory { get; set; }
		public DbSet<Zone> Zone { get; set; }
		public DbSet<SortingInitial> SortingInitial { get; set; }
		public DbSet<SortingExceptionRecord> SortingException { get; set; }
		public DbSet<BurstModel> BurstModel{ get; set; }
		public DbSet<SortingLocationRetail> SortingLocationRetail { get; set; }
		public DbSet<ProductSearch> ProductSearch { get; set; }
		public DbSet<PackagingInstruction> PackagingInstruction { get; set; }
		public DbSet<ProductInOrderPackagingInstruction> ProductInOrderPackagingInstruction { get; set; }
		public DbSet<ProductComponent> ProductComponent { get; set; }
        public DbSet<MasterAirWayBill> MasterAirWayBill { get; set; }
        public DbSet<MasterAirWayBill> HouseAirWaybill { get; set; }
        public DbSet<MasterAirWayBillEvent> MasterAirWayBillEvent { get; set; }
        public DbSet<TemporaryPackRetail> TemporaryPackRetail { get; set; }

    }
}
