using Crosslog.Crossdesk360.Domain.Models;
using Crosslog.Crossdesk360.Infrastructure.DataContext;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.IntegrationTests.WebApplicationFactory
{
    public static class DatabaseSeedHelper
    {
        public static void SeedCrossAccessData(CrossAccessDbContext db)
        {
            if (!db.Applications.Any(a => a.ApplicationId == 1))
            {
                db.Applications.Add(new Domain.Models.Application
                {
                    ApplicationId = 1,
                    Name = "TestApp",
                    Identifier = "TEST",
                    Icon = "test-icon",
                    BaseUrl = "http://test.com",
                    Position = "left",
                    Order = 1
                });
            }

            if (!db.Languages.Any(l => l.LanguageId == 1))
            {
                db.Languages.Add(new Language
                {
                    LanguageId = 1,
                    Name = "English",
                    Code = "en",
                });
            }

            if (!db.LocalizationLabels.Any(x => x.LocalizationLabelId == 1))
            {
                db.LocalizationLabels.Add(new LocalizationLabel
                {
                    LocalizationLabelId = 1,
                    Code = "TEST_LABEL",
                    ApplicationId = 1,
                    CreatedAt = DateTime.Now,
                    CreatedBy = 123,
                    Localization = new List<Localization>
                    {
                        new Localization
                        {
                            LanguageId = 1,
                            Text = "Test text",
                            CreatedAt = DateTime.Now,
                            CreatedBy = 123
                        }
                    }
                });
            }

            if (!db.LocalizationLabels.Any(x => x.LocalizationLabelId == 100))
            {
                db.LocalizationLabels.Add(new LocalizationLabel
                {
                    LocalizationLabelId = 100,
                    Code = "TO_DELETE",
                    ApplicationId = 1,
                    CreatedAt = DateTime.Now,
                    CreatedBy = 123,
                    Localization = new List<Localization>
                    {
                        new Localization
                        {
                            LanguageId = 1,
                            Text = "Text to delete",
                            CreatedAt = DateTime.Now,
                            CreatedBy = 123
                        }
                    }
                });
            }

            if (!db.LocalizationLabels.Any(x => x.LocalizationLabelId == 200))
            {
                db.LocalizationLabels.Add(new LocalizationLabel
                {
                    LocalizationLabelId = 200,
                    Code = "DUPLICATE_CODE",
                    ApplicationId = 1,
                    CreatedAt = DateTime.Now,
                    CreatedBy = 123,
                    Localization = new List<Localization>
                    {
                        new Localization
                        {
                            LanguageId = 1,
                            Text = "Original text",
                            CreatedAt = DateTime.Now,
                            CreatedBy = 123
                        }
                    }
                });
            }

            db.SaveChanges();
        }

        public static void SeedMenusData(CrossAccessDbContext db)
        {
            if (!db.AccessResource.Any())
            {
                db.AccessResource.AddRange(new List<AccessResource>
                {
                    new AccessResource { AccessResourceId = 1 },
                    new AccessResource { AccessResourceId = 2 }
                });
            }

            if (!db.MenuIcons.Any())
            {
                db.MenuIcons.AddRange(new List<MenuIcon>
                {
                    new MenuIcon { MenuIconId = 1, Name = "dashboard-icon", Value = "dashboard-icon" },
                    new MenuIcon { MenuIconId = 2, Name = "settings-icon", Value = "settings-icon" },
                    new MenuIcon { MenuIconId = 3, Name = "profile-icon", Value = "profile-icon" },
                    new MenuIcon { MenuIconId = 4, Name = "help-icon", Value = "help-icon" }
                });
            }

            if (!db.Menus.Any())
            {
                var labelId = db.LocalizationLabels.FirstOrDefault()?.LocalizationLabelId ?? 1;

                db.Menus.AddRange(new List<Menu>
                {
                    new Menu { MenuId = 1, LocalizationLabelId = labelId, Path = "/dashboard", Order = 1, IsOnProduction = true, AccessResourceId = 1, MenuIconId = 1, ParentMenuId = null },
                    new Menu { MenuId = 2, LocalizationLabelId = labelId, Path = "/settings", Order = 2, IsOnProduction = true, AccessResourceId = 2, MenuIconId = 2, ParentMenuId = null },
                    new Menu { MenuId = 3, LocalizationLabelId = labelId, Path = "/profile", Order = 3, IsOnProduction = true, AccessResourceId = 1, MenuIconId = 3, ParentMenuId = null },
                    new Menu { MenuId = 4, LocalizationLabelId = labelId, Path = "/help", Order = 4, IsOnProduction = true, AccessResourceId = 2, MenuIconId = 4, ParentMenuId = null },
                    new Menu { MenuId = 5, LocalizationLabelId = labelId, Path = "/settings/general", Order = 1, IsOnProduction = true, AccessResourceId = 2, MenuIconId = 2, ParentMenuId = 2 },
                    new Menu { MenuId = 6, LocalizationLabelId = labelId, Path = "/settings/advanced", Order = 2, IsOnProduction = true, AccessResourceId = 2, MenuIconId = 2, ParentMenuId = 2 }
                });
            }

            db.SaveChanges();
        }

        public static void SeedEasyColisData(GlobalCustomerDbContext db)
        {
            if (!db.Carrier.Any(x => x.CarrierId == 1))
            {
                db.Carrier.Add(new Carrier
                {
                    CarrierId = 1,
                    CarrierPlateformId = "PLAT123",
                    CarrierServiceId = "SRV123",
                    CarrierCode = "DHL",
                    Name = "DHL Express",
                    CollectName = "DHL",
                    CarrierTypeId = 1,
                    RefundAmount = 0,
                    PackageType = 1,
                    Type = 1,
                    PickupPoint = 1,
                    ClaimTaxRateId = 1,
                    PackReturn = 0,
                    CarrierOptionRequired = 0,
                    InternationalPriceRequired = 0,
                    ClaimInvoice = 0,
                    Tracking = 0,
                    Priority = 1,
                    PlanningBlocked = 0,
                    ByPassInvoice = 0,
                    IsReverse = 0
                });
            }

            if (!db.Order.Any(x => x.OrderId == 1))
            {
                db.Order.Add(new Order
                {
                    OrderId = 1,
                    CustomerId = 1,
                    OrderNumber = "ORD-100",
                    IndexDelivery = 0,
                    IndexBill = 0,
                    CustomerNumber = "CUST-001",
                    StateCode = "10",
                    WarehouseCode = "W1",
                    OrderNumberMother = "ORD-100-M",
                    NbProductReferences = 1,
                    FlagPreparing = "1",
                    Billed = 0,
                    DocumentPrinted = 0,
                    PackagingInstructionId = 0,
                    GiftPackagingInstructionId = 0,
                    GiftPackType = 0,
                    AuthenticationUserId = 1,
                    PlanningBlocked = 0,
                    CarrierCode = "CARRIER123",
                    CarrierName = "Carrier XYZ",
                    PickupPointPassword = "PPW123",
                    AuthorizationNumber = "AUTH001",
                    BrandCode = "BRD01",
                    CapacityUnit = "kg",
                    CarrierOptionCode = "ST",
                    Comment = "Test comment",
                    Company = "TestCo",
                    Currency = "EUR",
                    DirectivesMessage = "Handle with care",
                    EdiNumber = "EDI001",
                    GaugeUnit = "cm",
                    LockCode = "L1",
                    LogisticSplitParentNumber = "LSP001",
                    MsgBusiness = "Business note",
                    MsgGift = "Gift note",
                    OfferCode = "OFFER001",
                    OriginCode = "FR",
                    PaymentStatus = "Paid",
                    ProcessingInstructionDocLogin = "user1",
                    RecipientAddressType = "Home",
                    SaleCode = "SALE001",
                    Service1 = "SVC1",
                    Service2 = "SVC2",
                    Service3 = "SVC3",
                    ShippingBillTypeCode = "SBT01",
                    UnlockInstructionDocLogin = "unlockUser",
                    VersionCode = "v1",
                    TotalItems = 1m,
                    TotalItemsHT = 1m,
                    Discount = 0m,
                    DiscountHT = 0m,
                    DiscountTaxRate = 0m,
                    TotalItemsDiscount = 0m,
                    TotalItemsDiscountHT = 0m,
                    ShipmentPrice = 0m,
                    ShipmentPriceHT = 0m,
                    ShipmentPriceTaxRate = 0m,
                    TotalOrder = 1m,
                    TotalOrderHT = 1m,
                    InsuranceValue = 0m,
                    CreatedDate = DateTime.UtcNow
                });
            }

            if (!db.Pack.Any(x => x.PackId == 1))
            {
                db.Pack.Add(new Pack
                {
                    PackId = 1,
                    CustomerId = 1,
                    OrderId = 1,
                    CarrierId = 1,
                    UserId = 1,
                    PackStateId = 1,
                    PackNumber = "PACK-001",
                    TrackingNumber = "TRACK123",
                    OrderNumber = "ORD-100",
                    WeightEstablished = 1.5m,
                    PackStateCodeExternal = "EXT001",
                    InsuranceValue = 100.0m,
                    UpdatedDate = DateTime.Now,
                    CreatedDate = DateTime.Now,
                    CreatedHour = DateTime.Now.TimeOfDay,
                    Login = "user1",
                    Volume = 1.0m,
                    PackageTypeCode = 1,
                    CarrierWeight = 1.0m,
                    TemporaryPackId = 1001,
                    ParcelId = Guid.NewGuid().ToString(),
                    BurstGlobalId = 123,
                    GenerateTime = 1,
                    ParcelBarCode = "PB-123",
                    CarrierCode = "DHL"
                });
            }

            db.SaveChanges();
        }

        public static void SeedOrdersData(GlobalCustomerDbContext db)
        {
            if (!db.Carrier.Any(x => x.CarrierId == 1))
            {
                db.Carrier.Add(new Carrier
                {
                    CarrierId = 1,
                    CarrierCode = "UPS",
                    CarrierServiceId = "SVC001",
                    Name = "UPS",
                    CollectName = "UPS Pickup",
                    CarrierPlateformId = "PLATFORM1"
                });
            }

            if (!db.Brand.Any(x => x.BrandId == 1))
            {
                db.Brand.Add(new Brand
                {
                    BrandId = 1,
                    Code = "BRAND1",
                    CustomerId = 1,
                    Name = "BrandName",
                    Address = "123 Brand St",
                    City = "Paris",
                    ContactName = "Alice",
                    Country = "FR",
                    DocumentDistributionText = "Standard",
                    DocumentFooterText = "Footer Info",
                    DocumentLegalText = "Legal Info",
                    EORINumber = "EU123456789",
                    Email = "brand@example.com",
                    GiftCardFontName = "Arial",
                    Guid = Guid.NewGuid().ToString(),
                    Label = "Brand Label",
                    LogoFileExtension = ".png",
                    LogoFileName = "logo.png",
                    PhoneNumber = "0123456789",
                    ReturnMailSignature = "Thanks, Brand",
                    ReturnMailSubjet = "Order Return",
                    SmsSenderName = "BrandSMS",
                    WebSiteUrl = "https://brand.example.com",
                    ZipCode = "75001"
                });
            }

            if (!db.Order.Any(x => x.OrderId == 1))
            {
                db.Order.Add(new Order
                {
                    OrderId = 1,
                    CustomerId = 1,
                    OrderNumber = "ORD-123",
                    CarrierCode = "UPS",
                    ServiceCode = "EXP",
                    ExternalNumber = "EXT-001",
                    StateCode = "10",
                    BrandCode = "BRAND1",
                    Language = "EN",
                    CustomerNumber = "CUST-001",
                    OrderDate = new DateTime(2023, 1, 1),
                    OrderNature = 'R',
                    Priority = 1,
                    CarrierTvaCode = 123,
                    ShippingBillTypeCode = "DDP",
                    AuthorizationNumber = "AUTH-001",
                    CapacityUnit = "kg",
                    CarrierName = "UPS",
                    CarrierOptionCode = "OPT-001",
                    Comment = "No comments",
                    Company = "Test Co",
                    Currency = "EUR",
                    DirectivesMessage = "Handle with care",
                    EdiNumber = "EDI-123",
                    GaugeUnit = "cm",
                    LockCode = "LOCK1",
                    LogisticSplitParentNumber = "LSP-001",
                    MsgBusiness = "Business msg",
                    MsgGift = "Gift msg",
                    OfferCode = "OFF-001",
                    OriginCode = "ORIG-001",
                    PaymentStatus = "Paid",
                    PickupPointPassword = "PICKUP123",
                    ProcessingInstructionDocLogin = "procDocLogin",
                    RecipientAddressType = "Home",
                    SaleCode = "SALE123",
                    Service1 = "SVC1",
                    Service2 = "SVC2",
                    Service3 = "SVC3",
                    UnlockInstructionDocLogin = "unlockDocLogin",
                    VersionCode = "v1.0",
                    OrderGroupingId = 1
                });
            }

            if (!db.DeliveryAddress.Any(x => x.OrderNumber == "ORD-123"))
            {
                db.DeliveryAddress.Add(new DeliveryAddress
                {
                    OrderNumber = "ORD-123",
                    CustomerId = 1,
                    Address1 = "123 Main St",
                    City = "Paris",
                    Email = "test@example.com",
                    FirstName = "John",
                    LastName = "Doe",
                    MobilePhone = "0612345678",
                    Phone1 = "0147253648",
                    ZipCode = "75001",
                    Country = "FR",
                    Province = "Île-de-France",
                    Comments = "Leave at door",
                    CorporateName = "ACME Corp",
                    PickupPointNumber = "PKP123"
                });
            }

            db.SaveChanges();
        }

        public static void SeedGlobalCustomerData(GlobalCustomerDbContext db)
        {
            if (!db.AuthenticationUser.Any(x => x.AuthenticationUserId == 1))
            {
                db.AuthenticationUser.Add(new AuthenticationUser
                {
                    AuthenticationUserId = 1,
                    Login = "Test",
                    Password = "User",
                    Email = "test@fake.com"
                });
            }

            db.SaveChanges();
        }
    }
}
