using Crosslog.Crossdesk360.Common.Shared;
using System.Net;

namespace Crosslog.Crossdesk360.Domain.Errors
{
    public static class ClientErrors
    {
        #region Erros403
        public static readonly Error UserAccountNotVerified = new Error("40310", "Your account is not verified yet. Please contact to your administrator", (int)HttpStatusCode.Forbidden);
        public static readonly Error EmailAlreadyExists = new Error("40320", "Email already exists.", (int)HttpStatusCode.Forbidden);
        //new
        public static readonly Error EmailAlreadyConfirmed = new Error("40330", "Email already confirmed.", (int)HttpStatusCode.Forbidden);
        //LOCALIZATION
        public static readonly Error LocalizationAlreadyExists = new Error("400100", "Localization already exists", (int)HttpStatusCode.Forbidden);
        public static readonly Error RoleAlreadyExists = new Error("40340", "Role already exists", (int)HttpStatusCode.Forbidden);
        public static readonly Error KeyAlreadyExists = new Error("40350", "This key already exists for the selected application", (int)HttpStatusCode.Forbidden);
        public static readonly Error MenuAlreadyExists = new Error("40340", "Menu already exists", (int)HttpStatusCode.Forbidden);
        public static readonly Error ReturnNumberAlreadyExists = new Error("40360", "Return number already exists, creation is not possible.", (int)HttpStatusCode.Forbidden);
        public static readonly Error ProductWithSameReferenceExists = new Error("40370", "A product with the same reference exists in this set for another customer. Please use another set.", (int)HttpStatusCode.Forbidden);
        public static readonly Error AlreadyClaimOngoingForthisOrder = new Error("40390", "There already is a claim ongoing for this order.", (int)HttpStatusCode.Forbidden);
        public static readonly Error OrderALreadyExsists = new Error("40380", "Order number already exists. Creation cancelled.", (int)HttpStatusCode.Forbidden);

        public static readonly Error CanNotExportTracking = new Error("40381", "You don't have the right to export tracking.", (int)HttpStatusCode.Forbidden);
        public static readonly Error BarCodeAlreadyExists = new Error("40382", "This barcode is already assigned to the product {product_code}, creating an existing barcode is not allowed!", (int)HttpStatusCode.Forbidden);
        public static readonly Error BarCodeAlreadyAssigned = new Error("40383", "This barcode is already assigned to product {master_product_code}, please remove it from this product first.", (int)HttpStatusCode.Forbidden);

        #endregion

        #region Errors423
        public static readonly Error UserLockout = new Error("42310", "Your account is locked out. Please try again later.", (int)HttpStatusCode.Locked);
        #endregion

        #region Erros401
        public static readonly Error NoAccountExists = new Error("40120", "No account exists for this email.", (int)HttpStatusCode.Unauthorized);
        public static readonly Error NoUserRolesExists = new Error("40130", "No roles exists for this user.", (int)HttpStatusCode.Unauthorized);
        #endregion

        #region Erros404
        public static readonly Error UserNotFound = new Error("40410", "User not found.", (int)HttpStatusCode.NotFound);
        public static readonly Error LanguageNotFound = new Error("40411", "Language not found.", (int)HttpStatusCode.NotFound);
        public static readonly Error CustomerNotFound = new Error("40412", "Customer not found.", (int)HttpStatusCode.NotFound);
        public static readonly Error TemplateNotFound = new Error("40440", "Template not found.", (int)HttpStatusCode.NotFound);
        public static readonly Error NoReturnAnnouncement = new Error("40413", "No return announcement for this order, processing is not possible.", (int)HttpStatusCode.NotFound);
        public static readonly Error ProductNotExist = new Error("40414", "Product does not exist.", (int)HttpStatusCode.NotFound);
        public static readonly Error ProductDoesNotExistAttachedtoCustomer = new Error("40415", "This product does not exist or is not attached to this customer.", (int)HttpStatusCode.NotFound);
        public static readonly Error TicketNotFound = new Error("40416", "Ticket not found.", (int)HttpStatusCode.NotFound);
        public static readonly Error OrderNoNotExist = new Error("40417", "Order number does not exist.", (int)HttpStatusCode.NotFound);
        public static readonly Error NoEventFound = new Error("40418", "No event was found for this order number.", (int)HttpStatusCode.NotFound);
        public static readonly Error NoProductFound = new Error("40419", "No product found.", (int)HttpStatusCode.NotFound);
        public static readonly Error TrackingNotFound = new Error("40421", "Tracking can't be found ", (int)HttpStatusCode.NotFound);
        public static readonly Error ReturnNotFound = new Error("40422", "This return number does not exist", (int)HttpStatusCode.NotFound);
        public static readonly Error OrderNatureNotFound = new Error("40423", "Order nature not found", (int)HttpStatusCode.NotFound);
        public static readonly Error ProductVariantNotFound = new Error("40424", "Product variant not found.", (int)HttpStatusCode.NotFound);
        public static readonly Error ReturnLabelFileNotFound = new Error("40425", "The return label file was not found.", (int)HttpStatusCode.NotFound);
        public static readonly Error DefaultProductNotFound = new Error("40426", "The default product [productCode] does not exist.", (int)HttpStatusCode.NotFound);
        public static readonly Error EmailNotFoundForCustomer = new Error("40427", "Email not found for the customer.", (int)HttpStatusCode.NotFound);

        public static readonly Error NotFound = new Error("NOTFOUND", "{name} Not Found.", (int)HttpStatusCode.NotFound);
        public static readonly Error ClaimNotFound = new Error("40428", "Claim Not Found", (int)HttpStatusCode.NotFound);
        public static readonly Error TrackingOrderNumberNotFound = new Error("40429", "Tracking {trackingNumber} of the {orderNumber} command not found", (int)HttpStatusCode.NotFound);
        public static readonly Error ClaimRetailNotFound = new Error("40430", "ClaimRetail not found for ClaimId={claimId}, PackId={packId}", (int)HttpStatusCode.NotFound);
        public static readonly Error OrderGroupingNotFound = new Error("400431", "OrderGrouping does not exist.", (int)HttpStatusCode.NotFound);
        public static readonly Error SupplierOrderRetailNotFound = new Error("400432", "No matching SupplierOrderRetail record found.", (int)HttpStatusCode.NotFound);

        #endregion

        #region Errors400
        public static readonly Error UnableDeleteUser = new Error("40010", "Unable to delete user.", (int)HttpStatusCode.BadRequest);
        public static readonly Error UnableManageUser = new Error("40020", "Unable to manage user roles.", (int)HttpStatusCode.BadRequest);
        public static readonly Error UnableEditUser = new Error("40030", "Unable to edit user.", (int)HttpStatusCode.BadRequest);
        public static readonly Error InvalidInvitationId = new Error("40050", "Invalid invitation ID", (int)HttpStatusCode.BadRequest);
        public static readonly Error UnableUpdateLockout = new Error("40060", "Unable to update user lockout status", (int)HttpStatusCode.BadRequest);
        public static readonly Error UnableUpdate2FAStatus = new Error("40070", "Unable to update user 2fa status", (int)HttpStatusCode.BadRequest);
        public static readonly Error PasswordResetFailled = new Error("40080", "Password reset failled", (int)HttpStatusCode.BadRequest);
        public static readonly Error UnableRegisterUser = new Error("40090", "Unable to register user", (int)HttpStatusCode.BadRequest);

        public static readonly Error InvalidCredentials = new Error("400110", "Credentials not valid", (int)HttpStatusCode.BadRequest);
        public static readonly Error InvalidLoginDetail = new Error("400120", "The login detail is incorrect", (int)HttpStatusCode.BadRequest);
        public static readonly Error IncorrectBarcodeScan = new Error("400121", "The format of the scanned barcode is incorrect.", (int)HttpStatusCode.BadRequest);

        public static readonly Error InvalidProvider = new Error("400130", "Invalid provider", (int)HttpStatusCode.BadRequest);
        public static readonly Error EmailIncorrect = new Error("400131", "Email address is incorrect", (int)HttpStatusCode.BadRequest);
        public static readonly Error OrderNumberRequired = new Error("400132", "The order number is required.", (int)HttpStatusCode.BadRequest);
        public static readonly Error CarrierChoiceRequired = new Error("400133", "The choice of carrier is required.", (int)HttpStatusCode.BadRequest);
        public static readonly Error CompanyNameRequired = new Error("400134", "Company or name are required.", (int)HttpStatusCode.BadRequest);
        public static readonly Error AddressRequired = new Error("400135", "Address1 is required.", (int)HttpStatusCode.BadRequest);
        public static readonly Error CityRequired = new Error("400136", "City is required.", (int)HttpStatusCode.BadRequest);
        public static readonly Error CountryRequired = new Error("400137", "country is required.", (int)HttpStatusCode.BadRequest);
        public static readonly Error CountryDeliveryCodeIncorrect = new Error("400138", "The country of delivery code is incorrect or missing.", (int)HttpStatusCode.BadRequest);
        public static readonly Error ZipCodeRequired = new Error("400139", "Zip code is required.", (int)HttpStatusCode.BadRequest);

        //ToKen Errors
        public static readonly Error TokenExpired = new Error("400140", "Token has expired", (int)HttpStatusCode.BadRequest);
        public static readonly Error TokenInvliadSignature = new Error("400141", "Token has an invalid signature", (int)HttpStatusCode.BadRequest);
        public static readonly Error TokenAudienceInvalid = new Error("400142", "Token audience is invalid", (int)HttpStatusCode.BadRequest);
        public static readonly Error TokenIssuerInvalid = new Error("400143", "Token issuer is invalid", (int)HttpStatusCode.BadRequest);
        public static readonly Error InvalidToken = new Error("400144", "Invalid Token", (int)HttpStatusCode.BadRequest);


        //Parcel Service
        public static readonly Error TrayIsNotBeingPackedYet = new Error("400151", "This Tray is not being packed", (int)HttpStatusCode.BadRequest);
        public static readonly Error ProductIsNotBeingPacked = new Error("400152", "The product is not being packed", (int)HttpStatusCode.BadRequest);
        public static readonly Error ProductIsPackedByUser = new Error("400153", "The product is being packed by User", (int)HttpStatusCode.BadRequest);
        public static readonly Error Duplicateentry = new Error("400154", "A critical lock already exists for this record", (int)HttpStatusCode.BadRequest);
        public static readonly Error UnableDeleteMenu = new Error("400160", "Unable to delete menu.", (int)HttpStatusCode.BadRequest);

        //Return Service
        public static readonly Error ProductCodeUnknown = new Error("400161", "Ce code produit est inconnu.", (int)HttpStatusCode.BadRequest);
        public static readonly Error IndicateStorageSet = new Error("400162", "Please indicate the product's storage set.", (int)HttpStatusCode.BadRequest);
        public static readonly Error StorageSetInvalid = new Error("400163", "The storage set is invalid", (int)HttpStatusCode.BadRequest);
        public static readonly Error QuantityInvalid = new Error("400164", "The quantity is not valid", (int)HttpStatusCode.BadRequest);
        public static readonly Error NumberOfLabelsLimited = new Error("400165", "Number of labels limited to 350, operation cancelled.", (int)HttpStatusCode.BadRequest);
        public static readonly Error SameLockCode = new Error("400166", "This order already has the same lock code.", (int)HttpStatusCode.BadRequest);
        public static readonly Error ReturnCreationFailled = new Error("400167", "Return not found and order number empty, impossible to create a return without this information", (int)HttpStatusCode.BadRequest);
        public static readonly Error QtyDecreaseFailled = new Error("400168", "Please indicate the product's storage package.", (int)HttpStatusCode.BadRequest);
        public static readonly Error BundleAlreadyPresent = new Error("400169", "Un lot différent pour ce produit est déjà présent dans ce support. Il est impossible d'ajouter plusieurs lots différents du même produit dans un même support. Veuillez créer un nouveau support pour ce lot, merci !", (int)HttpStatusCode.BadRequest);


        public static readonly Error ProductCodeRequired = new Error("400170", "Product Code is Required.", (int)HttpStatusCode.BadRequest);
        public static readonly Error QuantityCannotBeNegative = new Error("400171", "La quantité sur un support ne peut pas être négative!", (int)HttpStatusCode.BadRequest);
        public static readonly Error ReturnNumberNotFound = new Error("400172", "Return number does not exist", (int)HttpStatusCode.BadRequest);
        public static readonly Error InvalidReturnStatusForUpdate = new Error("400173", "The return status does not allow modification.", (int)HttpStatusCode.BadRequest);
        public static readonly Error OrderReturnNotFound = new Error("400174", "OrderReturn not found for CustomerId [customerId] and ReturnNumber [returnNumber].", (int)HttpStatusCode.NotFound);
        public static readonly Error QualityCodeRequired = new Error("400180", "Quality is Required.", (int)HttpStatusCode.BadRequest);

        //Order Service
        public static readonly Error ErrorAddOrderCurrentGroup = new Error("400181", "Error adding order to current group.", (int)HttpStatusCode.BadRequest);
        public static readonly Error PostalCodeFormatIncorrect = new Error("400182", "The postal code format is incorrect for the destination country.", (int)HttpStatusCode.BadRequest);
        public static readonly Error PostalCodeIncorrectForCountry = new Error("400183", "The postal code format is incorrect for the destination country.", (int)HttpStatusCode.BadRequest);
        public static readonly Error ProvinceIncorrect = new Error("400184", "The province is incorrect for the destination country.", (int)HttpStatusCode.BadRequest);
        public static readonly Error BillingCountryCodeIncorrect = new Error("400185", "The billing country code is incorrect or missing.", (int)HttpStatusCode.BadRequest);
        public static readonly Error AtleastOneCommandLine = new Error("400186", "Please enter at least one command line.", (int)HttpStatusCode.BadRequest);
        public static readonly Error AtleastOneOrderLine = new Error("400187", "Please enter at least one order line for the CN23 customs declaration.", (int)HttpStatusCode.BadRequest);
        public static readonly Error DefaultProduct = new Error("400188", "The default product", (int)HttpStatusCode.BadRequest);
        public static readonly Error DoestNotExsist = new Error("400189", "does not exist.", (int)HttpStatusCode.BadRequest);
        public static readonly Error ProductCode = new Error("400190", "Product Code", (int)HttpStatusCode.BadRequest);
        public static readonly Error DuplicateOder = new Error("400191", "is duplicated on the order.", (int)HttpStatusCode.BadRequest);
        public static readonly Error AnomalyCalculationNatureOrder = new Error("400192", "Anomaly in the calculation of the nature of the order.", (int)HttpStatusCode.BadRequest);
        public static readonly Error NatureCommadDoesNotExsist = new Error("400193", "The nature of command does not exist.", (int)HttpStatusCode.BadRequest);
        public static readonly Error BrandNotFound = new Error("400194", "Brand Not Found", (int)HttpStatusCode.BadRequest);
        public static readonly Error CarrierMandatory = new Error("400195", "The relay point for this carrier is mandatory.", (int)HttpStatusCode.BadRequest);
        public static readonly Error RelayPointNotExsist = new Error("400196", "\r\nThe relay point entered does not exist for the selected carrier.", (int)HttpStatusCode.BadRequest);
        public static readonly Error CarrierNotFound = new Error("400197", "Carrier not found.", (int)HttpStatusCode.BadRequest);
        public static readonly Error OptionCodeRequired = new Error("400198", "option code is required", (int)HttpStatusCode.BadRequest);
        public static readonly Error OptionCodeInvalid = new Error("400199", "Option code is Invalid", (int)HttpStatusCode.BadRequest);
        public static readonly Error InternationalShipmentsEUMandatory = new Error("400200", "The amount for international shipments outside the EU is mandatory for the CN23 customs declaration.", (int)HttpStatusCode.BadRequest);
        public static readonly Error LanguageCodeNotExsists = new Error("400201", "The language code does not exist.", (int)HttpStatusCode.BadRequest);
        public static readonly Error BrandCodeLanguageNotExsists = new Error("400202", "The brand code associated with the language does not exist.", (int)HttpStatusCode.BadRequest);
        public static readonly Error MobileNoNotProvided = new Error("400203", "Mobile number is not provided.", (int)HttpStatusCode.BadRequest);
        public static readonly Error OrderNotFound = new Error("400204", "Order not found!", (int)HttpStatusCode.BadRequest);
        public static readonly Error ErrorCustomerOrderCreate = new Error("400205", "Unable to create or update a customer order / The carrier cannot be managed by the customer without blocking shipping", (int)HttpStatusCode.BadRequest);
        public static readonly Error TaxRateNotFound = new Error("400206", "No Tax Rate Found", (int)HttpStatusCode.BadRequest);
        public static readonly Error SpaceStartEndprohibited = new Error("400207", "Spaces at the start and end of the chain are prohibited.", (int)HttpStatusCode.BadRequest);
        public static readonly Error SpecialCharacterProhibitted = new Error("400208", "Special characters are prohibited.", (int)HttpStatusCode.BadRequest);
        public static readonly Error PhoneNoNotValid = new Error("400209", "Phone number is not valid.", (int)HttpStatusCode.BadRequest);
        public static readonly Error ProductAlreadyExsist = new Error("400210", "Already existing product.", (int)HttpStatusCode.BadRequest);
        public static readonly Error ProductCodeMandatory = new Error("400211", "The product code is mandatory", (int)HttpStatusCode.BadRequest);
        public static readonly Error WordingMandatory = new Error("400212", "The wording is mandatory.", (int)HttpStatusCode.BadRequest);
        public static readonly Error PriceNotNegative = new Error("400213", "Prices cannot be negative.", (int)HttpStatusCode.BadRequest);
        public static readonly Error ProductChangeNotPossible = new Error("400214", "Changing a product type is not possible if the product is already assigned to an order.", (int)HttpStatusCode.BadRequest);
        public static readonly Error BundleComponentsMandatory = new Error("400215", "Bundle components are mandatory for a bundle product.", (int)HttpStatusCode.BadRequest);
        public static readonly Error BundleComponentsProhibitedPhysicalProduct = new Error("400216", "Bundle components are prohibited for a physical product.", (int)HttpStatusCode.BadRequest);
        public static readonly Error ProductNotFound = new Error("400217", "Product Not Found", (int)HttpStatusCode.BadRequest);
        public static readonly Error CommandNotExsist = new Error("400218", "This command does not exist.", (int)HttpStatusCode.BadRequest);
        public static readonly Error CommandModificationNotAllow = new Error("400219", "The status of the command does not allow its modification.", (int)HttpStatusCode.BadRequest);
        public static readonly Error ImpossibleToModify = new Error("400220", "A burst in progress, impossible to modify this command.", (int)HttpStatusCode.BadRequest);
        public static readonly Error DuplicateSerialNumber = new Error("400221", "Duplicate Serial Number", (int)HttpStatusCode.BadRequest);
        public static readonly Error CountryCodeNotFound = new Error("400222", "Country Code not Found", (int)HttpStatusCode.BadRequest);
        public static readonly Error CarrierCodeNotFound = new Error("400223", "Carrier Code not Found", (int)HttpStatusCode.BadRequest);
        public static readonly Error DuplicateProductCommad = new Error("400224", "The product [0] of the command [1] is duplicate in the command.", (int)HttpStatusCode.BadRequest);
        public static readonly Error DefaultProductCodeNotExsists = new Error("400225", "Default Product Code does not exsist", (int)HttpStatusCode.BadRequest);
        public static readonly Error ProductCodeDuplicate = new Error("400225", "Product code is duplicated on the order.", (int)HttpStatusCode.BadRequest);
        public static readonly Error ProductOrderNotExsist = new Error("400226", "the Product [0] of the order does not exsist.", (int)HttpStatusCode.BadRequest);
        public static readonly Error ProductUserManual = new Error("400227", "The product [productCode] in the order does not have the required number of instructions.\r\n", (int)HttpStatusCode.BadRequest);
        public static readonly Error LotQuantityIsGreater = new Error("400228", "The total lot quantities of product [productCode] exceed the product quantity.", (int)HttpStatusCode.BadRequest);
        public static readonly Error ProductLotDoesNotExist = new Error("400229", "The lot [lotNumber] of product [productCode] does not exist.", (int)HttpStatusCode.BadRequest);
        public static readonly Error ProductLotInsufficientQuantity = new Error("400230", "The lot [lotNumber] of product [productCode] does not have the required quantity for this order.", (int)HttpStatusCode.BadRequest);
        public static readonly Error UnknownVatCodeForProduct = new Error("400231", "Unknown VAT code for product [productCode].", (int)HttpStatusCode.BadRequest);
        public static readonly Error IncotermCodeNotFoundForCarrier = new Error("400232", "The Incoterm code does not exist for the carrier.", (int)HttpStatusCode.BadRequest);
        public static readonly Error BundleComponentDoesNotExist = new Error("400233", "The bundle component does not exist.", (int)HttpStatusCode.BadRequest);
        public static readonly Error ProductCodeAlreadyUsed = new Error("400234", "Product code is already used on another product.", (int)HttpStatusCode.BadRequest);
        public static readonly Error BarCodeAlreadyUsed = new Error("400235", "Barcode is already used on another product.", (int)HttpStatusCode.BadRequest);
        public static readonly Error SupplierReferenceAlreadyUsed = new Error("400236", "Supplier reference is already used on another product.", (int)HttpStatusCode.BadRequest);
        public static readonly Error InvalidSupplierCountryCode = new Error("400237", "Invalid supplier country code for the product.", (int)HttpStatusCode.BadRequest);
        public static readonly Error TokenInsertError = new Error("400238", "An error occurred while inserting a new record into the token table. Error message: [errorMessage]", (int)HttpStatusCode.BadRequest);
        public static readonly Error OrderNotFoundForCustomer = new Error("400239", "Order with the specified number was not found for the customer.", (int)HttpStatusCode.BadRequest);
        public static readonly Error DeliveryAddressNotFound = new Error("400240", "Delivery address not found for the customer and order.", (int)HttpStatusCode.BadRequest);
        public static readonly Error BillingAddressNotFound = new Error("400241", "Billing address not found for customer [customerId] and order [orderNumber]", (int)HttpStatusCode.NotFound);
        public static readonly Error AuthenticatedUserNotFound = new Error("400242", "Authenticated user not found.", (int)HttpStatusCode.BadRequest);
        public static readonly Error UserNotAuthorizedToCancelPackages = new Error("400243", "The user is not authorized to cancel the packages of this order.", (int)HttpStatusCode.BadRequest);
        public static readonly Error RequestedLotQuantityExceedsAvailable = new Error("400244", "The requested quantity for lot [lotCode] exceeds the available quantity.", (int)HttpStatusCode.BadRequest);
        public static readonly Error TotalQuantityMismatch = new Error("400245", "The total quantity does not match the expected quantity.", (int)HttpStatusCode.BadRequest);
        public static readonly Error CannotCancelPacksDueToOrderState = new Error("400246", "Cannot cancel packs under the current order state.", (int)HttpStatusCode.BadRequest);
        public static readonly Error NoPacksParcelId = new Error("400247", "No Packs have ParcelId", (int)HttpStatusCode.BadRequest);
        public static readonly Error CarrierServiceIntegrationEmailFailed = new Error("400248", "Failed to send carrier service integration error email.", (int)HttpStatusCode.BadRequest);
        public static readonly Error ErrorNotificationEmailFailed = new Error("400249", "Failed to send error notification email.", (int)HttpStatusCode.BadRequest);
        public static readonly Error GeneralAddressError = new Error("400250", "An error occurred for address [address]: [errorMessage]", (int)HttpStatusCode.BadRequest);
        public static readonly Error CourierPlanningShortLinkCreationFailed = new Error("400251", "The short link was not created correctly for courier delivery planning.", (int)HttpStatusCode.BadRequest);
        public static readonly Error BurstInProgressCannotCancelOrder = new Error("400252", "A burst is in progress; it is not possible to cancel this order.", (int)HttpStatusCode.Conflict);
        public static readonly Error CannotCancelOrderDueToState = new Error("400253", "Cannot cancel the order under its current state.", (int)HttpStatusCode.BadRequest);
        public static readonly Error OrderNotSaved = new Error("400254", "Unable to Save Order.", (int)HttpStatusCode.BadRequest);
        public static readonly Error NameIsRequired = new Error("400255", "Name is required.", (int)HttpStatusCode.BadRequest);
        public static readonly Error CannotUpdateNoExistingData = new Error("400256", "Cannot update as no existing data was found.", (int)HttpStatusCode.BadRequest);
        public static readonly Error AccessDeniedToUser = new Error("400258", "Access Denied: You do not have permission to access the Warehouse. You are registered with Crossdesk360 but not with Warehouse. Please contact your administrator for access.", (int)HttpStatusCode.BadRequest);


        public static readonly Error TruckDoNotExists = new Error("400255", "The truck number {truckId} does not exist.", (int)HttpStatusCode.BadRequest);
        public static readonly Error CollectionCodeNotFound = new Error("400256", "Collection code not found.", (int)HttpStatusCode.BadRequest);
        public static readonly Error DeclarationReqAlreadyReg = new Error("400257", "A declaration request is already registered on {declaredDate} for the truck (Id={truckId}), we do not allow parallel declarations for the same truck!", (int)HttpStatusCode.BadRequest);
        public static readonly Error DescriptionObligatory = new Error("400259", "The description is obligatory", (int)HttpStatusCode.BadRequest);
        public static readonly Error UnknownDisputeStatus = new Error("400260", "Dispute status {claimStateCode} unknown", (int)HttpStatusCode.BadRequest);
        public static readonly Error DisputeNumberError = new Error("400261", "Error in dispute number", (int)HttpStatusCode.BadRequest);
        public static readonly Error CarrierReimbursementMustDeclared = new Error("400262", "Error in dispute number", (int)HttpStatusCode.BadRequest);
        public static readonly Error DisputeUpdate = new Error("400263", "Dispute update: Unknown tracking error {trackingNumber}", (int)HttpStatusCode.BadRequest);

        public static readonly Error NoTrackingDataFound = new Error("400258", "No tracking data found for this truck {truckId}", (int)HttpStatusCode.BadRequest);


        public static readonly Error NoDataFound = new Error("ClientError.NODATAFOUND", "We couldn’t find any results.", (int)HttpStatusCode.BadRequest);
        public static readonly Error QueryObjNull = new Error("ClientError.QueryObjNull", "Query object cann't be null", (int)HttpStatusCode.BadRequest);



        //Preparation Service
        public static readonly Error ReIssueIsNotPossible = new Error("400264", "Reissue is not possible, the order packaging date is more than 30 days ago", (int)HttpStatusCode.BadRequest);
        public static readonly Error GiftCardLoadRequired = new Error("400265", "Please load a gift card for customer : [0] and validate.", (int)HttpStatusCode.BadRequest);
        public static readonly Error CreatingTruckNotPossible = new Error("400266", "Aucun colis n'est à charger, la création d'un camion est impossible.", (int)HttpStatusCode.BadRequest);
        public static readonly Error NoInvoiceAssociatedWithOrder = new Error("400267", "No invoice number associated with the order.", (int)HttpStatusCode.BadRequest);

        //SupplierArrival Service
        public static readonly Error WarehouseConfigurationProblemForUser = new Error("400268", "Probleme de parametrage entrepot pour l'utilisateur {username}. Merci de vous rapprocher de votre pilote.", (int)HttpStatusCode.BadRequest);
        public static readonly Error SupplierArrivalNotFound = new Error("400269", "No SupplierArrival found with ID [supplierArrivalId].", (int)HttpStatusCode.NotFound);
        public static readonly Error MailSendingError = new Error("400270", "Error while sending the mail.", (int)HttpStatusCode.BadRequest);
        public static readonly Error InvalidCacheKey = new Error("400269", "Invalid Cache Keys", (int)HttpStatusCode.BadRequest);
        public static readonly Error SelectItemsToProcess = new Error("400271", "Veuillez sélectionner un/des éléments à traiter.", (int)HttpStatusCode.BadRequest);

        //Product Service
        public static readonly Error OrderBlockedPackingImpossible = new Error("400305", "Order is blocked. Packing impossible", (int)HttpStatusCode.BadRequest);
        public static readonly Error WeightIsMandatory = new Error("400306", "Weight is mandatory.", (int)HttpStatusCode.BadRequest);
        public static readonly Error DangerousProductFieldsMissing = new Error("400310", "The product [productCode] is marked as Dangerous. The fields DangerousIdentificationNumber, DangerousPackingInstruction, DangerousRiskSymbol, and DangerousTechnicalName must be provided.", (int)HttpStatusCode.BadRequest);
        public static readonly Error DangerousProductEQFieldsMustBeEmpty = new Error("400311", "The product [productCode] is marked as Dangerous (EQ). The fields DangerousIdentificationNumber, DangerousPackingInstruction, DangerousRiskSymbol, and DangerousTechnicalName must be left empty.", (int)HttpStatusCode.BadRequest);
        public static readonly Error MandatoryFieldMissing = new Error("400313", "The parameter [paramName] cannot be null or empty.", (int)HttpStatusCode.BadRequest);
        public static readonly Error InvalidSlotFormat = new Error("400314", "Invalid format for parameter [paramName]. Expected format like '8h/10h'.", (int)HttpStatusCode.BadRequest);

        public static readonly Error InvalidSoapResponseElement = new Error("400315", "Invalid SOAP response: Cannot parse [element].", (int)HttpStatusCode.BadRequest);
        public static readonly Error PriceMustBePositive = new Error("400316", "The price must be positive.", (int)HttpStatusCode.BadRequest);
        public static readonly Error MissingSoapElement = new Error("400317", "No [element] element found in the SOAP response.", (int)HttpStatusCode.BadRequest);

        //ImportOrder Service
        public static readonly Error TemplateNotSelected = new Error("400401", "Please select a template.", (int)HttpStatusCode.BadRequest);
        public static readonly Error InvalidLineFormat = new Error("400402", "Line format is incorrect.", (int)HttpStatusCode.BadRequest);
        public static readonly Error UnknownCountryCode = new Error("400403", "Unknown country code.", (int)HttpStatusCode.BadRequest);
        public static readonly Error LastNameRequired = new Error("400404", "Last name is required.", (int)HttpStatusCode.BadRequest);
        public static readonly Error InvalidOrderDateFormat = new Error("400405", "Order date format is incorrect.", (int)HttpStatusCode.BadRequest);
        public static readonly Error InvalidProductQuantityFormat = new Error("400406", "Product quantity format is incorrect.", (int)HttpStatusCode.BadRequest);
        public static readonly Error InvalidProductPriceFormat = new Error("400407", "Product price format is incorrect.", (int)HttpStatusCode.BadRequest);
        public static readonly Error ProductUnitPriceHTRequired = new Error("400408", "ProductUnitPriceHT is required and can't be 0.", (int)HttpStatusCode.BadRequest);
        public static readonly Error InvalidOriginCountryCode = new Error("400409", "Origine country code is incorrect.", (int)HttpStatusCode.BadRequest);
        public static readonly Error UnknownProductNature = new Error("400410", "Product nature unknown.", (int)HttpStatusCode.BadRequest);
        public static readonly Error InvalidProductWeightFormat = new Error("400411", "Product weight format is incorrect.", (int)HttpStatusCode.BadRequest);
        public static readonly Error LineProcessingError = new Error("400412", "[line] [lineNumber] : [errorMessage]", (int)HttpStatusCode.BadRequest);
        public static readonly Error CustomsNomenclatureRequired = new Error("400413", "Customs Nomenclature is required.", (int)HttpStatusCode.BadRequest);
        public static readonly Error ProductCodeMustBeFirstField = new Error("400414", "Product code must be the first product field defined in the line.", (int)HttpStatusCode.BadRequest);
        public static readonly Error RecordNotFoundForUpdate = new Error("400415", "Can't update as no existing record found.", 400);
        public static readonly Error InvalidFieldFormat = new Error("400416", "Invalid format for field [fieldName].", (int)HttpStatusCode.BadRequest);
        public static readonly Error UnknownCarrier = new Error("400417", "Unrecognized carrier", (int)HttpStatusCode.BadRequest);
        public static readonly Error UnrecognizedCountry = new Error("400418", "Unrecognized country.", (int)HttpStatusCode.BadRequest);
        public static readonly Error InvalidAppointmentDateFormat = new Error("400419", "Invalid appointment date format.", (int)HttpStatusCode.BadRequest);
        public static readonly Error InvalidParentOrderNumber = new Error("400420", "Invalid parent order number.", (int)HttpStatusCode.BadRequest);
        public static readonly Error InvalidPreparationPriority = new Error("400421", "Invalid preparation priority.", (int)HttpStatusCode.BadRequest);
        public static readonly Error InvalidPreparationDate = new Error("400422", "Invalid preparation date.", (int)HttpStatusCode.BadRequest);
        public static readonly Error InvalidQuantityFormat = new Error("400423", "Invalid quantity format.", (int)HttpStatusCode.BadRequest);
        public static readonly Error InvalidBatchDateFormat = new Error("400424", "Invalid batch date format.", (int)HttpStatusCode.BadRequest);
        public static readonly Error CustomerMissingProductCode = new Error("400425", "The customer does not contain the product code.", (int)HttpStatusCode.BadRequest);
        public static readonly Error AnnotatedQuantityError = new Error("400426", "Error on the annotated quantity.", (int)HttpStatusCode.BadRequest);
        public static readonly Error QuantityReceivedError = new Error("400427", "Error on quantity received.", (int)HttpStatusCode.BadRequest);
        public static readonly Error ReturnNumberRequired = new Error("400428", "The return number must not be null.", (int)HttpStatusCode.BadRequest);
        public static readonly Error UnknownReasonCode = new Error("400429", "The unknown reason code.", (int)HttpStatusCode.BadRequest);
        public static readonly Error ProductCodeFirstField = new Error("400430", "The product code must be the first product field defined in the line.", (int)HttpStatusCode.BadRequest);

        //StockSupport Service
        public static readonly Error StockSupportNotFound = new Error("400501", "Stock support not found", (int)HttpStatusCode.BadRequest);
        public static readonly Error StorageMediaDeleted = new Error("400502", "Support de stockage déjà supprimé! merci de contacter votre responsable", (int)HttpStatusCode.BadRequest);

        //SupplierOrder Service
        public static readonly Error ProductNotFoundForThisCode = new Error("400269", "Le produit {code} de la commande {orderNumber} n'existe pas.", (int)HttpStatusCode.BadRequest);
        public static readonly Error LotNotFoundForThisOrder = new Error("400270", "Le lot pour le produit {lotCode} de la commande {orderNumber} est obligatoire.", (int)HttpStatusCode.BadRequest);
        public static readonly Error ProductFamilyRequiredForCustomsDeclaration = new Error("400271", "La famille du produit {code} de la commande {orderNumber} est obligatoire pour la déclaration douanière.", (int)HttpStatusCode.BadRequest);
        public static readonly Error ExpireDateRequiredForProductInOrder = new Error("400272", "La date du lot {lotCode} pour le produit {code} de la commande {orderNumber} est obligatoire.", (int)HttpStatusCode.BadRequest);
        public static readonly Error SerialNumberNotMatchingWithProductQuantity = new Error("400273", "Le numéro de série est obligatoire pour le produit {code}.", (int)HttpStatusCode.BadRequest);
        public static readonly Error StokevalueIsInCorrectForProduct = new Error("400274", "La valeur {stokeState} de StockState est incorrecte pour le numéro de série {SerialNumber} du produit {code}.", (int)HttpStatusCode.BadRequest);
        public static readonly Error SerialNumbrDisableOrInPurchaseOrder = new Error("400275", "La gestion des numéros de série est désactivée pour le produit {code} ou sur le système des commandes fournisseurs.", (int)HttpStatusCode.BadRequest);
        public static readonly Error SupplierOrderNotExist = new Error("400276", "This supplier order does not exist.", (int)HttpStatusCode.BadRequest);
        public static readonly Error ModifyingSupplierOrderIsNotAllowed = new Error("400277", "The status of the supplier order does not allow it to be modified.", (int)HttpStatusCode.BadRequest);
        public static readonly Error CanNotCancelInItsCurrentState = new Error("400278", "Cannot cancel order under its current state.", (int)HttpStatusCode.BadRequest);
        public static readonly Error PackNumberUnknown = new Error("400279", "Pack number unknown.", (int)HttpStatusCode.BadRequest);
        public static readonly Error InvalidStockState = new Error("400512", "Invalid stock state.");

        //OrderManagement Service 
        public static readonly Error OrderNotInColisedStatus = new Error("400551", "The order is not in colised status.", (int)HttpStatusCode.BadRequest);
        public static readonly Error TransportAssignmentMissing = new Error("400552", "The package(s) [packNumbers] do not have a transport assignment. Complete the order with the necessary documents to unblock it.", (int)HttpStatusCode.BadRequest);
        public static readonly Error GlobalPackageDocumentMissing = new Error("400553", "The global package document is not assigned. Complete the order with the necessary documents to unblock it.", (int)HttpStatusCode.BadRequest);
        public static readonly Error NoFileUploaded = new Error("400554", "No file uploaded.", (int)HttpStatusCode.BadRequest);
        public static readonly Error InvalidPdfFile = new Error("400555", "Invalid PDF file.", (int)HttpStatusCode.BadRequest);
        public static readonly Error NoOrdersToGroup = new Error("400556", "No orders to group.", (int)HttpStatusCode.BadRequest);
        public static readonly Error OrdersNotManagedByClientCarrier = new Error("400557", "The order(s) [orderNumbers] are not managed by a client carrier.", (int)HttpStatusCode.BadRequest);
        public static readonly Error GroupingNotAllowedForMultipleCarriers = new Error("400558", "Grouping of orders is not allowed across multiple carriers.", (int)HttpStatusCode.BadRequest);
        public static readonly Error PalletizationNotAllowedCarrierNotManaged = new Error("400559", "Transport for orders [orderNumbers] is not managed by the client, palletization is not allowed.", (int)HttpStatusCode.BadRequest);
        public static readonly Error OrderGroupNotFound = new Error("400560", "Order Group not found", (int)HttpStatusCode.BadRequest);

        //CrossDocking Service
        public static readonly Error ClientLockedForBatch = new Error("400570", "A lock on the client prevents the batch launch. Please retry the operation later.", (int)HttpStatusCode.BadRequest);
        public static readonly Error CrossdockingAlreadyGenerated = new Error("400571", "Crossdocking has already been generated for this supplier order.", (int)HttpStatusCode.BadRequest);
        
        
        //ProductSheet Service
        public static readonly Error ProductNotExistForClient =                    new Error("400650", "This product does not exist for this client.", (int)HttpStatusCode.BadRequest);
        public static readonly Error LocationIsScrapType =                         new Error("400652", "This location is of scrap type; you cannot mark items as scrap here.", (int)HttpStatusCode.BadRequest);
        public static readonly Error ScrapNotAllowedInsufficientQuantity =         new Error("400653", "Scrap not allowed; insufficient quantity available.", (int)HttpStatusCode.BadRequest);
        public static readonly Error LocationNotFound =                            new Error("400651", "This location does not exist.", (int)HttpStatusCode.BadRequest);
        public static readonly Error LocationNotScrapType =                        new Error("400655", "This location is not of scrap type; you cannot perform a stock integration.", (int)HttpStatusCode.BadRequest);
        public static readonly Error WithdrawQuantityExceedsAvailable =            new Error("400656", "The quantity to remove exceeds the available quantity at the location.", (int)HttpStatusCode.BadRequest);
        public static readonly Error ScrapLocationTransferNotAllowed =             new Error("400657", "Scrap location transfer is not allowed.", (int)HttpStatusCode.BadRequest);
        public static readonly Error LocationReservedForPreparations =             new Error("400658", "This location is already reserved for preparations. Please finalize them first. If there is a shortage, please declare it using the missing items process.", (int)HttpStatusCode.BadRequest);
        public static readonly Error BurstPickingInProgress =                      new Error("400659", "The burst [burstPickingId] is currently being picked for this product; stock verification is not possible.", (int)HttpStatusCode.BadRequest);
        public static readonly Error ReplenishmentInProgress =                     new Error("400660", "This product has an ongoing replenishment; complete it before performing a stock verification.", (int)HttpStatusCode.Conflict);
        public static readonly Error SingleProductPreparationInProgress=           new Error("400661", "Single-product preparations are in progress for this product for orders [orderNumbers]. Stock verification is not possible.", (int)HttpStatusCode.Conflict);
        public static readonly Error CrossdockingPreparationInProgress=            new Error("400662", "A crossdocking preparation is in progress for this product; stock verification is not possible.", (int)HttpStatusCode.Conflict);
        public static readonly Error SingleProductPreparationInProgressForProduct= new Error("400663", "Single-product preparations are in progress for product [productCode] for orders [orderNumbers]; stock verification is not possible.", (int)HttpStatusCode.Conflict);
        public static readonly Error StockVerificationImpossible =                 new Error("400664", "Single-product preparations are in progress for product [productCode] and orders [orderNumbers]; stock verification is impossible.", (int)HttpStatusCode.BadRequest);
        public static readonly Error ProductNotFoundOrNotLinked =                  new Error("400665", "This product does not exist or is not linked to this client.", (int)HttpStatusCode.BadRequest);
        public static readonly Error BurstInProgressSecondProduct =                new Error("400666", "Burst [burstPickingIdSecondProduct] is in progress on this product, stock verification is impossible. Please try again.", (int)HttpStatusCode.BadRequest);
        public static readonly Error BurstInProgress =                             new Error("400667", "Burst [burstPickingId] is in progress on this product, stock verification is impossible. Please try again. ", (int)HttpStatusCode.BadRequest);
        public static readonly Error StockMovementNotAllowed =                     new Error("400668", "Stock movement is not allowed, please contact a team leader or supervisor.", (int)HttpStatusCode.BadRequest);
        public static readonly Error CommentIsMandatory =                          new Error("400669", "Comment is mandatory.", (int)HttpStatusCode.BadRequest);
        public static readonly Error CategoryTypeCodeInvalid =                     new Error("400670", "CategoryTypeCode [categoryTypeCode] must be a valid integer string.", (int)HttpStatusCode.BadRequest);
        public static readonly Error NoLocationAvailableWithThisBase =             new Error("400671", "No location is available with this base.", (int)HttpStatusCode.BadRequest);
        public static readonly Error NoQuantityAssignedToLocation =                new Error("400672", "No quantity of this product is assigned to this location.", (int)HttpStatusCode.BadRequest);
        public static readonly Error GroupNumberNotExist =                         new Error("400673", "The group number does not exist.", (int)HttpStatusCode.BadRequest);
        public static readonly Error StockVerificationInProgress =                 new Error("400674", "This stock verification is in progress. Only login [login] can complete it.", (int)HttpStatusCode.BadRequest);
        public static readonly Error TransferInProgress =                          new Error("400675", "A transfer is in progress on this reference; stock verification is not possible.", (int)HttpStatusCode.BadRequest);
        public static readonly Error StockVerificationCreationError =              new Error("400676", "An error occurred during the creation of this stock verification; please contact the operations department and provide this reference: [groupNumber].", (int)HttpStatusCode.BadRequest);
        public static readonly Error ProductForCustomerNotFound =                  new Error("400677", "Product with code '[productCode]' for customer [customerId] not found.", (int)HttpStatusCode.NotFound);
        public static readonly Error NoProductQuantityAssignedToLocation =         new Error("400678", "No quantity of this product is assigned to this location.", (int)HttpStatusCode.BadRequest);
        public static readonly Error LocationAlreadyAssignedToProduct =            new Error("400679", "This location is already assigned to product [productCode].", (int)HttpStatusCode.BadRequest);
        public static readonly Error TransferQuantityExceedsLimit =                new Error("400680", "You cannot transfer [transferQuantity] units of this product. The maximum transferable quantity is [maxTransferableQuantity].", (int)HttpStatusCode.BadRequest);
        public static readonly Error CustomsLocationTransferNotAllowed =           new Error("400681", "This location is under customs; transfer is not allowed.", (int)HttpStatusCode.BadRequest);
        public static readonly Error LotMismatchBetweenLocations =                 new Error("400682", "The lot of the source location is different from that of the target location; transfer is not allowed.", (int)HttpStatusCode.BadRequest);
        public static readonly Error TransformationQuantityNotMultipleOfPCB=       new Error("400683", "Transformation not possible; the location quantity is not a multiple of the PCB.", (int)HttpStatusCode.BadRequest);
        public static readonly Error SourceAndTargetLocationsIdentical =           new Error("400684", "The source and target locations are identical.", (int)HttpStatusCode.BadRequest);
        public static readonly Error TargetLocationVariantMismatch =               new Error("400685", "The variant of the target location is different from the selected one.", (int)HttpStatusCode.BadRequest);
        public static readonly Error LocationByIdNotFound =                        new Error("400686", "Location with Id [locationId] not found.", (int)HttpStatusCode.NotFound);
        public static readonly Error ProductVariantActionNotFound =                new Error("400687", "ProductVariantAction not found for CustomerId=[customerId], ProductCode=[productCode].", (int)HttpStatusCode.NotFound);
        public static readonly Error LocationAssignedToAnotherClient =             new Error("400688", "Location [locationCode] is assigned to another client; stock verification is not allowed on other clients' locations.", (int)HttpStatusCode.BadRequest);
        public static readonly Error LocationAssignedToAnotherReference =          new Error("400689", "Location [locationCode] is assigned to another reference; stock verification is not allowed on other references.", (int)HttpStatusCode.BadRequest);
        public static readonly Error ProductLotNotFound =                          new Error("400690", "Product lot with ID [productLotId] not found.", (int)HttpStatusCode.NotFound);
        public static readonly Error StockVerificationByIdNotFound =               new Error("400691", "StockVerification with ID [stockVerificationId] not found.", (int)HttpStatusCode.NotFound);
        public static readonly Error NoLocationFoundById =                         new Error("400692", "No location found for LocationId=[locationId].", (int)HttpStatusCode.NotFound);
        public static readonly Error NoProductFoundForCustomer =                   new Error("400693", "No product found for CustomerId=[customerId] and ProductCode=[productCode].", (int)HttpStatusCode.NotFound);
        public static readonly Error OrderLineNotFound =                           new Error("400694", "No matching order line found for CustomerId=[customerId], OrderNumber=[orderNumber], ProductCode=[productCode].", (int)HttpStatusCode.NotFound);
        public static readonly Error StockVerificationByGroupNotFound =            new Error("400695", "No StockVerification records found for GroupNumber: [groupNumber].", (int)HttpStatusCode.NotFound);
        public static readonly Error BurstNotFound =                               new Error("400696", "No burst found with BurstId=[burstId].", (int)HttpStatusCode.NotFound);
        public static readonly Error LocationNotFoundForCustomer =                 new Error("400697", "Location '[location]' not found for customer [customerId].", (int)HttpStatusCode.NotFound);
        public static readonly Error BurstPickingInProgressRetry =                 new Error("400698", "The burst [burstPickingId] is currently being picked for this product; stock verification is not possible. Please try again.", (int)HttpStatusCode.Conflict);
        public static readonly Error LocationNotExistOrNotAssignedToClient =       new Error("400699", "This location does not exist or is not assigned to this client.", (int)HttpStatusCode.BadRequest);

        //IdentificationOrder Service
        public static readonly Error ProductAnomaly = new Error("400600", "This product is unknown, please treat it as an anomaly.");
        public static readonly Error ArrivalIdIsMandatory = new Error("400601", "The arrival number is mandatory.");
        public static readonly Error PendingProblemResolution = new Error("400602", "This arrival number is pending problem resolution.");
        public static readonly Error ArrivalNumberAlreadyProcessed = new Error("400603", "This arrival number is already processed.");
        public static readonly Error ArrivalNumberUnknown = new Error("400604", "This arrival number is unknown.");
        public static readonly Error BLStatusIsMandatory = new Error("400605", "BL status is mandatory.");
        public static readonly Error BLNumberIsMandatory = new Error("400606", "The BL number is mandatory.");
        public static readonly Error ClosingSupplierOrderIsNotPossible = new Error("400607", "Closing the supplier order is not possible because the subset {orderGroupPackId} is being stored.");
        

        //ReceptionService
        public static readonly Error NoQtyRcvOnTheseSupplierOrders = new Error("400700", "No quantity is to be received on these supplier orders.");
        public static readonly Error RangeConfigAndUseIsImpossible = new Error("400701", "The configuration of this range is not complete and its use is impossible.");
        public static readonly Error PossibleToRcvOnlyPhysicalProd = new Error("400702", "It is possible to receive only physical products.");
        public static readonly Error ProductCodeExisrForAnotherProductPrintLbl = new Error("400703", "This internal product code already exists for another product. Please print a label.");
        public static readonly Error NotPossibleToMixDiffVariantsForSameStorage = new Error("400704", "It is not possible to mix different variants in the same storage set.");
        public static readonly Error NotPossibleToMixIdentRefFromTwoSupplier = new Error("400705", "It is not possible to mix identical references from two different supplier orders in the same storage set.");
        public static readonly Error ProdWithSameRefExistInPickingSetForAnotherCustomer = new Error("400706", "A product with the same reference exists in this picking set for another customer. Please use another set.");
        public static readonly Error ProdWithSameRefExistInSetReservedForAnotherCustomer = new Error("400707", "A product with the same reference exists in this set reserved for another customer. Please use another set.");
        public static readonly Error CFRegulationIsImpossiblePickingStgIsIncorrect = new Error("400708", "CF regulation is impossible, the picking storage assembly is non-existent or incorrect.");
        public static readonly Error CFRegulationIsImpossibleReserveStgIsIncorrect = new Error("400709", "CF regulation is impossible, the reserve storage unit is non-existent or incorrect.");
        public static readonly Error ThisGeneratesNegvQtyOnPickingStg = new Error("400710", "This update generates negative quantities on the picking storage set. The operation is not possible.");
        public static readonly Error ThisGeneratesNegvQtyOnReservedStg = new Error("400711", "This update generates negative quantities on the reserve storage set. The operation is not possible.");
        public static readonly Error EnteredLotDoesNotCorrespondsToGrid = new Error("400712", "The entered lot does not correspond to the one selected in the grid, operation impossible.");
        public static readonly Error RefToCrossDockingIsImpossible = new Error("400713", "This reference to crossdocking quantities is impossible.");
        public static readonly Error SupplierOrderBatchNotExist = new Error("400714", "The supplier order batch does not exist, please contact the IT department.");
        public static readonly Error RemainingQtyToBeRcvPlsTryAgain = new Error("400715", "The remaining quantity to be received of this product on this supplier order is {0} Please change the value and try again.");
        public static readonly Error ToleranceReceptionParamIsEmpty = new Error("400716", "The 'tolerance_reception' parameter for customer {0} is empty.");
        public static readonly Error ValueOfToleranceReceptionParamIsIncorrect = new Error("400717", "The value '{0}' of the 'tolerance_reception' parameter for client {1} is incorrect.");
        public static readonly Error ProductNotFoundForCustomerAndProdCode = new Error("400718", "Product not found for CustomerId {0} and ProductCode {1}.");

        //ProductCategories Service
        public static readonly Error ProductNotFoundForThisCustomer = new Error("400719", "Product with code '{0}' not found for customer '{1}'.");


        //Prelevement Service
        public static readonly Error InventoryInProgress = new Error("400750", "An inventory is in progress, no movement is possible.");
        public static readonly Error BurstAlreadySampled = new Error("400751", "This burst has already been sampled.");
        public static readonly Error BurstInitializedInDifferentMode = new Error("400752", "This burst was initialized in a different mode, the operation is not possible.");
        public static readonly Error ProductIsNotPartOfBurst = new Error("400753", "This product is not part of the current burst.");
        public static readonly Error ProductIsNotorNoLongerPartOfBurst = new Error("400754", "The product is not or is no longer part of this burst.");
        public static readonly Error SeveralLocationsToSampleProduct = new Error("400755", "There are several locations to sample for this product.");
        public static readonly Error ClosePreSorting = new Error("400756", "Please close the pre-sorting beforehand.");
        public static readonly Error NoteMustCollectProduct = new Error("400757", "Please note that you must collect {0} {1}.");
        public static readonly Error NoteMustCollectQuantityOfProduct = new Error("400758", "Please note that you must collect {0} quantities of this product.");
        public static readonly Error ReplenishmentIsInProgress = new Error("400759", "A replenishment is in progress on the reference {0}. The burst cannot be closed.");
        public static readonly Error BurstNotExistOrIncorrectStatus = new Error("400760", "This burst does not exist or has an incorrect status.");


        //Pre-Tri Service
        public static readonly Error ClientNotOperateInDepositeMode = new Error("400800", "This client does not operate in deposit mode; closure is not possible.");
        public static readonly Error ProductNotExistSetItAside = new Error("400801", "This product does not exist, please set it aside.");
        public static readonly Error ProductIsNotAffectedByAnyGust = new Error("400802", "This product is not affected by any of the current gusts.");


        //AffectationMeuble Service
        public static readonly Error BurstInitiatedInDiffModeOprIsImpossible = new Error("400825", "This burst was initiated in a different mode; the operation is impossible.");
        public static readonly Error FurnitureNotExist = new Error("400826", "The selected piece of furniture does not exist.");
        public static readonly Error FurnitureIsInUse = new Error("4008267", "The selected piece of furniture is currently in use.");
        public static readonly Error FurnitureIsSortedPlsClose = new Error("400828", "A piece of furniture is being sorted on burst number {burstId} please close it beforehand.");
        public static readonly Error BurstNotExistOrSampled = new Error("400829", "The selected burst does not exist or has not been sampled.");
        public static readonly Error BurstHasFinishedbeingPrepared = new Error("400830", "The burst has finished being prepared.");
        public static readonly Error FurnitureCompartmentInSufficiant = new Error("400831", "The number of compartments required for this piece of furniture is insufficient.");


        //AffectationBac Service
        public static readonly Error BurstNoLongerExist = new Error("400875", "The burst does not exist or is not assigned to any furniture.");
        public static readonly Error BinAlreadyAssignedToFurniture = new Error("400876", "This bin is already assigned to the furniture {0}.");
        public static readonly Error ContainerIsCurrentlyBeingPackaged = new Error("400877", "This container is currently being packaged.");
        public static readonly Error TankIsUndergoingAnomaly = new Error("400878", "This tank is currently undergoing anomaly processing.");
        public static readonly Error BoxDoesNotExist = new Error("400879", "This box does not exist.");
        public static readonly Error SlotIsNotAssignedToFurniture = new Error("400880", "This slot is not assigned to the furniture in this burst.");
        public static readonly Error SlotAlreadyAllocated = new Error("400881", "The number of slots needed for this batch of furniture has already been allocated.");
        public static readonly Error IdentifierIncorrectPleaseDestroyBin = new Error("400882", "The identifier is incorrect, please destroy this bin and take another one.");
        public static readonly Error BurstModeIsNotSingleControl = new Error("400883", "The burst mode is not single-control; preparation by model is impossible.");
        public static readonly Error AllSlotsAreOccupiedPrepIsImpossible = new Error("400884", "All the slots in this piece of furniture are occupied; it is not possible to add new commands.");
        public static readonly Error NotAllProductsHaveModelPrepIsImpossible = new Error("400885", "Not all products in the batch have a model. This type of preparation is impossible.");



        //Expedition Service
        public static readonly Error UnsupportedStringComparisonOperator = new Error("400850", "Unsupported operator '[operator]' for string comparison.", (int)HttpStatusCode.BadRequest);
        public static readonly Error UnsupportedPropertyOrConditionType = new Error("400851", "Unsupported property or condition value type.", (int)HttpStatusCode.BadRequest);
        public static readonly Error PropertyNotFoundOnType = new Error("400852", "Property '[propertyName]' does not exist on type 'TransportPlanEvaluatedResult'.", (int)HttpStatusCode.BadRequest);
        public static readonly Error NoReturnServiceConfigured = new Error("400853", "No return service is configured for this destination.", (int)HttpStatusCode.BadRequest);
        public static readonly Error ReturnServiceNotConfigured = new Error("400854", "This return service is not configured for this destination.", (int)HttpStatusCode.BadRequest);
        public static readonly Error OrderStatusNotAllowedForReturnLabel = new Error("400855", "The order status does not allow the generation of a return label.", (int)HttpStatusCode.BadRequest);
        public static readonly Error CustomerOrderNotFound = new Error("400856", "The customer order was not found.", (int)HttpStatusCode.NotFound);
        public static readonly Error TransportPlanInvalidProperty = new Error("400857", "Property '[field]' does not exist on type 'TransportPlanEvaluatedResult'.", (int)HttpStatusCode.BadRequest);
        public static readonly Error ContainerIsNotBeingPackaged = new Error("400858", "Ce bac n'est pas en cours de colisage.", (int)HttpStatusCode.BadRequest);
        public static readonly Error PartialOrder = new Error("400859", "Commande partielle, en attente de décision du client. Déposer les colis dans la zone de blocage APC BtoB", (int)HttpStatusCode.BadRequest);


        //AffectationZone Service
        public static readonly Error ProductMustPlacedInSingleProductArea = new Error("400900", "This product must be placed in a single-product area.");
        public static readonly Error ProductIsNotPartOfList = new Error("400901", "This product is not part of the list of single-product samples taken.");
        public static readonly Error ProductIsNotToBeAssignedToSpecificArea = new Error("400902", "This product is not to be assigned to a specific area; it must be packaged directly in a single-product workshop.\r\n");
        public static readonly Error ImpossibleToAssignThisProductToZone = new Error("400903", "An anomaly has been reported on this order; it is impossible to assign this product to a zone.");
        public static readonly Error AreaDoesNotExist = new Error("400904", "This area does not exist.");
        public static readonly Error AreaIsAssignedToAnotherPreparationSet = new Error("400905", "This area is assigned to another preparation set.");
        public static readonly Error ProductLoadingIsClosedInThisArea = new Error("400906", "Product loading is closed in this area.");

        //Pack service
        public static readonly Error PackNotFound = new Error("400950", "Pack not found.", (int)HttpStatusCode.NotFound);
        public static readonly Error OrderNumberUnknown = new Error("400951", "Order number unknown", (int)HttpStatusCode.NotFound);
        public static readonly Error InvalidStatusForCreatePack = new Error("400952", "Le statut de la commande ne permet pas la création d'un colis.", (int)HttpStatusCode.BadRequest);
        public static readonly Error PrinterNotConfigured = new Error("400953", "Cette imprimante n'est pas configurée", (int)HttpStatusCode.BadRequest);
        public static readonly Error ProductMissing = new Error("400954", "Le produit {productCode} est manquant dans la commande", (int)HttpStatusCode.BadRequest);

        //ControlePesee
        public static readonly Error PlaceTrayInAnomalyPosition = new Error("4001050", "Veuillez placer le bac en anomalie.", (int)HttpStatusCode.BadRequest);
        public static readonly Error NoProductShouldBePackagedInBin = new Error("4001051", "Aucun produit n'est à coliser dans ce bac.", (int)HttpStatusCode.BadRequest);
        public static readonly Error ContainerDoesNotNeedToBeChecked = new Error("4001052", "This container does not need to be checked. {messageTypeColisage}", (int)HttpStatusCode.BadRequest);
        public static readonly Error NoProductsWereScanned = new Error("4001053", "Aucun produit n'a été scanné.", (int)HttpStatusCode.BadRequest);
        public static readonly Error ContainerCheckComplete = new Error("4001054", "Controle du bac terminé.", (int)HttpStatusCode.BadRequest);


        //TriColis Service
        public static readonly Error ParcelSelectionRequired =           new Error("400A01", "Please choose a package.", (int)HttpStatusCode.BadRequest);
        public static readonly Error ParcelBlockedPendingDocumentation = new Error("400A02", "Package number [packNumber] is held pending documentation instructions. Place the package in the [customerCode] BtoB holding area.", (int)HttpStatusCode.BadRequest);
        public static readonly Error TrackingNumberNotFound =            new Error("400A03", "Tracking number not found.", (int)HttpStatusCode.NotFound);
        public static readonly Error ParcelBlockedGreenLetterParameter = new Error("400A04", "Parcel is blocked due to client parameter 'Green Letter / Destineo Kdo packing date'.", (int)HttpStatusCode.BadRequest);
        public static readonly Error ParcelBlockedCutoffParameter =      new Error("400A05", "Parcel is blocked until the next business day due to client parameter 'Laposte expedition cutoff'.", (int)HttpStatusCode.BadRequest);
        public static readonly Error TrackingNumberUnsortable =          new Error("400A06", "This tracking number is not associated with any parcel or is not sortable.", (int)HttpStatusCode.BadRequest);
        public static readonly Error ParcelNotFound =                    new Error("400A07", "Parcel not found.", (int)HttpStatusCode.NotFound);
        public static readonly Error MasterAirWayBillNotArrived =        new Error("400A08", "The MasterAirWayBill has not been declared as arrived at the shipping hub.", (int)HttpStatusCode.BadRequest);
        public static readonly Error ParcelCustomsStatusForbidden =      new Error("400A09", "The customs status of this parcel ('[state]') does not allow sorting.", (int)HttpStatusCode.BadRequest);
        public static readonly Error TrackingAlreadyScanned =            new Error("400A10", "This tracking number has already been scanned. Operation not allowed.", (int)HttpStatusCode.BadRequest);
        public static readonly Error ZoneNotShippable =                  new Error("400A11", "This zone cannot be shipped.", (int)HttpStatusCode.BadRequest);
        public static readonly Error IndexUnsortable =                   new Error("400A12", "This index is not associated with any parcel or is not sortable.", (int)HttpStatusCode.BadRequest);
        public static readonly Error PalletUnknown =                     new Error("400A13", "This pallet number is unknown.", (int)HttpStatusCode.NotFound);
        public static readonly Error SortingErrorOccurred =              new Error("400A14", "A sorting error has occurred: Pallet '[pallet]', Parcel '[parcel]'.", (int)HttpStatusCode.BadRequest);
        public static readonly Error PalletUnknownOrAssigned =           new Error("400A15", "This pallet number is unknown or already assigned to a truck.", (int)HttpStatusCode.BadRequest);
        public static readonly Error BurstGlobalNotFound =               new Error("400A16", "No BurstGlobal record found for TemporaryPackId '[tempId]'.", (int)HttpStatusCode.NotFound);
        public static readonly Error PreparationZoneNotFound =           new Error("400A17", "PreparationZone with ID [zoneId] not found.", (int)HttpStatusCode.NotFound);
        public static readonly Error SortingErrorWithPickupNumbers =     new Error("400A18", "Une erreur de tri est survenue : Pickup : [pickupPointNumberMasterPack]. Colis : [pickupPointNumber].", (int)HttpStatusCode.BadRequest);

        //TransfertPalette Service
        public static readonly Error PalletAlreadyAttachedToTruck = new Error("400A26", "L'opération de transfert est impossible, la palette est déjà attachée à un camion.", (int)HttpStatusCode.BadRequest);


        //PreparationAuto Service
        public static readonly Error OneMoreResuppliesIsOnSameBatch = new Error("400975", "One or more resupplies are in progress on this batch.");
        public static readonly Error BurstDoesNotOriginateFromSameProduct = new Error("400976", "This burst of gas does not originate from similar products; the operation is impossible.");
        public static readonly Error BurstNotExist = new Error("400977", "Burst does not exist.");
        public static readonly Error PleaseLoadGiftForCustomer = new Error("400978", "Please load a gift card for the customer {0}.");
        public static readonly Error OrderNumbersNotFound = new Error("400979", "Order number not found for this burstId.");

        //Repartition Service
        public static readonly Error TruckLockedNoMoreParcelsAllowed = new Error("400B01", "The truck is locked, adding more parcels is not allowed.", (int)HttpStatusCode.BadRequest);
        public static readonly Error ParcelAssignedToDifferentCollectPoint = new Error("400B02",  "This parcel must be delivered to [expected] and not [actual].",(int)HttpStatusCode.BadRequest);
        public static readonly Error OrderProductsNotLabeled = new Error("400B03","Products of order {orderNumber} are not all labeled, truck loading is impossible.", (int)HttpStatusCode.BadRequest);
        public static readonly Error CrossdockOrderProductsNotLabeled =new Error("400B04","Products of crossdock order {orderNumber} are not all labeled, truck loading is impossible.",(int)HttpStatusCode.BadRequest);
        public static readonly Error PalletNotInUndeclaredList = new Error("400B05", "Pallet not available in the undeclared list.", (int)HttpStatusCode.BadRequest);
        public static readonly Error PalletAssignedToDifferentCollectPoint = new Error("400B06","This pallet must be delivered to {expected} and not {actual}.",(int)HttpStatusCode.BadRequest);
        public static readonly Error OrderProductsNotLabeledOrNotExited = new Error("400B07", "Products of order {orderNumber} are not all labeled or not removed from the area, truck loading is impossible.",(int)HttpStatusCode.BadRequest);
        public static readonly Error PackWithBarcodeNotFound = new Error("400B08","Pack with barcode '{barcode}' not found.",(int)HttpStatusCode.NotFound);

        //Conditionnement Service
        public static readonly Error ItemIsBeingPackagedByAnotherUser = new Error("400A51", "This item is currently being packaged by another user!");
        public static readonly Error UserIsBeingPrePackagedForItem = new Error("400A52", "The user {0} is currently being pre-packaged for this item.");
        public static readonly Error ProductIsNotCurrentlyBeingPackaged = new Error("400A53", "This product is not currently being packaged.");
        public static readonly Error PleaseScanSupportBeforeProceed = new Error("400A54", "The single-pickup support packaging mode is enabled for customer {0}. Please scan the support before proceeding.");
        public static readonly Error WaitinCustomerDecisionPlacePackageInBtoBArea = new Error("400A55", "Partial order, awaiting customer decision. Place packages in the APC BtoB holding area.");
        public static readonly Error OrderIsBlockedPackagingIsImpossible = new Error("400A56", "This order is blocked; packaging is impossible.");



        //ControleColis
        public static readonly Error BinNotFoundOrAlreadyPacked = new Error("400A75", "Bac inexistant ou déjà colisé.", (int)HttpStatusCode.BadRequest);
        public static readonly Error NoParcelsForOrder = new Error("400A76", "Aucun colis n'existe pour cette commande.", (int)HttpStatusCode.BadRequest);
        public static readonly Error ProductCodeUnknownWithValue = new Error("400A77", "Ce produit '{productCode}' n'existe pas ou son code barre est inconnu.", (int)HttpStatusCode.BadRequest);
        public static readonly Error ParcelIdNotExist = new Error("400A78", "L'identifiant du colis n'existe pas.", (int)HttpStatusCode.NotFound);
        public static readonly Error ParcelIdAlreadyUsed = new Error("400A79", "L'identifiant du colis est déjà utilisé.", (int)HttpStatusCode.BadRequest);

        //ListeModele Service
        public static readonly Error RaidIsClosedOperationImpossible = new Error("400B25", "The raid is already closed, the operation is impossible.");
        public static readonly Error TemplateIsLockedByUserContactAdmin = new Error("400B26", "This template is locked by a user, please contact your administrator.");
        public static readonly Error NoOtherLocAvlForProdQtyOperaionImpossible = new Error("400B27", "No other location is available for this product and quantity, the operation is impossible.");


        #endregion

        #region Errors500
        public static readonly Error SomethingWentWrong = new Error("50010", "Something went wrong", (int)HttpStatusCode.InternalServerError);
        public static readonly Error ShortLinkCodeIsNull = new Error("50011", "Short link code returned is null or empty.", (int)HttpStatusCode.InternalServerError);
        public static readonly Error PickupPointAssignmentFailed = new Error("50012", "Failed to assign the nearest pickup point to the customer's address.", (int)HttpStatusCode.InternalServerError);
        public static readonly Error FailedGenerateDocument = new Error("50013", "Failed to generate the document", (int)HttpStatusCode.InternalServerError);
        public static readonly Error InvoiceRetailScheduledError = new Error("50014", "InvoiceRetail failed: {error}", (int)HttpStatusCode.InternalServerError);
        public static readonly Error RemoteServerConnectionFailed = new Error("50015", "Unable to connect to the remote server.", (int)HttpStatusCode.ServiceUnavailable);
        public static readonly Error ContactCrossLogSupport = new Error("50016", "A critical error has occurred, please contact Crosslog technical support.", (int)HttpStatusCode.ServiceUnavailable);


        #endregion

        #region Errors502
        public static readonly Error ApiReturnedErrorStatus = new Error("502101", "API returned status code [statusCode]: [reasonPhrase]", (int)HttpStatusCode.BadGateway);
        #endregion

        public static Error InternalServerError(string message, int statusCode = (int)HttpStatusCode.InternalServerError)
            => new Error("50020", $"Unexpected Error :- {message}", statusCode);

        public static Error CustomError(CustomException ex)
            => new Error(ex?.Code ?? "500", ex.Message, ex.StatusCode);
    }
}
