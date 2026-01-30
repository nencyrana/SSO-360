using System.Globalization;

namespace Crosslog.Crossdesk360.Domain.Shared
{
    public static class AppConsts
    {
        public class Tables
        {
            public const string CustomerParameter = "customerparameter";
            public const string CustomerParameterValue = "customerparametervalue";
            public const string CustomerParameterSetting = "customerparametersetting";
            public const string AuthenticationUser = "authenticationuser";
            public const string OrderReturn = "orderreturn";
            public const string OrderReturnRetail = "orderreturnretail";
            public const string OrderBox = "OrderBox";
            public const string BurstGlobal = "BurstGlobal";
            public const string PreparationZone = "PreparationZone";
            public const string Warehouse = "warehouse";
            public const string Menu = "menu";
            public const string MenuIcon = "menuicon";
            public const string LocalizationLabel = "localizationlabel";
            public const string Localization = "localization";
            public const string Language = "language";
            public const string HtmlEmailTemplate = "htmlemailtemplate";
            public const string SmsTemplate = "smstemplate";
            public const string Application = "application";
            public const string RoleAccessType = "roleaccesstype";
            public const string AccessRole = "accessrole";
            public const string AccessResource = "accessresource";
            public const string Order = "order";
            public const string RecordLock = "recordlock";
            public const string Pack = "pack";
            public const string DeliveryAddress = "deliveryaddress";
            public const string Country = "country";
            public const string Province = "province";
            public const string OrderLine = "orderline";
            public const string OrderSerialNumber = "orderserialnumber";
            public const string Brand = "brand";
            public const string Carrier = "carrier";
            public const string OrderNature = "ordernature";
            public const string PrinterAddress = "printeraddress";
            public const string OrderState = "orderstate";
            public const string OrderReturnEvent = "orderreturnevent";
            public const string OrderReturnRetailInformation = "orderreturnretailinformation";
            public const string OrderingGroup = "orderinggroup";
            public const string PackReturn = "packreturn";
            public const string ProductLot = "productlot";
            public const string Customer = "customer";
            public const string Event = "event";
            public const string StockVerification = "stockverification";
            public const string Location = "location";
            public const string OrderDocument = "orderdocument";
            public const string OrderParameter = "orderparameter";
            public const string PackRetail = "packretail";
            public const string OrderGroup = "ordergroup";
            public const string BillingAddress = "billingaddress";
            public const string TaxRate = "taxrate";
            public const string Token = "token";
            public const string OrderExpeditor = "orderexpeditor";
            public const string OrderLineComplement = "orderlinecomplement";
            public const string OrderLineLot = "orderlinelot";
            public const string OrderLogisticProcedure = "orderlogisticprocedure";
            public const string LogisticProcedure = "logisticprocedure";
            public const string PackageType = "packagetype";
            public const string Trace = "trace";
            public const string City = "city";
            public const string ProductNature = "productnature";
            public const string ProductBundle = "productbundle";
            public const string ProductSupplier = "productsupplier";
            public const string OrderNatureIntegrationRule = "ordernatureintegrationrule";
            public const string CarrierServiceError = "carrierserviceerror";
            public const string CarrierService = "carrierservice";
            public const string CarrierDelay = "carrierdelay";
            public const string CarrierOption = "carrieroption";
            public const string CountryIncoterm = "countryincoterm";
            public const string StockMovement = "stockmovement";
            public const string CarrierParameter = "carrierparameters";
            public const string ShortLink = "shortlink";
            public const string AuthenticationUserBrand = "authenticationuserbrand";
            public const string ClaimNature = "claimnature";
            public const string ClaimRecipient = "claimrecipient";
            public const string ClaimRetail = "claimretail";
            public const string Claim = "claim";
            public const string ClaimEvent = "claimevent";
            public const string ClaimType = "claimtype";
            public const string AuthenticationUserCustomer = "authenticationusercustomer";
            public const string Counter = "counter";
            public const string TemporaryPack = "temporarypack";
            public const string StockSupport = "stocksupport";
            public const string StockSupportType = "stocksupporttype";
            public const string StockSupportProduct = "stocksupportproduct";
            public const string CustomerTransportPlanRule = "customertransportplanrule";
            public const string Product = "product";
            public const string ProductType = "producttype";
            public const string ProductLifecycle = "productlifecycle";
            public const string CategoryType = "categorytype";
            public const string ProductVariant = "productvariant";
            public const string MappingImport = "mappingimport";
            public const string MappingImportRetail = "mappingimportretail";
            public const string Truck = "truck";
            public const string MappingField = "mappingfield";
            public const string MappingImportCarrier = "mappingimportcarrier";
            public const string OrderGrouping = "ordergrouping";
            public const string ProductAssortment = "productassortment";
            public const string ProductBillingType = "productbillingtype";
            public const string TemporaryPackRetail = "temporarypackretail";
            public const string EasyColisCommunication = "easycoliscommunication";
            public const string ClaimState = "claimstate";
            public const string ClaimReminder = "claimreminder";
            public const string ClaimCategory = "Claimcategory";
            public const string TruckRetail = "truckretail";
            public const string MasterPack = "masterpack";
            public const string ProductBarCode = "productbarcode";
            public const string CarrierInternalHub = "carrierinternalhub";
            public const string CustomerGroupCustomer = "customergroupcustomer";
            public const string CustomerGroup = "customergroup";
            public const string BurstPack = "burstpack";
            public const string Document = "document";
            public const string StockEvent = "stockevent";
            public const string SupplierArrivalContact = "supplierarrivalcontact";
            public const string SupplierArrival = "supplierarrival";
            public const string SupplierArrivalRetail = "supplierarrivalretail";
            public const string SupplierArrivalCommunication = "supplierarrivalcommunication";
            public const string SupplierOrder = "supplierorder";
            public const string BurstRetail = "burstretail";
            public const string Burst = "burst";
            public const string PickingLot = "pickinglot";
            public const string SortingLocation = "sortinglocation";
            public const string SupplierOrderRetail = "supplierorderretail";
            public const string SupplierOrderEvent = "supplierorderevent";
            public const string CustomsDeclaration = "customsdeclaration";
            public const string ProductSerialNumber = "productserialnumber";
            public const string SupplierOrderState = "supplierorderstate";
            public const string StockState = "stockstate";
            public const string BurstDocking = "burstdocking";
            public const string InvoiceCounter = "invoicecounter";
            public const string OrderingGroupPack = "orderinggrouppack";
            public const string TracingGeneric = "tracinggeneric";
            public const string TracingGenericCustomer = "tracinggenericcustomer";
            public const string TracingGenericType = "tracinggenerictype";
            public const string LocationType = "locationtype";
            public const string ProductBillingTypeEvent = "productbillingtypeevent";
            public const string ProductAssortmentRetail = "productassortmentretail";
            public const string ProductVariantAction = "productvariantaction";
            public const string Restock = "restock";
            public const string Inventory = "inventory";
            public const string Zone = "zone";
            public const string Sortinginitial = "sortinginitial";
            public const string SortingException = "sortingexception";
            public const string SortingLocationRetail = "sortinglocationretail";
            public const string BurstModel = "burstmodel";
            public const string ProductSearch = "productsearch";
            public const string PackagingInstruction = "packaginginstruction";
            public const string ProductInOrderPackagingInstruction = "productinorderpackaginginstruction";
            public const string ProductComponent = "productcomponent";
            public const string MasterAirWayBill = "masterairwaybill";
            public const string HouseAirWaybill = "houseairwaybill";
            public const string MasterAirWayBillEvent = "masterairwaybillevent";
        }

        public class Databases
        {
            public const string GlobalCustomer = "GlobalCustomer";
            public const string CrossAccess = "CrossAccess";
            public const string CarrierPlateform = "CarrierPlateform";
            public const string CrossFlow = "CrossFlow";
        }

        public static class ClaimTypes
        {
            public static readonly string UserIdClaim = "UserId";
            public static readonly string UserName = "UserName";
            public static readonly string Email = "Email";
            public static readonly string UserFullName = "UserFullName";
        }


        public class CustomerParameters
        {
            public const string FilterReturnMotives = "FILTER_RETURN_MOTIVES";
        }
        public static class CacheKeys
        {
            public const string Localizations = "Localizations";
            public const string CacheVersions = "CacheVersions";
            public const string Languages = "Languages";
            public const string Applications = "Applications";
            public const string Countries = "Countries";
            public const string OrderStates = "OrderStates";
            public const string CarrierLists = "CarrierLists";
            public const string BrandLists = "BrandLists";
            public const string Menus = "Menus";
            public const string ParcelingResult = "ParcelingResult";
            public const string LoginToken = "LoginToken";
            public const string SupportUsers = "SupportUsers";
            public const string CustomerParametersValue = "CustomerParametersValue";
            public const string Customers = "Customers";
            public const string CustomerParameters = "CustomerParameters";
            public const string BillingTypes = "BillingTypes";
            public const string PrinterAddress = "PrinterAddress";

            private const string UserInfoKeyFormat = "UserInfo_{0}";
            public static string GetUserInfoKey(int userId) => string.Format(CultureInfo.InvariantCulture, UserInfoKeyFormat, userId);
            private const string ClientErrorKeyFormat = "ClientError.{0}";
            public static string ClientError(string errorCode) => string.Format(CultureInfo.InvariantCulture, ClientErrorKeyFormat, errorCode);
            public const string CacheExpirationKey = "CACHE_EXP_";
            public const string Zones = "Zones";
            public const string Warehouse = "Warehouse";

        }
        public static class Roles
        {
            public const string Administrator = "Administrator";
            public const string Manager = "Manager";
            public const string User = "User";
            public const string Crossdesk = "Crossdesk";
            public const string Crossteam = "Crossteam";
            public const string Support = "Support";
            public const string SuperAdmin = "SuperAdmin";
            public const string SHIP_FROM_STORE = "ShipFromStore";
            public const string EASY_COLIS_LIGHT = "EasyColisLight";
            public const string EasyInjectManager = "EasyInjectManager";
            public const string WarehouseTeamLeader = "WarehouseTeamLeader";
            public const string Referent = "Referent";
        }

        public static class Headers
        {
            public static readonly string AccessToken = "Authorization";
            public static readonly string RefreshToken = "RefreshToken";
            public static readonly string Language = "X-Language";
            public static readonly string CustomerId = "Customerid";
        }

        public class Schema
        {
            public const string Dbo = "dbo";
        }

        public static class OrderConsts
        {
            public const string ZZSHP_DOC = @"ZZSHP_DOC";
            public const string AUTORIZE_PARTIAL_EXPEDITION = "AUTORIZE_PARTIAL_EXPEDITION";
            public const string CARRIER_LABEL = "CARRIER LABEL";
            public const string TRACKING_PWD = "TRACKING_PWD";
            public const string TRACKING_ACCOUNT = "TRACKING_ACCOUNT";
            public const string TRACKING_LOGIN = "TRACKING_LOGIN";
            public const string ESCHENKER = "eschenker";
            public const string PAAK = "paack";
            public const string REF_01 = "REF={0}{1}";
            public const string SEUR_URL = "www.seur.com";
            public const string MODE_GESTION_STOCK = "mode_gestion_stock";
            public const string DESACTIVATION_FACTURATION_INTE = "desactivation_facturation_inte";
            public const string DEFAULT_PRODUCT = "default_product";
            public const string BLOCAGE_FACTURE_INTERNATIONAL = "blocage_facture_international";
            public const string USE_TRANSPORTPLANV2 = "USE_TRANSPORTPLANV2";
            public const string MAIL_ERREUR_INTEGRATION = "mail_erreur_integration";
            public const string SET_CLOSEST_PICKUP_POINT = "SET_CLOSEST_PICKUP_POINT";
            public const string PREPARATION_DAYS = "preparation_days";
            public const string DEFAULT_PRICE_IF_ZERO = "DEFAULT_PRICE_IF_ZERO";
            public const string DEFAULT_LANGUAGE = "default_language";
            public const string DEFAUT_TYPE_FACTURE = "defaut_type_facture";
            public const string BLOCAGE_AUTO_COMMANDE = "blocage_auto_commande";
            public const string DEFAULT_CURRENCY = "default_currency";
            public const string FORMAT_PHONE_NUMBER = "format_phone_number";
            public const string DOCUMENT_INSTRUCTION = "document_instruction";
            public const string SHIPPINGCALENDAR_URL = "shippingCalendar_url";
            public const String MAX_TOKEN_AUTH_DAYS = "MAX_TOKEN_AUTH_DAYS";
        }

        public static class SelectedApplication
        {
            public const string Warehouse = "Warehouse";
            public const string EasyColis = "EasyColis";
            public const string Extranet = "Extranet";
            public const string ServiceClient = "ServiceClient";
            public const string EasyInject = "EasyInject";
            public const string EasyAffret = "EasyAffret";
        }

        public static class CarrierCodesHelper
        {
            public const string CARRIERCODE_Colissimo_International = "4";
            public const string CARRIERCODE_Colissimo_Outre_Mer = "5";
        }

        public class PreparationConsts
        {
            public const string PDF = "PDF";
            public const string ZPL = "ZPL";
            public const string DOCUUMENT_OUT = "docuument_out";
            public const string DOCUMENT_EXPEDITION = "document_expedition";
            public const string RAFALE = "RAFALE";
            public const string DOCUMENT_FORMAT_ID = "ffd68909-ef99-4343-b07f-e83c708c3606";
            public const string DOCUMENT_TYPE_ID = "dc2e6412-5161-4c6b-bda9-22d6e722a623";
            public const string DATE_FORMAT = "yyyyMMddHHmmss";
            public const string CARRIER_RETURN_PARCEL_FORMAT = "carrier_return_parcel_format";
            public const string INVOICE = "INVOICE";
            public const string DOCUMENT_COLIS = "document_colis";
            public const string GIFT_CARD = "GIFT_CARD";
            public const string RETURN_PARCEL = "RETURN_PARCEL";
            public const string RETURN_DOCUMENT = "RETURN_DOCUMENT";
            public const string TRUCK_ID_STRING_FORMAT = "0000000";
            public const string SENDER_EMAIL = "crossmobile@crosslog.com";
            public const string RECEIVER_EMAIL = "pole.informatique@crosslog.com";
        }

        public class ArrivalConsts
        {
            public const string MAIL_ARRIVAGE = "mail_arrivage";
            public const string SENDER_EMAIL = "noreply@crosslog.fr";
        }

        public class EasyColisConsts
        {
            public const string PRINT_A4 = "PrintA4";
            public const string DOWNLOAD_PDF = "Download_Pdf";
            public const string SENDER_MAIL = "pole.informatique@crosslog.com";
            public const string EXPORT_TRACKING = "export_tracking";
        }

        public class ReturnConsts
        {
            public const string MULTIPLE_VARIANTS_IN_LOCATION = "MULTIPLE_VARIANTS_IN_LOCATION";
            public const string Annonce_Retour_Required = "annonce_retour_required";
            public const string ReturnExtranet = "ReturnExtranet";
            public const string ReturnWarehouse = "ReturnWarehouse";
            public const string CREATE_RETURNS_REF = "CREATE_RETURNS_REF";
        }

        public class DocumentManagementConsts
        {
            public const string INSTRUCTION_DOCUMENT_PACK_GOUPING = @"PACK GROUPING DOCUMENT";
            public const string INSTRUCTION_DOCUMENT_PACK_FOR_ORDER_GROUPING = @"GLOBAL PACK DOC FOR GROUP";
            public const string INSTRUCTION_DOCUMENT_PACK = @"PACK DOCUMENT";
            public const string INSTRUCTION_DOCUMENT_ORDER = @"ORDER DOCUMENT";
            public const string INSTRUCTION_DOCUMENT_ORDER_GOUPING = @"ORDER GROUPING DOCUMENT";
            public const string INSTRUCTION_DOCUMENT_PALLET_FOR_ORDER_GROUPING = @"GLOBAL PALLET DOC FOR GROUP";
            public const string INSTRUCTION_DOCUMENT_PALLET_GOUPING = @"PALLET GROUPING DOCUMENT";
        }

        public class Templates
        {
            public const string ZplTemplate = @"
^XA~TA000~JSN^LT0^MNW^MTD^PON^PMN^LH0,0^JMA^PR5,5~SD15^JUS^LRN^CI0^XZ~DG000.GRF,22400,100,,:::::::jO02A0,jO0140,jN02AA8,jN0J4,jM0KA,jL0151510,jL0KA0,jL0J4J040,jK0KAI0HA8,jJ015I540H0H50,jJ0LA80AIA80,jJ045454540454540,jJ0RA80,jJ015O54,jK0PA8,jK01545K540,jI02002BABABAA0020,jI010H0L5H0140,jJ0A002AJAH02A0,jJ040H0J5I0540,jI02AA003AHAH02AA0,jI0I1I0H5I0H540,jJ0IAH02A00AIA0,jJ0I4L0I540,jI02AIAJ02BABA0,jI0I1510H015I540,jJ0KAH0LA0,jJ0K4H0K540,jI02AJA81ABABAA0,jI0J1H5415J540,jJ0KA80AKA0,jJ0L415J540,jI02AJA80BABABA0,jI015J5415J540,jJ0KA80AKA0,jJ0I4H5415J540,jI02AJA80ABAIA0,jI0H1J5415J540,jJ0KA80AKA0,jJ0H4545415J540,jI02AJA80BABABA0,jI015J5415J540,jJ0KA80AJA80,jI0145I5415J540,jJ0JAB81AHABA80,jJ015I5415I54,jK0JA80AIA8,jK015H5415H540,jL0ABA80BAB80,jL015541554,jM0HA80AA8,jM01541540,jN0380A,jO0410,,:::::::oL02AA8,oL0J4,S02AQAR02A0U02ALAT02AHAJ02BABABA0M02ALAS0MAS02A0T02A0O02ALAL02A00A,R0T1R0H1V0N1T0H1540I015K5N0151515150Q0151515150R0H1T0H150N0H151515150K010H01,R02ASAQ0IAT02AOAR0JA80H02AKA80K0PA80O0OAR0IAS02AA80M0PA80I0A0I080,R0U4Q0I4T0Q4R0I450I0M5M0Q4O0P4R0I4T0I4N0Q4J040I040,R0UA80N02AHAS02APA80O02AJAI02ABAHAB80J02APA80L02APAP02AHAS02AHAM0RAJ082AA0A0,R0U1P0J1S0R1Q0J1540H0M5L0H151H151H1510M0H151H151H1510O0J1S0I150K0151H151H151H1I014110010,R0UA80N0JA80Q0SAP02AJAI0MA80I02AQA80L0SAO02AHA80Q0JAL02AQAI02808A028,R0T4Q040440S0R4P0L4I0M5K0T4M0S4O0J4S0J4L0S40,R0UA80N0JA80P02ARAP0LAH02ABABABA0I02ASAL0TA80M02AHA80Q0JA80J0SA80028282828,Q0I151Q1O0K1R0K151L1Q0I1I5H015L5J0151515151515150K015151515151515140M015150R051510J0151515151515150H010101010,R0UA80N0JA80P0TAP0LAI0MAJ0UAK02ATA80L02AHA80Q0JA80I02ARA80028082828,R0U4P0K4Q0T4P0J4H5H015I540K0U4K0V4N0J4S0J4L0S4M040,R0UAO02AJAP02ASAP0KAB002BAHAL02ATAJ02AVAM02AHA80Q0JAK0TA800282AA028,Q0U1P0L1P0T1Q0515I5H015H540K0151515151H151H140I01515151515151515150L0H1510R015150J051H151H151H1510H010110010,R0TA80N02AJAP02ARA80H02AA0I0LAH02AIAL0UA80I02AVA80K02AHA80Q0JA80I0TAI02808A028,R0R4040O0L4P0J4040I0J4K0H4J0I4H54005I540K0M4J0J4K0N4I0M4M0J4S0J4K0K4K0J4J04004040,R0JAO2Q0LA80N02AJAK02AA0I0IA80H02AHABA00BABAA0J02ALAJ02AHAJ02ALAJ02ALAL02AHA80Q0JA80H02AJAK02AHAJ082820A0,Q0K1g0L1P0J1N010J0I1J0K54005I540J01515150M0140I015151510K0H1515140K015150R051510I0H15150L010P040,R0JAg0LA80N0KAS0JAI02AIA800AIA80J02AJA80R02AKAM0LAL02AHA80Q0JA80H02AIA80R0A0I080,R0J4g0M4O0K4S0J4I0145H5I0J5L0L4U0K4O0K4L0J4S0J4K0J4T04,R0JAg0MAO0JA80Q02AJAH02AABA802AIA80J0KA80S02AJAN02AJA80J02AHA80Q0JAJ02AIAT02A00A80,Q0K1Y0M1P0J1S0K1J0I540015I5K0I15110T0H15110O0I15140J051H1S0I150I0I150T0H1015,R0JAY02ALAO0JAT0KAI02AHAH02AIAL0KAU0KAP02AJAK02AHA80Q0JA80H0JA80T0JA,R0J4g0M4O0J4T0K4J0H5I0J540K0K4U0K4Q0K4K0J4S0J4J0J4W0H40,R0JAY02ALA80L02AIAT0LAN0ABABA0J02AIA80S02AJAQ02AIAK02AHA80Q0JA80H0JA80,Q0K1Y0N1N0J1U0J1H5N0J540J0515140T0H15150Q0151510J015150R051510I05151,R0JAY0NA80M0JAT0LA80L0JA80J0KAU02AIAR02AIA80I02AHA80Q0JA80H0JA80,R0J4Y0N4O0J4U0L4M0J540J0K4U0K4S0J4K0J4S0J4J0J4,R0JAX02AMA80L02AIAT02AKA80J02AABA80J0JA80T0KAR02AIA80I02AHA80Q0JAJ0JA,Q0K1X0O1N0J1V0J1H5L015I5K0H15110U015150S015150J051510R015110I01515,R0JAX02ANAN0JAU0LA80J02AIA80J0JA80T0JA80R0JA80I02AHA80Q0JA80H0JA80,S0I4Y0J404I4O0I4V0L4K045I5L0J4V0J4T0K4J0J4S0J4J0J4,R0JAX02AIA2AIAN0JAU02AKA80I0HABAA0J02AIAU02AIA80R02AIAJ02AHA80Q0JA80H0JA80,Q0K1X0J101J1M0K1V0H1J5K0J540J015150U0151510S0H15140I015150R051510I05151,R0JAX02AIA0AIA80L0JA80T02AKAJ0JA80J02AIAU02AIAT02AIAJ02AHA80Q0JA80H02AIA0,R0J4X0K404I4N0K4V0J4H5J0J540K0J4V0J4U0J4J0J4S0J4J0K40,R0JAX02AIA0AIA80L0KAV0LA8002AIA80J02AHA80T02AIAT02AIAJ02AHA80Q0JAJ02AJA,Q0K1X0J1H0J1N0L1U0H1J54005J5L051H140T0J140T051H1J051H1S0I150I0I1511,R0JAX0JA802AIAM02AKAU0LA80AJAL0JA80T02AIAU0JA80H02AHA80Q0JA80I0LA8,R0J4X0J4I0J4M0M4U0J4H5H0545540K0K4U0K4U0J4J0J4S0J4K0M4,R0JAW02AIAH02AIAM02ALAT02AIAB00AHABA0K0JA80T02AIAU0JA80H02AHA80Q0JA80I0MA80,Q0S1O0K1H0K1M0N1T015I54015I5M015150U015150U015150I015150R051510J0151515140,R0SAN02AIAI0JA80L0NAT0KA02AIA80K0JA80T02AHA80T0JA80H02AHA80Q0JA80I02ALA8,R0S4O0J4I0J4N0N4T0H4H5405J5M0J4V0K4U0J4J0J4S0J4L0N4,R0SA80L02AIAI0JA80L0OAS02AHA80AJA80K0JA80T02AHA80T02AHA80H02AHA80Q0JAK02ANA0,Q0T1N0J1J0J1N0O1S015H5H0K5M0H1510U0H1510U051510I051510R015150J0H15151H1510,R0SA80L0JA80H0JA80M0OA80Q0IA80AJAM0JA80T02AHA80T02AHA80H02AHA80Q0JA80J0OA8,R0T4M0J4J0K4N0P4S0H4H0454540L0J4V0J4V0J4J0J4S0J4M0O4,R0TAM0JA80H0KAN02ANAR02AA02AJAM0JA80T02AHA80T02AHA80H02AHA80Q0JA80J02AOA0,Q0T1M0K1J0J1P0O1S05005J5N015150U015150U015150I015150R051510L015151515150,R0TAL02AIAJ02AIAO02ANA80P0280AJAN0JA80T02AHA80T02AHA80H02AHA80Q0JA80L0OA8,R0T4M0J4K0J4P0O4U0454540M0J4V0J4V0J4J0J4S0J4O0O4,R0SA80K02AIAJ02AIAP02ANAS02AJAN0JA80T02AHA80T02AHA80H02AHA80Q0JAO0OA80,Q0T1M0J1K0K1Q0N1T015I5O051H1V051H140T051H1J051H1S0I150N0H151H1511,R0SA80K0JA80J0JA80P0NAS0KA80M0JA80T02AHA80T0JA80H02AHA80Q0JA80N0NA80,R0S4M0K4K0J4S0M4S0I4540N0J4V0K4U0J4J0J4S0J4Q0N40,R0SAM0JA80J0KAP020ALA80P02AJAO0JA80T02AIAU0JA80H02AHA80Q0JA80O02ALA2,Q0K1V0J1L0J1S0I151H1R015I540N015150U015150U015150I015150R051510Q051515150,R0JAV0UAS0LA80P0LAO0JA80T02AIAU0JA80H02AHA80Q0JA80P02AKA0,R0J4V0U4T0L4Q0I4H5P0K4V0J4U0J4J0J4S0J4S0L40,R0JAU02ATAT02AJAP02AJA80N02AHA80T02AIAT02AIAJ02AHA80Q0JAS02AJA8,Q0K1U0V1U0K1P0K540O0H1510U0H1510T015150J0H1510R015150S0I1510,R0JAU02ATA80S02AIAP0LAP02AHA80U0JAT02AIAJ02AHA80Q0JA80S0JA8,R0J4U0V4V0J4P0K4R0J4V0J4U0J4J0J4S0J4U0K4,R0JAU0WAU0JAO02AJA80O02AIAU02AIA80R02AIAJ02AHA80Q0JA80S02AHA8,Q0K1U0V1V0J1O0H1J5Q0151510U051510S0515140I015150R051510T015150,R0JAU0WAU0JA80M0LAR0JAV0JA80R0JA80I02AHA80Q0JA80S02AHA8,R0J4U0W4U0J4O0L4R0J4V0K4S0J4K0J4S0J4V0J4,R0JAT02AVAU02AHA80L02AJA80Q0JA80T02AIAR02AIA80I02AHA80Q0JAU02AIA,Q0K1T0W1V0J1N0H151550R0I150U0I1510Q0H15110J051H1S0I150T0J14,R0JAT02AVAU0JA80L0LAS0KAU02AIA80P02AIAK02AHA80Q0JA80S02AHA8,R0J4U0W4U0J4N0L4S0K4V0J4S0J4K0J4S0J4V0J4,R0JAT02AVA80S0JA80K02AJA80R02AIAU02AJAQ0KAK02AHA80Q0JA80S02AIA,Q0K1T0J1P0H1510T0J1M0H151550S0H15150U0H51510O0H15150K015150R051510T015150,R0JAT0JA80N0JA80S0JA80J02AKAT02AJAU0KA80N02AJAK02AHA80Q0JA80S02AHA8,R0J4T0J4P0K4T0J4L0M4U0K4U0K4P0L4K0J4S0J4U0J40,R0JAT0JA80N02AIAS02AIAL0LA80T0KA80S02AJAN02AJA80J02AHA80Q0JAU0JA8,Q0K1S0K1P0J1T0K1K0K1510U0515150T0H151510M0H151510K0H1510R015110T0H1510,R0JAT0JA80N02AIAS02AIAK02AKAV02AJA80R02AJA80L0LAL02AHA80Q0JA80R02AIA8,R0J4T0J4Q0J4S0K4L0L4V0M4M040K0L4M0L4L0J4S0J4U0J40,R0JAS02AIAP02AIA80H0IAK02AJAJ02AKA80U02AKA80J02AA0J0MAJ02ALAL02AHA80Q0JA80I02AA0K0KA0,Q0K1S0J1Q0K1I0J1K0K1K0K1510V0151515150I015150J051515150I015151510L0151510101010K051510J015140I01515150,R0TAI02AIAQ0JA8002ARA80H02ALAX0UA80I02AVA80K02AQA80H0JA80I0TA0,R0T4I0K4Q0J4I0T4K0L4Y0V4K0W4M0T4I0J4K0T40,R0UAH0KAQ0KAH02ARA8002ALA80W02ATAJ02AVAM02ARAI0JAJ02ASA0,Q0U1I0J1R0J1I0S1J0M1g0151H151H151H1510K0J151H151H151H1N051H151H151H1510H0I150I0I1515151H1515,R0UAH0JA80P02AIAH0TAI0MA80Y0UAL0UA80L02ARA800AIA80H02ARA80,R0U4H0J4T0I4H0T4I0M4gH0T4L0U4N0T4I0J4K0S4,R0UAH0JAR02AIAH0TAH02ALAgG02ASAL0TA80M02ARA800AIA80H02ARA,Q0I151P1501J1R0K1H0S1I0L150gG0151515151515150L0H15151515151510N0151515151515150H051510I0H1515151515150,R0UAH0JAR02AIAH0SAI02AKAgI0SA80L0SAO02ARA800AIA80H02AQA8,R0U4H0J4S0J4H0S4J0L4gJ0R4N0R4Q0S4I0J4K0R40,R0UAH0JAS0JAH02APA80H02AJA80gI0RA80L02APAP02ARAI02AHAK0RA0,R0T1I0I1T0I1I0Q1K0K1gL0H151515151510N015151515110P0H151H1515151H1I01510K051515151511,R02ARA8002AA80R02AA80H0PA80J0JA80gK0PA80N02ANAR0SAI02AA80J02AOA,S0S4J0H4U040K0O4L0J4gN0O4R0M4S0R4K0H4N0N40,S0SAJ0HAU0HAK02ALA80K0JAgN02ALAR02ALAS02APAK0HAN0NA0,iP010,,:::::::::::::::::::::::::::::::::::::::::::::::::::::^XA^MMT^PW799^LL1199^LS0^FT0,224^XG000.GRF,1,1^FS
^FT40,254^A0N,28,28^FH\^FDTest d'impression^FS
^FT40,284^A0N,28,28^FH\^FDVotre imprimante est fonctionnelle^FS 
^FT330,1184^A0N,15,15^FH\^FDCopyright Crosslog 2018^FS 
^PQ1,0,1,Y^XZ^XA^ID000.GRF^FS^XZ
  ";
        }
        public class ProductSheetConsts
        {
            public const string PALETTE = "PALETTE";
            public const string NUL = "NUL";
            public const string VERIFICATION_STOCK_SEUIL_MAIL = "verification_stock_seuil_mail";
            public const string VERIFICATION_STOCK_SEUIL_CHEF = "verification_stock_seuil_chef";
        }
        public class ReceptionConst
        {
            public const string Reception = "Reception";
        }

        public class ExpeditionConst
        {
            public const string Paack = "paack";
            public const string One = "{1}";
            public const string Two = "{2}";
            public const string LA74SE91C1 = "LA74SE91C1";
            public const string CARRIER_RETURN_CODE = "carrier_return_code";
            public const string CONTAINS_ALT = "Contains ALT";
            public const string CONTAINS_STR = "Contains STR";
            public const string CONTAINS_NOT = "Contains NOT";
            public const string GlobalCustomer = "GlobalCustomer";
            public const string CN23 = "CN23";
            public const string CONTROLE_EXPEDITION_LOT = "controle_expedition_lot";
            public const string PROCEDURE_CADEAU = "procedure_cadeau";
            public const string EMBALLAGE_CADEAU_STANDARD = "Emballage cadeau standard";

        }
        public class MenuService
        {
            public const string CrossDesk_360 = "CrossDesk 360";
            public const string Administration = "Administration";
            public const string Crossdesk = "crossdesk";
            public const string Support = "support";
            public const string Crossdesk360 = "crossdesk360";
            public const string Dev_ = "_Dev";

        }

        public static class RapportMeubleConsts
        {
            public const string WAREHOUSENAME = "Choisir un entrepot";
        }

        public static class ControlePeseeConsts
        {
            public const string PROCEDURE_COLISAGE = "procedure_colisage";
            public const string CONTROLE_EXPEDITION = "controle_expedition";
            public const string TARE_BAC = "tare_bac";
            public const string PESEE_PRODUIT_TOLERANCE = "pesee_produit_tolerance";
        }
        public static class PreparationAutoConsts
        {
            public const string BURST_ID = "@BurstId";
            public const string LOGIN = "@Login";
            public const string EVENT_DATE = "@EventDate";
            public const string EVENT_TIME = "@EventTime";
            public const string LAST_PICKING_DATE = "@LastPickingDate";
            public const string PICKING_DATE = "@PickingDate";
            public const string PREFIX_BOX_NUMBER = "@PrefixBoxNumber";
            public const string CREATED_DATE = "@CreatedDate";
            public const string BURST = "$BURST";
            public const string ORDER_COUNT = "$ORDERCOUNT";
            public const string PARCEL_COUNT = "$PARCELCOUNT";
            public const string QTE = "$QTE";
            public const string PRODUCT_LABEL = "$PRODUCTLABEL";
            public const string PRODUCT_CODE = "$PRODUCTCODE";
            public const string PAGE = "$PAGE";
            public const string RAFALE = "RAFALE";
            public const string GIFT_CARD = "GIFT_CARD";
            public const string ORDER_NUMBER = "orderNumber";
            public const string RETURN_PARCEL = "RETURN_PARCEL";
            public const string INVOICE = "INVOICE";
            public const string INVOICE_CARRIER = "INVOICE_CARRIER";
            public const string CROSS_DOCUMENT_PATH = "/CrossDocument.asmx";
            public const string DETECTION_TRUE_PRINTED_FALSE = "DetectionTrue;PrintedFalse";
            public const string DETECTION_FALSE_PRINTED_TRUE = "DetectionFalse;PrintedTrue";
            public const string WAITING_INSTRUCTION_TEXT = "Déposer le colis dans la zone attente instruction.";
            public const string TEMPORARY_LABEL = "@TEMPORARY LABEL";
            public const string EMPTY_GUID = "00000000-0000-0000-0000-000000000000";
            public const string PREPAREBTNSUCCESSMESSAGE = "La rafale a été traitée sans anomalie";
            public const string URL_DOCUMENT_INSTRUCTION_PAGE = "crossdesk/extranet/order-management/instruction-documentaire";
            public const string MAINURL = "https://crossdesk360.com";
        }
        public static class Conditionnement
        {
            public const string CUSTOMER_ID = "@CustomerId";
            public const string ORDER_NUMBER = "@OrderNumber";
            public const string IS_ALREADY_LOCKED = "IsAlreadyLocked";
            public const string LOCK_TYPE = "MonoProduct";
        }

        public static class ControleColisConsts
        {
            public const string CONTROL_EXPEDITION_BTOB = "control_expedition_btob";
            public const string CONTROLE_EXPEDITION = "controle_expedition";
        }
    }
}