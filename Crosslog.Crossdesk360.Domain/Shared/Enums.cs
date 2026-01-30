namespace Crosslog.Crossdesk360.Domain.Shared
{
    public enum emCustomErrorCode
    {
        CustomerIdMissing = 440,
        InvalidCustomerId = 441
    }
    /// <summary>
    /// Represents the various access types for roles.
    /// </summary>
    [Flags]
    public enum RoleAccessTypes
    {
        /// <summary>
        /// No access permissions.
        /// </summary>
        None = 0,                // 0

        /// <summary>
        /// Permission to create new resources.
        /// </summary>
        View = 1 << 0,        // 1

        /// <summary>
        /// Permission to view resources.
        /// </summary>
        Create = 1 << 1,          // 2

        /// <summary>
        /// Permission to update existing resources.
        /// </summary>
        Update = 1 << 2,        // 4

        /// <summary>
        /// Permission to delete resources.
        /// </summary>
        Delete = 1 << 3,        // 8

        /// <summary>
        /// Full access, including all other permissions.
        /// </summary>
        Full = View | Create | Update | Delete  // 15 (1 + 2 + 4 + 8)
    }

    public enum TokenType
    {
        CarrierPlanning = 1,
        Other = 2
    }

    public enum ProductNatureType
    {
        NotDefined = -1,
        Normal = 0,
        Fragile = 1,
        Echantillon = 2,
        Dangereux = 3,
        Leger = 4,
        DangereuxEQ = 5,
    }

    public enum StockSupportType
    {
        None = 0,
        RamasseMono = 1
    }

    public enum StockSupportState
    {
        None = 0,
        Created = 10,
        Picking = 20,
        Parceling = 30,
        Closed = 70
    }

    public enum CustomerOrderField
    {
        OrderNumber = 0,
        OrderDate = 1,
        CompagnyName = 2,
        LastName = 3,
        FirstName = 4,
        Address1 = 5,
        Address2 = 6,
        Address3 = 7,
        ZipCode = 8,
        City = 9,
        Country = 10,
        Observation = 11,
        Phone1 = 12,
        MobilePhone = 13,
        Email = 14,
        Currency = 15,
        CarrierCode = 16,
        ProductName = 17,
        ProductQuantity = 18,
        ProductCustomsNomenclature = 19,
        ProductUnitPriceHT = 20,
        ProductWeight = 21,
        ProductNature = 22,
        ProductOriginCountry = 23,
        ExpeditorName = 24,
        ExpeditorAddress = 25,
        ExpeditorZipCode = 26,
        ExpeditorCity = 27,
        ExpeditorCountry = 28,
        PackNumber = 29,
        Siret = 30
    }

    public enum ImportCustomerOrderReturnFiled
    {
        CodeProduit = 95,
        QuantiteAnnoncee = 96,
        QuantiteReceptionnee = 97,
        NumeroCommande = 90,
        Commentaire = 94,
        EmailRMA = 93,
        NumeroRetour = 91,
        CodeMotive = 92,
    }
    public enum CustomerGroupType
    {
        None = 0,
        Reception = 1,
        Preparation = 2,
        Retour = 3
    }
    public enum SupplierArrivalState
    {
        Attente = 0,
        Receptionnee = 1,
        Refusee = 2,
        Probleme = 3,
        Annulee = 4
    }
    public enum TracingType
    {
        None = 0,
        ClotureRafale = 1,
        ClotureMeubleRafale = 2,
        SupprimerColis = 3,
        DetectPrintableOrderFailure = 4,
        DetectPrintableOrderException = 5,
        DeclareMonoProductAnomaly = 6,
        CreateBurstGlobalInAnomaly = 7,
        CancelOrderPackByWS = 8,
        ErrorOnPrintingInCreatePack = 9,
        ErrorOnOrderIdentificationPack = 10,
        SuccessProductCodeUpdate = 11,
        FailProductCodeUpdate = 12,
        ErrorOnValidateRangement = 13,
        FallHashingPassword = 16,
        CleanOrderingGroup = 17,
        ReturnNoteAutomaticGeneration = 18,
        ReturnNoteAutomaticGeneError = 19,
        DeleteRetourRetail = 20
    }
    public enum DocumentInstructionManagementType
    {
        None = 0,
        Order = 1,
        Group = 2,
        PalletizedGroup = 3
    };
    public enum ReceptionToleranceType
    {
        None = -2,
        NoLimit = -1,
        UnAuthorized = 0,
        AuthorizedValue = 1,
        AuthorizedPercent = 2
    }
    public enum ProductVariantType
    {
        None = 0,
        PCB = 1,
        SPCB = 2,
        UVC = 3
    };
    public enum ParameterName
    {
        StockManagement,
        PickupPointMap,
        Invoice, 
        CustomerOrderFilter, 
        CarrierCodeExclusion, 
        SendErrorWebService, 
        CustomerOrderMonitoringId, 
        QuantitySecureManagement, 
        PrefixeFirstName, 
        PointRelaisCdiscount, 
        SinceOrderNumber, 
        SecondaryNameCodeProduct, 
        OrderCodeSeparator, 
        MultiShop, 
        OrderPrefix, 
        ProductPrefix, 
        AddressTruncate, 
        BundleManagement, 
        TrackingManagement, 
        PackingListAsComment, 
        LogManagement, 
        GiftManagement, 
        OrderLanguage, 
        OvhHostManagement, 
        customerMessageManagement, 
        CustomProductManagement, 
        SecondaryNameCodeOrder, 
        OrderContainsGifts, 
        ProductsExcluded, 
        CN23ExcludReductionPays, 
        GetLabelCarrier, 
        UpdateDeliveryDate, 
        RefundManagement, 
        CodeProductMetafield, 
        GetProductEvent, 
        GetCustomerOrderEvent, 
        GetSupplierOrderEvent, 
        GetReturnOrderEvent, 
        WeightUnit, 
        MultiSitesPrestashop, 
        SecondaryWebServiceUrl, 
        SendMailPPCustomer, 
        TagOrderSendMailPP, 
        TagFirstTimeOrder, 
        TagRecurringOrder, 
        ProductEventsExcluded, 
        TagOrderAccepted, 
        FieldOrderDetail, 
        StockIdGetProducts, 
        AddressMailNotificationPR, 
        GetPhysicalStockImage, 
        DefaultLocationsShopify, 
        TagsOrderParameter, 
        IntervalGetOrders, 
        GetPropertiesOrderLines,
        MaxDistancePickupPoint, 
        UpdateShippingDate, 
        EnableWebhook, 
        UpdateLastEventDate, 
        SetCMSClosestPickUpPoint, 
        AttributeNamePickupPoint, 
        TagUnBlockOrder, 
        TagsUnpaidOrder
    }
   
}
