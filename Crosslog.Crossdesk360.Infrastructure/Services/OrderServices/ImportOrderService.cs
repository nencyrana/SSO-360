using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.OrderServices;
using Crosslog.Crossdesk360.Application.Features.Order.CreateOrder;
using Crosslog.Crossdesk360.Application.Features.Order.GetByOrderNumber;
using Crosslog.Crossdesk360.Application.Features.Order.GetOrders;
using Crosslog.Crossdesk360.Application.Features.Order.UpdateOrder;
using Crosslog.Crossdesk360.Application.Features.Product.AddUpdateMappingRecords;
using Crosslog.Crossdesk360.Application.Features.Product.GetImportModel;
using Crosslog.Crossdesk360.Application.Features.Product.ImportProducts;
using Crosslog.Crossdesk360.Application.Features.QuickAccess.GetCountries;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.Results;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Models;
using Crosslog.Crossdesk360.Domain.Results;
using Crosslog.Crossdesk360.Domain.Shared;
using Crosslog.Crossdesk360.Infrastructure.Utilities;
using Mapster;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Globalization;
using System.Text;
using static Crosslog.Crossdesk360.Application.Features.Order.GetOrders.GetOrdersResult;

namespace Crosslog.Crossdesk360.Infrastructure.Services.OrderServices
{
    public class ImportOrderService(
            IOrderService orderService,
            IQuickAccessService quickAccessService,
            IToolsService toolsService,
            IGlobalCustomerService globalCustomerService,
            IExpeditionService expeditionService,
            IGlobalCustomerRepository repository,
            IProductService productService,
            IUserContext userContext,
            IReturnService returnService,
            ICustomExceptionService customExceptionService,
            ILocalizationService localizationService
        ) : IImportOrderService
    {
        public async Task<List<StandardListResult>> GetImportModelAsync(GetImportModelQuery query, CancellationToken cancellationToken = default)
        {
            int customerId = userContext.CustomerId;
            List<StandardListResult> mappingImport = await repository.GetQuery<MappingImport>()
                .Where(x => x.CustomerId == customerId && x.Type == query.Type)
                .Select(x => new StandardListResult
                {
                    Id = x.MappingImportId.ToString(CultureInfo.InvariantCulture),
                    Label = x.Name,
                    Information = x.Internal.ToString(CultureInfo.InvariantCulture)
                }).ToListAsync(cancellationToken);

            return mappingImport;
        }

        public async Task<Result> ImportProductsAsync(ImportProductsCommand command, CancellationToken ctx = default)
        {
            int customerId = userContext.CustomerId;
            string name = await globalCustomerService.GetCurrentUserLoginAsync(ctx);
            string rapport = string.Empty;
            string customerCode = await returnService.GetCustomerCodeByIdAsync(customerId);
            if (command.Model != "0")
            {
                Stream file = command.File.OpenReadStream();
                if (command.Type == 0)
                {
                    if (command.Model == AppConsts.SelectedApplication.EasyInject)
                        rapport = await ImportCustomerOrderAsync(customerId, file, name, customerCode, ctx);
                    else
                        rapport = await ImportCustomerOrdersAsync(customerId, int.Parse(command.Model, CultureInfo.InvariantCulture), file, name, customerCode, ctx);
                }
                else if (command.Type == 1)
                {
                    rapport = await ImportProductAsync(customerId, int.Parse(command.Model, CultureInfo.InvariantCulture), file, name, ctx);
                }
                else if (command.Type == 3)
                {
                    rapport = await ImportCustomerOrderReturnAsync(customerId, int.Parse(command.Model, CultureInfo.InvariantCulture), file, name, ctx);
                }
                else
                {
                    rapport = await ImportSupplierOrderAsync(customerId, int.Parse(command.Model, CultureInfo.InvariantCulture), file, name, ctx);
                }
            }
            else
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.TemplateNotSelected, ctx);
            }
            return Result.Success(rapport);
        }

        public async Task<string> ImportCustomerOrderAsync(int customerId, Stream content, string login, string companyName, CancellationToken cancellationToken = default)
        {
            return await repository.ExecuteInTransactionAsync(async () =>
            {
                List<GetCountriesResult> countries = await quickAccessService.GetCountriesCacheAsync(cancellationToken);
                List<ProductNature> productNatures = await repository.GetQuery<ProductNature>().ToListAsync(cancellationToken);

                int lineInsertCount = 0;
                int lineUpdateCount = 0;
                int lineReadCount = 0;

                StringBuilder errorMessage = new StringBuilder();

                Dictionary<string, GetOrdersResult> dicoOrderRetailEntities = new Dictionary<string, GetOrdersResult>();
                Dictionary<string, List<ProductResult>> dicoProductEntities = new Dictionary<string, List<ProductResult>>();
                Dictionary<string, Dictionary<int, TemporaryPack>> dicoTemporaryPacks = new Dictionary<string, Dictionary<int, TemporaryPack>>();
                Dictionary<string, List<TemporaryPackRetail>> dicoTemporaryPackRetails = new Dictionary<string, List<TemporaryPackRetail>>();
                Dictionary<string, decimal> dicoOrderAmount = new Dictionary<string, decimal>();
                Dictionary<string, bool> dicoOrderCustomsNomenclature = new Dictionary<string, bool>();
                UserInfoResult? user = await globalCustomerService.GetCurrentUserAsync(cancellationToken);
                StreamReader streamReader = new StreamReader(content, Encoding.Default);
                while (!streamReader.EndOfStream)
                {
                    try
                    {
                        lineReadCount++;
                        string? line = await streamReader.ReadLineAsync();
                        if (!string.IsNullOrEmpty(line))
                        {
                            string[] fields = line.Split(';');
                            if (!OrderHelper.IsValidCount(fields.Length))
                            {
                                fields = line.Split(',');
                            }
                            if (!OrderHelper.IsValidCount(fields.Length))
                            {
                                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.InvalidLineFormat, cancellationToken);
                            }
                            GetOrdersResult customerOrder = new GetOrdersResult
                            {
                                FinalCustomerNumber = "",
                                CustomerId = customerId
                            };
                            customerOrder.DeliveryAddress.Address1 = fields[(int)CustomerOrderField.Address1];
                            customerOrder.DeliveryAddress.Address2 = fields[(int)CustomerOrderField.Address2];
                            customerOrder.DeliveryAddress.Address3 = fields[(int)CustomerOrderField.Address3];
                            customerOrder.CarrierCode = fields[(int)CustomerOrderField.CarrierCode];
                            customerOrder.DeliveryAddress.City = fields[(int)CustomerOrderField.City];
                            customerOrder.DeliveryAddress.CorporateName = fields[(int)CustomerOrderField.CompagnyName];
                            if (fields.Length == 31)
                                customerOrder.DeliveryAddress.Siret = fields[(int)CustomerOrderField.Siret];
                            customerOrder.DeliveryAddress.Country = fields[(int)CustomerOrderField.Country];
                            if (!countries.Any(x => x.Code == customerOrder.DeliveryAddress.Country))
                                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.UnknownCountryCode, cancellationToken);
                            customerOrder.DeliveryAddress.Email = fields[(int)CustomerOrderField.Email];
                            customerOrder.DeliveryAddress.FirstName = fields[(int)CustomerOrderField.FirstName];
                            customerOrder.DeliveryAddress.LastName = fields[(int)CustomerOrderField.LastName];

                            if (string.IsNullOrEmpty(customerOrder.DeliveryAddress.LastName.Trim()))
                                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.LastNameRequired, cancellationToken);

                            customerOrder.DeliveryAddress.MobilePhone = fields[(int)CustomerOrderField.MobilePhone];
                            customerOrder.DeliveryAddress.Comments = fields[(int)CustomerOrderField.Observation];
                            customerOrder.OrderNumber = fields[(int)CustomerOrderField.OrderNumber];
                            customerOrder.ExternalNumber = fields[(int)CustomerOrderField.OrderNumber];
                            customerOrder.DeliveryAddress.Phone1 = fields[(int)CustomerOrderField.Phone1];
                            customerOrder.DeliveryAddress.ZipCode = fields[(int)CustomerOrderField.ZipCode];
                            if (!DateTime.TryParse(fields[(int)CustomerOrderField.OrderDate], CultureInfo.InvariantCulture, out DateTime orderDate))
                                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.InvalidOrderDateFormat, cancellationToken);
                            customerOrder.OrderDate = orderDate;
                            customerOrder.BillingAttribute.Currency = fields[(int)CustomerOrderField.Currency];
                            customerOrder.Expeditor = new ExpeditorResult();

                            customerOrder.Expeditor.Name = fields[(int)CustomerOrderField.ExpeditorName];
                            customerOrder.Expeditor.Address = fields[(int)CustomerOrderField.ExpeditorAddress];
                            customerOrder.Expeditor.ZipCode = fields[(int)CustomerOrderField.ExpeditorZipCode];
                            customerOrder.Expeditor.City = fields[(int)CustomerOrderField.ExpeditorCity];
                            customerOrder.Expeditor.Country = fields[(int)CustomerOrderField.ExpeditorCountry];

                            OrderHelper.GetOrderRetailLine(customerOrder).Label = fields[(int)CustomerOrderField.ProductName];
                            if (!int.TryParse(fields[(int)CustomerOrderField.ProductQuantity], out int productQuantity))
                                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.InvalidProductQuantityFormat, cancellationToken);

                            OrderHelper.GetOrderRetailLine(customerOrder).Quantity = productQuantity;

                            decimal productUnitPriceHT;
                            if (!decimal.TryParse(fields[(int)CustomerOrderField.ProductUnitPriceHT].Replace(".", ","), out productUnitPriceHT))
                                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.InvalidProductPriceFormat, cancellationToken);

                            OrderHelper.GetOrderRetailLine(customerOrder).UnitPriceHT = productUnitPriceHT;
                            int counter = await toolsService.GetCounterAsync(null, customerId, "ProductCode", true, cancellationToken);
                            ProductResult productResult = new ProductResult();
                            productResult.ProductCode = counter.ToString(CultureInfo.InvariantCulture);
                            productResult.Title = fields[(int)CustomerOrderField.ProductName];

                            productResult.CustomsNomenclature = fields[(int)CustomerOrderField.ProductCustomsNomenclature];
                            dicoOrderCustomsNomenclature.TryAdd(customerOrder.OrderNumber, true);

                            if (string.IsNullOrEmpty(productResult.CustomsNomenclature.Trim()))
                                dicoOrderCustomsNomenclature[customerOrder.OrderNumber] = false;

                            productResult.UnitPriceTTC = productUnitPriceHT;

                            if (!dicoOrderAmount.ContainsKey(customerOrder.OrderNumber))
                                dicoOrderAmount.Add(customerOrder.OrderNumber, 0);
                            dicoOrderAmount[customerOrder.OrderNumber] += productUnitPriceHT * productQuantity;

                            if (productResult.UnitPriceTTC == 0)
                                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ProductUnitPriceHTRequired, cancellationToken);

                            productResult.OriginCountry = fields[(int)CustomerOrderField.ProductOriginCountry];
                            if (!countries.Any(x => x.Code == productResult.OriginCountry))
                                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.InvalidOriginCountryCode, cancellationToken);

                            productResult.Nature = fields[(int)CustomerOrderField.ProductNature];
                            if (!productNatures.Any(x => x.Code == productResult.Nature))
                                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.UnknownProductNature, cancellationToken);

                            decimal productWeight;
                            if (!decimal.TryParse(fields[(int)CustomerOrderField.ProductWeight].Replace(".", ","), out productWeight))
                                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.InvalidProductWeightFormat, cancellationToken);
                            productResult.Weight = productWeight;

                            dicoProductEntities.TryAdd(customerOrder.OrderNumber, new List<ProductResult>());
                            dicoProductEntities[customerOrder.OrderNumber].Add(productResult);

                            OrderHelper.GetOrderRetailLine(customerOrder).Code = productResult.ProductCode;

                            if (customerOrder.GaugeUnit != null && customerOrder.GaugeUnit.ToUpper() == "GR")
                            {
                                customerOrder.Gauge = customerOrder.Gauge / 1000;
                                customerOrder.GaugeUnit = "KG";
                            }
                            customerOrder.CustomerCode = companyName;

                            if (customerOrder.Lines?.Count > 0)
                            {
                                if (dicoOrderRetailEntities.TryGetValue(customerOrder.OrderNumber, out GetOrdersResult? existingOrder))
                                {
                                    List<OrderLineResult> existingLines = existingOrder.Lines ?? new List<OrderLineResult>();
                                    existingLines.Add(customerOrder.Lines[0]);
                                    existingOrder.Lines = existingLines;
                                }
                                else
                                {
                                    dicoOrderRetailEntities[customerOrder.OrderNumber] = customerOrder;
                                }
                            }
                            else
                            {
                                dicoOrderRetailEntities.TryAdd(customerOrder.OrderNumber, customerOrder);
                            }


                            if (fields.Length > 29 && int.TryParse(fields[(int)CustomerOrderField.PackNumber], out int packNumber))
                            {
                                Dictionary<int, TemporaryPack> dicoCurrentTemporaryPack;
                                dicoTemporaryPacks.TryAdd(customerOrder.OrderNumber, new Dictionary<int, TemporaryPack>());
                                dicoCurrentTemporaryPack = dicoTemporaryPacks[customerOrder.OrderNumber];

                                TemporaryPack temporarypack;
                                TemporaryPack pack = new TemporaryPack
                                {
                                    PackNumber = packNumber,
                                    CreatedDate = DateTime.Now,
                                    CustomerId = customerId,
                                    Login = login,
                                    OrderNumber = $"{user?.AuthenticationUserId}-{customerOrder.OrderNumber}",
                                    Weight = 0,
                                    PackageType = "NUL"
                                };
                                dicoCurrentTemporaryPack.TryAdd(packNumber, pack);
                                temporarypack = dicoCurrentTemporaryPack[packNumber];
                                temporarypack.Weight += productWeight * productQuantity;
                                string key = customerOrder.OrderNumber + "-" + packNumber;
                                dicoTemporaryPackRetails.TryAdd(key, new List<TemporaryPackRetail>());

                                TemporaryPackRetail temporarypackretail = new TemporaryPackRetail();
                                temporarypackretail.ProductCode = productResult.ProductCode;
                                temporarypackretail.Quantity = productQuantity;
                                dicoTemporaryPackRetails[customerOrder.OrderNumber + "-" + packNumber].Add(temporarypackretail);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Dictionary<string, string> errorParams = new Dictionary<string, string>{
                        { "[line]", "line" },
                        { "[lineNumber]", lineReadCount.ToString(CultureInfo.InvariantCulture) },
                        { "[errorMessage]", ex.Message }
                    };
                        string errorMessageLine = ClientErrors.LineProcessingError.Description;
                        errorParams.ToList().ForEach(param => errorMessageLine = errorMessageLine.Replace(param.Key, param.Value, StringComparison.OrdinalIgnoreCase));
                        errorMessage.Append(errorMessageLine);
                    }
                }
                Dictionary<string, List<string>> dicoErrors = new Dictionary<string, List<string>>();
                foreach (KeyValuePair<string, GetOrdersResult> keyValue in dicoOrderRetailEntities)
                {
                    string entitySerialized = quickAccessService.SerializeResult(keyValue.Value);
                    int action = 0;
                    try
                    {
                        if (!dicoOrderCustomsNomenclature[keyValue.Key] && dicoOrderAmount[keyValue.Key] >= 22)
                            throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.CustomsNomenclatureRequired, cancellationToken);

                        await expeditionService.DeleteTemporaryPackAsync(customerId, user?.AuthenticationUserId + "-" + keyValue.Key, cancellationToken);
                        foreach (ProductResult productResult in dicoProductEntities[keyValue.Key].ToArray())
                        {
                            if (dicoOrderAmount[keyValue.Key] < 22)
                            {
                                productResult.CustomsNomenclature = string.Empty;
                            }
                            await productService.CreateProductAsync(customerId, productResult, cancellationToken);
                        }
                        if (!await CustomerOrderExistAsync(customerId, user?.AuthenticationUserId + "-" + keyValue.Value.OrderNumber, cancellationToken))
                        {
                            action = 0;
                            await orderService.CreateCustomerOrderAsync(customerId, (CreateOrderCommand)keyValue.Value, login, true, false, cancellationToken);
                            lineInsertCount++;
                        }
                        else
                        {
                            keyValue.Value.OrderNumber = user?.AuthenticationUserId + "-" + keyValue.Value.OrderNumber;
                            action = 1;
                            await orderService.UpdateCustomerOrderAsync(customerId, (UpdateOrderCommand)keyValue.Value, login, true, false, false, cancellationToken);
                            lineUpdateCount++;
                        }

                        if (dicoTemporaryPacks.TryGetValue(keyValue.Key, out Dictionary<int, TemporaryPack>? dicoOrderTemporaryPacks))
                        {
                            List<TemporaryPackRetail> temporaryPackRetailCreates = new List<TemporaryPackRetail>();

                            foreach (KeyValuePair<int, TemporaryPack> kvp in dicoOrderTemporaryPacks)
                            {
                                int temporaryPackId = await CreateTemporaryPackAsync(kvp.Value, cancellationToken);

                                string retailKey = $"{keyValue.Key}-{kvp.Value.PackNumber}";
                                if (dicoTemporaryPackRetails.TryGetValue(retailKey, out List<TemporaryPackRetail>? temporaryPackRetails))
                                {
                                    foreach (TemporaryPackRetail retail in temporaryPackRetails)
                                    {
                                        retail.TemporaryPackId = temporaryPackId;
                                        temporaryPackRetailCreates.Add(retail);
                                    }
                                }
                            }
                            await repository.AddRangeAsync(temporaryPackRetailCreates, saveChanges: true, cancellationToken);
                        }
                        await toolsService.CreateLogAsync(customerId, 0, action, keyValue.Value.OrderNumber, 0, "", entitySerialized, login);
                    }
                    catch (Exception ex)
                    {
                        errorMessage.AppendLine(CultureInfo.InvariantCulture, $"{await localizationService.GetLocalizationLabelValueAsync("Error.Import.Order", cancellationToken)}" +
                                $"{keyValue.Key} : {ex.Message}");
                        dicoErrors.Add(keyValue.Value.OrderNumber, new List<string> { ex.Message, entitySerialized, action.ToString(CultureInfo.InvariantCulture) });
                    }
                }
                if (dicoErrors.Keys.Count > 0)
                {
                    foreach (KeyValuePair<string, List<string>> keyValue in dicoErrors)
                    {
                        await toolsService.CreateLogAsync(customerId, 0, int.Parse(keyValue.Value[2], CultureInfo.InvariantCulture), keyValue.Key, 1, keyValue.Value[0], keyValue.Value[1], login);
                    }
                }
                if (string.IsNullOrEmpty(errorMessage.ToString()))
                {
                    errorMessage.AppendLine(lineInsertCount.ToString(CultureInfo.InvariantCulture) + await localizationService.GetLocalizationLabelValueAsync("Orders.Created.Correctly", cancellationToken));
                    errorMessage.Append(lineUpdateCount.ToString(CultureInfo.InvariantCulture) + await localizationService.GetLocalizationLabelValueAsync("Order.Modified.Correctly", cancellationToken));
                }
                return errorMessage.ToString();
            }, cancellationToken);
        }

        public async Task<string> ImportCustomerOrdersAsync(int customerId, int mappingImportId, Stream content, string name, string code, CancellationToken ctx)
        {
            return await repository.ExecuteInTransactionAsync(async () =>
            {
                MappingImportResult mappingImport = await toolsService.GetMappingAsync(mappingImportId, ctx);
                mappingImport.MappingImportRetailResults = await toolsService.GetMappingRetailAsync(mappingImportId, ctx);
                mappingImport.MappingImportCarrierResults = await toolsService.GetMappingCarrierAsync(customerId, mappingImportId, ctx);
                StreamReader streamReader = new StreamReader(content, Encoding.Default);
                List<GetCountriesResult> countries = await quickAccessService.GetCountriesCacheAsync(ctx);
                int lineInsertCount = 0;
                int lineUpdateCount = 0;
                int lineReadCount = 0;

                StringBuilder errorMessage = new StringBuilder();
                int productCodeMaster = int.Parse(await globalCustomerService.GetParameterValueAsync(customerId, "product_code_master", ctx), CultureInfo.InvariantCulture);

                Dictionary<string, GetOrdersResult> dicoOrderRetailEntities = new Dictionary<string, GetOrdersResult>();

                bool lockManage = false;
                bool recalcul = false;

                if (mappingImport.MappingImportRetailResults.Count == 1 && mappingImport.MappingImportRetailResults[0].MappingFieldId == 14)
                    recalcul = true;

                if (mappingImport.MappingImportRetailResults.Count == 2 && mappingImport.MappingImportRetailResults[0].MappingFieldId == 14 && mappingImport.MappingImportRetailResults[1].MappingFieldId == 74)
                    lockManage = true;

                while (!streamReader.EndOfStream)
                {
                    try
                    {
                        lineReadCount++;

                        string? line = await streamReader.ReadLineAsync();
                        if (!string.IsNullOrEmpty(line))
                        {
                            string productCode = string.Empty;
                            GetOrdersResult customerOrderEntity = new GetOrdersResult();

                            customerOrderEntity.FinalCustomerNumber = string.Empty;
                            customerOrderEntity.CustomerId = customerId;
                            List<string> fields = new();
                            if (!string.IsNullOrEmpty(mappingImport.Separator))
                            {
                                fields = line.Split(new string[] { mappingImport.Separator }, StringSplitOptions.None).ToList();
                            }

                            foreach (MappingImportRetailResult mappingImportRetailEntity in mappingImport.MappingImportRetailResults)
                            {
                                string value = string.Empty;
                                if (!string.IsNullOrEmpty(mappingImport.Separator))
                                    value = OrderHelper.GetValuePosition(mappingImportRetailEntity, fields);
                                else
                                    value = OrderHelper.GetValueSize(mappingImportRetailEntity, line).ToUpper(CultureInfo.InvariantCulture).TrimEnd();
                                Dictionary<int, Action<string>> fieldActions = new Dictionary<int, Action<string>>
                                {
                                    [1] = async v =>
                                    {
                                        MappingImportCarrierResult? carrierMatch = mappingImport.MappingImportCarrierResults.FirstOrDefault(c => string.Equals(c.Code, v, StringComparison.OrdinalIgnoreCase));

                                        if (carrierMatch != null)
                                            customerOrderEntity.CarrierCode = carrierMatch.CarrierCode;

                                        if (string.IsNullOrEmpty(customerOrderEntity.CarrierCode))
                                        {
                                            if (mappingImport.MappingImportCarrierResults.FirstOrDefault(c => string.Equals(c.Code, mappingImportRetailEntity.DefaultValue, StringComparison.OrdinalIgnoreCase)) is var carrierMatchTemp && carrierMatchTemp != null)
                                            {
                                                customerOrderEntity.CarrierCode = carrierMatchTemp.CarrierCode;
                                            }
                                        }
                                        if (string.IsNullOrEmpty(customerOrderEntity.CarrierCode))
                                            throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.UnknownCarrier, ctx);
                                    },
                                    [2] = v => customerOrderEntity.DeliveryAddress.LastName = OrderHelper.Truncate(v, 50),
                                    [3] = v => customerOrderEntity.DeliveryAddress.FirstName = OrderHelper.Truncate(v, 35),
                                    [4] = v => customerOrderEntity.DeliveryAddress.Address1 = OrderHelper.Truncate(v, 40),
                                    [5] = v => customerOrderEntity.DeliveryAddress.Address2 = OrderHelper.Truncate(v, 40),
                                    [6] = v => customerOrderEntity.DeliveryAddress.Address3 = OrderHelper.Truncate(v, 40),
                                    [7] = v => customerOrderEntity.DeliveryAddress.ZipCode = OrderHelper.Truncate(v, 20),
                                    [8] = v => customerOrderEntity.DeliveryAddress.Province = v,
                                    [9] = async v =>
                                    {
                                        GetCountriesResult? match = countries.FirstOrDefault(c =>
                                            string.Equals(c.Code, v, StringComparison.OrdinalIgnoreCase) ||
                                            string.Equals(c.Name, v, StringComparison.OrdinalIgnoreCase));

                                        if (match != null)
                                            customerOrderEntity.DeliveryAddress.Country = match.Code.ToUpper(CultureInfo.InvariantCulture);
                                        else
                                            throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.UnrecognizedCountry, ctx);
                                    },
                                    [10] = v => customerOrderEntity.DeliveryAddress.Email = OrderHelper.Truncate(v, 80),
                                    [11] = v => customerOrderEntity.DeliveryAddress.MobilePhone = v.Replace(".", "", StringComparison.OrdinalIgnoreCase).Replace(" ", "", StringComparison.OrdinalIgnoreCase),
                                    [12] = v => customerOrderEntity.DeliveryAddress.Comments = v,
                                    [13] = v => customerOrderEntity.DeliveryAddress.PickupPointNumber = v,
                                    [14] = async v =>
                                    {
                                        customerOrderEntity.OrderNumber = v;
                                        if (recalcul)
                                        {
                                            customerOrderEntity = await orderService.GetCustomerOrderAsync(new GetByOrderNumberQuery { OrderNumber = customerOrderEntity.OrderNumber }, ctx);
                                            customerOrderEntity.Nature = "";
                                        }
                                    },
                                    [15] = v => customerOrderEntity.DeliveryAddress.CorporateName = OrderHelper.Truncate(v, 50),
                                    [16] = v => customerOrderEntity.DeliveryAddress.City = OrderHelper.Truncate(v, 35),
                                    [17] = v => customerOrderEntity.BrandCode = v,
                                    [18] = async v => customerOrderEntity.Gauge = await ParseDecimal(v, "FORM.WEIGHT", ctx),
                                    [19] = v => customerOrderEntity.GaugeUnit = v,
                                    [20] = async v => customerOrderEntity.DeliveryAddress.InsuranceValue = await ParseDecimal(v, "Insurance", ctx),
                                    [21] = v => customerOrderEntity.FinalCustomerNumber = v,
                                    [22] = v => customerOrderEntity.GiftMessage = v,
                                    [23] = async v => customerOrderEntity.BillingAttribute.CustomerBillNumber = (int)await ParseDecimal(v, "TRANSLATION.INVOICENUMBER", ctx),
                                    [24] = async v => customerOrderEntity.BillingAttribute.Discount = await ParseDecimal(v, "discount", ctx),
                                    [25] = async v => customerOrderEntity.BillingAttribute.ShipmentPrice = await ParseDecimal(v, "Shipping.Costs", ctx),
                                    [26] = async v => customerOrderEntity.BillingAttribute.TotalOrder = await ParseDecimal(v, "Order_Amount", ctx),
                                    [27] = async v =>
                                    {
                                        if (productCodeMaster == 1)
                                        {
                                            Product? product = await repository.GetQuery<Product>().FirstOrDefaultAsync
                                                (p => p.CustomerId == customerId && p.ProductCode == v);

                                            if (product != null)
                                            {
                                                v = product.ProductCode!;
                                            }
                                            else
                                            {
                                                Product newProduct = new Product
                                                {
                                                    CustomerId = customerId,
                                                    ProductCodeSecondary = v
                                                };
                                                await repository.AddAsync(newProduct);
                                            }
                                        }
                                        productCode = v;
                                        OrderLineResult line = await GetOrderRetailLine(customerOrderEntity, productCode);
                                        line.Code = v;
                                    },
                                    [28] = async v =>
                                    {
                                        OrderLineResult line = await GetOrderRetailLine(customerOrderEntity, productCode);
                                        line.Label = v;
                                    },
                                    [29] = async v =>
                                    {
                                        OrderLineResult line = await GetOrderRetailLine(customerOrderEntity, productCode);
                                        line.Quantity = (int)await ParseDecimal(v, "RETURN.INPUT.QUANTITY", ctx);
                                    },
                                    [30] = async v =>
                                    {
                                        OrderLineResult line = await GetOrderRetailLine(customerOrderEntity, productCode);
                                        line.UnitPriceTTC = await ParseDecimal(v, "Product.Price", ctx);
                                    },
                                    [31] = async v =>
                                    {
                                        OrderLineResult line = await GetOrderRetailLine(customerOrderEntity, productCode);
                                        line.TvaRate = await ParseDecimal(v, "TRANSLATION.VATRATE", ctx);
                                    },
                                    [52] = v => customerOrderEntity.GiftFlag = OrderHelper.ParseBoolean(v) ? 1 : 0,
                                    [53] = v => customerOrderEntity.Language = v,
                                    [62] = v => customerOrderEntity.Nature = v,
                                    [63] = async v =>
                                    {
                                        if (!DateTime.TryParse(v, CultureInfo.InvariantCulture, out DateTime d))
                                            throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.InvalidOrderDateFormat, ctx);
                                        customerOrderEntity.OrderDate = d;
                                    },
                                    [65] = v => customerOrderEntity.DeliveryAddress.IdentityCardNumber = v,
                                    [67] = v => customerOrderEntity.BillingAttribute.Currency = v,
                                    [74] = async v => customerOrderEntity.LockCode = (int)await ParseDecimal(v, "Blocked.Field", ctx),
                                    [79] = v => customerOrderEntity.ExternalNumber = v,
                                    [80] = v => customerOrderEntity.CarrierOptionCode = v,
                                    [81] = async v =>
                                    {
                                        if (!DateTime.TryParse(v, CultureInfo.InvariantCulture, out DateTime d))
                                            throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.InvalidAppointmentDateFormat, ctx);
                                        customerOrderEntity.AppointmentDate = d;
                                    },
                                    [82] = v =>
                                    {
                                        if (!string.IsNullOrEmpty(v))
                                        {
                                            List<ParameterResult> parameters = customerOrderEntity.Parameters?.ToList() ?? new List<ParameterResult>();
                                            parameters.Add(new ParameterResult { Key = "DelivPrefectureName", Value = v });
                                            customerOrderEntity.Parameters = parameters.ToList();
                                        }
                                    },
                                    [83] = async v => customerOrderEntity.BillingAttribute.CodAmount = await ParseDecimal(v, "CodAmount", ctx),
                                    [84] = v => customerOrderEntity.DeliveryAddress.Phone1 = v.Replace(".", "", StringComparison.OrdinalIgnoreCase).Replace(" ", "", StringComparison.OrdinalIgnoreCase),
                                    [88] = async v =>
                                    {
                                        if (string.IsNullOrEmpty(v) || v.Length > 20)
                                            throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.InvalidParentOrderNumber, ctx);
                                        customerOrderEntity.OrderNumberMother = v;
                                    },
                                    [89] = async v =>
                                    {
                                        v = OrderHelper.Truncate(v, 30);
                                        Product? product = await repository.GetQuery<Product>().FirstOrDefaultAsync(p => p.CustomerId == customerId && p.BarCode == v);

                                        if (product != null)
                                        {
                                            v = product.ProductCode!;
                                        }
                                        productCode = v;
                                        OrderLineResult line = await GetOrderRetailLine(customerOrderEntity, productCode);
                                        line.Code = v;
                                    },
                                    [98] = async v =>
                                    {
                                        if (!int.TryParse(v, out int i))
                                            throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.InvalidPreparationPriority, ctx);
                                        customerOrderEntity.RunLogisticPriority = i;
                                    },
                                    [99] = async v =>
                                    {
                                        if (!DateTime.TryParse(v, CultureInfo.InvariantCulture, out DateTime d))
                                            throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.InvalidPreparationDate, ctx);
                                        customerOrderEntity.RunLogisticDate = d;
                                    }
                                };

                                if (fieldActions.TryGetValue(mappingImportRetailEntity.MappingFieldId, out Action<string>? apply))
                                {
                                    apply(value);
                                }

                            }
                            if (lockManage && (await orderService.SetOrderLockAsync(customerOrderEntity.OrderNumber, customerOrderEntity.LockCode.ToString(CultureInfo.InvariantCulture), "", ctx)).Data is true)
                            {
                                lineUpdateCount++;
                            }
                            else
                            {
                                if (string.Equals(customerOrderEntity.GaugeUnit, "GR", StringComparison.OrdinalIgnoreCase))
                                {
                                    customerOrderEntity.Gauge = customerOrderEntity.Gauge / 1000;
                                    customerOrderEntity.GaugeUnit = "KG";
                                }

                                customerOrderEntity.CustomerCode = code;

                                if (customerOrderEntity.Lines != null && customerOrderEntity.Lines.Count > 0)
                                {
                                    if (dicoOrderRetailEntities.TryGetValue(customerOrderEntity.OrderNumber, out GetOrdersResult? orderRetailEntity))
                                    {
                                        OrderLineResult? lineEntity = orderRetailEntity.Lines.FirstOrDefault(x => string.Equals(x.Code, customerOrderEntity.Lines[0].Code, StringComparison.OrdinalIgnoreCase));

                                        if (lineEntity != null)
                                            lineEntity.Quantity += customerOrderEntity.Lines[0].Quantity;
                                        else
                                        {
                                            List<OrderLineResult> lineEntities = new List<OrderLineResult>();
                                            if (dicoOrderRetailEntities[customerOrderEntity.OrderNumber].Lines != null && dicoOrderRetailEntities[customerOrderEntity.OrderNumber].Lines.Count > 0)
                                            {
                                                lineEntities.AddRange(dicoOrderRetailEntities[customerOrderEntity.OrderNumber].Lines);
                                            }
                                            lineEntities.Add(customerOrderEntity.Lines[0]);
                                            dicoOrderRetailEntities[customerOrderEntity.OrderNumber].Lines = lineEntities.ToList();
                                        }
                                    }
                                    else
                                    {
                                        dicoOrderRetailEntities.TryAdd(customerOrderEntity.OrderNumber, customerOrderEntity);
                                    }
                                }
                                dicoOrderRetailEntities.TryAdd(customerOrderEntity.OrderNumber, customerOrderEntity);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        errorMessage.AppendLine(CultureInfo.InvariantCulture, $"Line {lineReadCount}: {ex.Message}");
                    }
                    bool stockManagment = await globalCustomerService.GetParameterValueAsync(customerId, "mode_gestion_stock", ctx) == "1";

                    foreach (KeyValuePair<string, GetOrdersResult> keyValue in dicoOrderRetailEntities)
                    {
                        int action = 0;
                        string entitySerialized = quickAccessService.SerializeResult(keyValue.Value);
                        try
                        {
                            if (!await CustomerOrderExistAsync(customerId, keyValue.Value.OrderNumber, ctx))
                            {
                                lineInsertCount++;
                                await orderService.CreateCustomerOrderAsync(customerId, (CreateOrderCommand)keyValue.Value, name, true, stockManagment, ctx);
                            }
                            else
                            {
                                action = 1;
                                lineUpdateCount++;

                                UpdateOrderCommand updateCommand = keyValue.Value.Adapt<UpdateOrderCommand>();
                                await orderService.UpdateCustomerOrderAsync(customerId, updateCommand, name, true, stockManagment, recalcul, ctx);
                            }
                            await toolsService.CreateLogAsync(customerId, 0, action, keyValue.Value.OrderNumber, 0, "", entitySerialized, name);
                        }
                        catch (Exception ex)
                        {
                            errorMessage.AppendLine(CultureInfo.InvariantCulture, $"{await localizationService.GetLocalizationLabelValueAsync("Error.Import.Order", ctx)}{keyValue.Key} : {ex.Message}");
                            await toolsService.CreateLogAsync(customerId, 0, action, keyValue.Value.OrderNumber, 1, ex.Message, entitySerialized, name);
                        }
                    }
                }
                if (string.IsNullOrEmpty(errorMessage.ToString()))
                {
                    errorMessage.AppendLine(CultureInfo.InvariantCulture, $"{lineInsertCount.ToString(CultureInfo.InvariantCulture)}{await localizationService.GetLocalizationLabelValueAsync("Orders.Created.Correctly", ctx)}");
                    errorMessage.Append(CultureInfo.InvariantCulture, $"{lineUpdateCount.ToString(CultureInfo.InvariantCulture)}{await localizationService.GetLocalizationLabelValueAsync("Order.Modified.Correctly", ctx)}");
                }

                return errorMessage.ToString();
            }, ctx);
        }


        public async Task<string> ImportSupplierOrderAsync(int customerId, int mappingImportId, Stream content, string name, CancellationToken ctx)
        {
            return await repository.ExecuteInTransactionAsync(async () =>
            {
                MappingImportResult mappingImport = await toolsService.GetMappingAsync(mappingImportId, ctx);
                mappingImport.MappingImportRetailResults = await toolsService.GetMappingRetailAsync(mappingImportId, ctx);
                StreamReader streamReader = new StreamReader(content, Encoding.Default);

                int lineInsertCount = 0;
                int lineUpdateCount = 0;
                int lineReadCount = 0;

                StringBuilder errorMessage = new StringBuilder();

                int productCodeMaster = int.Parse(await globalCustomerService.GetParameterValueAsync(customerId, "product_code_master", ctx), CultureInfo.InvariantCulture);

                Dictionary<string, SupplierOrderResult> dicoSpplierOrderEntities = new Dictionary<string, SupplierOrderResult>();
                while (!streamReader.EndOfStream)
                {
                    try
                    {
                        lineReadCount++;

                        string? line = await streamReader.ReadLineAsync();
                        if (!string.IsNullOrEmpty(line))
                        {
                            SupplierOrderResult supplierOrderEntity = new SupplierOrderResult();

                            List<string> fields = new List<string>();

                            if (!string.IsNullOrEmpty(mappingImport.Separator))
                            {
                                fields = line.Split(new string[] { mappingImport.Separator }, StringSplitOptions.None).ToList();
                            }

                            foreach (MappingImportRetailResult mappingImportRetailEntity in mappingImport.MappingImportRetailResults)
                            {
                                string value = string.Empty;
                                if (!string.IsNullOrEmpty(mappingImport.Separator))
                                {
                                    value = OrderHelper.GetValuePosition(mappingImportRetailEntity, fields);
                                }
                                else
                                {
                                    value = OrderHelper.GetValueSize(mappingImportRetailEntity, line).ToUpper(CultureInfo.InvariantCulture).TrimEnd();
                                }
                                Dictionary<int, Func<string, Task>> fieldHandlers = new Dictionary<int, Func<string, Task>>
                                {
                                    [43] = v =>
                                    {
                                        supplierOrderEntity.OrderNumber = OrderHelper.Truncate(v, 20);
                                        return Task.CompletedTask;
                                    },
                                    [44] = v =>
                                    {
                                        supplierOrderEntity.SupplierName = OrderHelper.Truncate(v, 30);
                                        return Task.CompletedTask;
                                    },
                                    [45] = async v =>
                                    {
                                        v = OrderHelper.Truncate(v, 70);
                                        if (productCodeMaster == 1)
                                        {
                                            Product? prod = await repository.GetQuery<Product>().FirstOrDefaultAsync(p =>
                                                    p.CustomerId == customerId &&
                                                    p.ProductCodeSecondary == v,
                                                    ctx);
                                            if (prod != null) v = prod.ProductCode!;
                                        }
                                        OrderHelper.GetSupplierOrderLine(supplierOrderEntity).Code = v;
                                    },
                                    [46] = async v =>
                                    {
                                        if (!decimal.TryParse(v.Replace(".", ",", StringComparison.OrdinalIgnoreCase), out decimal amt))
                                        {
                                            throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.InvalidQuantityFormat, ctx);
                                        }
                                        OrderHelper.GetSupplierOrderLine(supplierOrderEntity).InitialQuantity = (int)amt;
                                    },
                                    [76] = v =>
                                    {
                                        OrderHelper.GetSupplierOrderLine(supplierOrderEntity).LotCode = OrderHelper.Truncate(v, 20);
                                        return Task.CompletedTask;
                                    },
                                    [77] = async v =>
                                    {
                                        if (!DateTime.TryParse(v, CultureInfo.InvariantCulture, out DateTime dt))
                                        {
                                            throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.InvalidBatchDateFormat, ctx);
                                        }
                                        OrderHelper.GetSupplierOrderLine(supplierOrderEntity).ExpiredDate = dt;
                                    },
                                    [87] = async v =>
                                    {
                                        v = OrderHelper.Truncate(v, 30);
                                        Product? prod = await repository.GetQuery<Product>().FirstOrDefaultAsync(p =>
                                                p.CustomerId == customerId &&
                                                p.BarCode == v,
                                                ctx);
                                        if (prod != null) v = prod.ProductCode!;
                                        OrderHelper.GetSupplierOrderLine(supplierOrderEntity).Code = v;
                                    }
                                };
                                if (fieldHandlers.TryGetValue(mappingImportRetailEntity.MappingFieldId, out Func<string, Task>? handle))
                                {
                                    await handle(value);
                                }

                                if (!dicoSpplierOrderEntities.TryGetValue(supplierOrderEntity.OrderNumber, out SupplierOrderResult? existingEntity))
                                {
                                    dicoSpplierOrderEntities[supplierOrderEntity.OrderNumber] = supplierOrderEntity;
                                }
                                else if (supplierOrderEntity.Lines?.Count > 0)
                                {
                                    List<SupplierOrderResult.LineResults> existingLines = existingEntity.Lines ?? new List<SupplierOrderResult.LineResults>();
                                    existingLines.Add(supplierOrderEntity.Lines[0]);
                                    existingEntity.Lines = existingLines;
                                }


                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        errorMessage.AppendLine(string.Format(CultureInfo.InvariantCulture, "{0} {1} : {2}", await localizationService.GetLocalizationLabelValueAsync("Line"),
                            lineReadCount, ex.Message));
                    }
                }

                foreach (KeyValuePair<string, SupplierOrderResult> keyValue in dicoSpplierOrderEntities)
                {
                    int action = 0;
                    try
                    {

                        if (await ExistSupplierOrderAsync(customerId, keyValue.Value.OrderNumber, ctx))
                        {
                            action = 1;
                            lineUpdateCount++;
                            //this method is to be implement in the SupplierArrival
                            // await UpdateSupplierOrder(customerId, keyValue.Value, name);
                        }
                        else
                        {
                            action = 0;
                            lineInsertCount++;
                            /// await CreateSupplierOrder(customerId, keyValue.Value, name);
                        }

                        await toolsService.CreateLogAsync(customerId, 2, action, keyValue.Value.OrderNumber, 0, "", keyValue.Value.ToString(), name);
                    }
                    catch (Exception ex)
                    {
                        await toolsService.CreateLogAsync(customerId, 2, action, keyValue.Value.OrderNumber, 1, ex.Message, keyValue.Value.ToString(), name);
                        errorMessage.AppendLine(string.Format(CultureInfo.InvariantCulture, "{0}{1} : {2}", await localizationService.GetLocalizationLabelValueAsync("Error.Supplier.Import", ctx),
                            keyValue.Key, ex.Message));
                    }
                }

                if (string.IsNullOrEmpty(errorMessage.ToString()))
                {
                    errorMessage.AppendLine(string.Format(CultureInfo.InvariantCulture, "{0}{1}", lineInsertCount, await localizationService.GetLocalizationLabelValueAsync("SupplierOrder.Correctly.Created", ctx)));

                    errorMessage.AppendLine(string.Format(CultureInfo.InvariantCulture, "{0}{1}", lineUpdateCount, await localizationService.GetLocalizationLabelValueAsync("SupplierOrder.Correctly.Modified", ctx)));
                }
                return errorMessage.ToString();
            }, ctx);
        }

        private async Task<bool> ExistSupplierOrderAsync(int customerId, string orderNumber, CancellationToken cancellationToken)
        {
            return await repository.GetQuery<SupplierOrder>().AnyAsync(so => so.CustomerId == customerId && so.OrderNumber == orderNumber, cancellationToken);
        }

        private async Task<int> CreateTemporaryPackAsync(TemporaryPack temporaryPack, CancellationToken cancellationToken = default)
        {
            await repository.AddAsync(temporaryPack, saveChanges: true, cancellationToken);
            return temporaryPack.TemporaryPackId;
        }
        private async Task<bool> CustomerOrderExistAsync(int customerId, string orderNumber, CancellationToken cancellationToken = default)
        {
            return await repository.GetQuery<Order>().AnyAsync(o => o.CustomerId == customerId && o.OrderNumber == orderNumber, cancellationToken);
        }

        private async Task<string> ImportProductAsync(int customerId, int mappingImportId, Stream content, string login, CancellationToken ctx)
        {
            return await repository.ExecuteInTransactionAsync(async () =>
            {
                MappingImportResult mappingImport = await toolsService.GetMappingAsync(mappingImportId, ctx);
                mappingImport.MappingImportRetailResults = await toolsService.GetMappingRetailAsync(mappingImportId, ctx);

                MappingImportRetailResult? mappingImportRetailEntityProductCode = mappingImport.MappingImportRetailResults?.Where(query => query.MappingFieldId == 32)?.FirstOrDefault();
                if (mappingImportRetailEntityProductCode == null)
                {
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ProductCodeRequired, ctx);
                }
                StreamReader streamReader = new StreamReader(content, Encoding.Default);
                int lineInsertCount = 0;
                int lineUpdateCount = 0;
                int lineReadCount = 0;
                int action = 0;
                ProductResult? productResult = new ProductResult();
                StringBuilder errorMessage = new();
                while (!streamReader.EndOfStream)
                {
                    try
                    {
                        lineReadCount++;
                        string? line = await streamReader.ReadLineAsync();
                        List<string> fields = new();
                        string productCode = string.Empty;
                        if (!string.IsNullOrEmpty(mappingImport.Separator))
                        {
                            fields = line?.Split(new string[] { mappingImport.Separator }, StringSplitOptions.None).ToList();
                            productCode = OrderHelper.GetValuePosition(mappingImportRetailEntityProductCode!, fields);
                        }
                        else
                        {
                            productCode = OrderHelper.GetValueSize(mappingImportRetailEntityProductCode!, line).TrimEnd();
                        }
                        productResult = await productService.GetProductByProductCodeAsync(productCode, customerId, ctx);

                        foreach (MappingImportRetailResult mappingImportRetailEntity in mappingImport.MappingImportRetailResults!)
                        {
                            string value = string.Empty;
                            if (!string.IsNullOrEmpty(mappingImport.Separator))
                            {
                                value = OrderHelper.GetValuePosition(mappingImportRetailEntity, fields);
                            }
                            else
                            {
                                value = OrderHelper.GetValueSize(mappingImportRetailEntity, line).TrimEnd();
                            }

                            Dictionary<int, Action<string>> fieldActions = new Dictionary<int, Action<string>>
                            {
                                [32] = v => productResult!.ProductCode = OrderHelper.Truncate(v, 70),
                                [33] = v => productResult!.BarCode = OrderHelper.Truncate(v, 30),
                                [34] = v => productResult!.ProductCodeExternal = OrderHelper.Truncate(v, 30),
                                [35] = v => productResult!.Title = OrderHelper.Truncate(v, 120),
                                [36] = v => productResult!.PictureUrl = OrderHelper.Truncate(v, 200),
                                [37] = async v => productResult!.UnitPriceTTC = await ParseDecimal(v, "UnitPrice", ctx),
                                [38] = async v => productResult!.TvaRate = await ParseDecimal(v, "TVA.RATE", ctx),
                                [39] = async v => productResult!.WeeeAmount = await ParseDecimal(v, "Eco.tax", ctx),
                                [40] = async v => productResult!.Weight = await ParseDecimal(v, "FORM.WEIGHT", ctx),
                                [41] = v =>
                                {
                                    bool haveLot = OrderHelper.ParseBoolean(v);
                                    productResult!.HaveLot = haveLot;
                                    productResult!.ProductCustomerHaveLot = haveLot;
                                },
                                [42] = v => productResult!.ProductLifeCycleCode = v,
                                [47] = async v => productResult!.AlertThreshold = (int)await ParseDecimal(v, "ALERT.THRESHOLD", ctx),
                                [48] = async v => productResult!.UnitPurchasePrice = await ParseDecimal(v, "Purchase.Price", ctx),
                                [49] = async v => productResult!.Height = await ParseDecimal(v, "HEIGHT", ctx),
                                [50] = async v => productResult!.Width = await ParseDecimal(v, "WIDTH", ctx),
                                [51] = async v => productResult!.Length = await ParseDecimal(v, "LENGTH", ctx),
                                [54] = v => productResult!.Model = OrderHelper.Truncate(v, 20),
                                [55] = v => productResult!.Size = OrderHelper.Truncate(v, 15),
                                [56] = v => productResult!.Color = OrderHelper.Truncate(v, 20),
                                [57] = v => productResult!.Family = OrderHelper.Truncate(v, 20),
                                [58] = v => productResult!.MultiPack = OrderHelper.ParseBoolean(v),
                                [59] = async v => productResult!.Reconditioning = (int)await ParseDecimal(v, "FORM.RECONDITIONING", ctx),
                                [60] = async v => productResult!.Nature = ((int)await ParseDecimal(v, "nature", ctx)).ToString(CultureInfo.InvariantCulture),
                                [61] = v => productResult!.SerialNumber = OrderHelper.ParseBoolean(v),
                                [64] = v => productResult!.SupplierName = OrderHelper.Truncate(v, 30),
                                [68] = async v => productResult!.ExpiredDay = (int)await ParseDecimal(v, "Expired.Day", ctx),
                                [69] = v => productResult!.CustomsNomenclature = OrderHelper.Truncate(v, 17),
                                [70] = v => productResult!.OriginCountry = OrderHelper.Truncate(v, 2),
                                [71] = v => productResult!.Comment = v,
                                [72] = async v => productResult!.ProductAssortmentId = (int)await ParseDecimal(v, "Range", ctx),
                                [73] = async v => productResult!.ProductBillingType = (int)await ParseDecimal(v, "Billing.Category", ctx),
                                [75] = async v => productResult!.SecurityQuantity = (int)await ParseDecimal(v, "Security.Amount", ctx),
                                [78] = async v => productResult!.CalculatedWeight = await ParseDecimal(v, "Internal.Weight", ctx)
                            };
                            if (fieldActions.TryGetValue(mappingImportRetailEntity.MappingFieldId, out Action<string>? apply))
                            {
                                apply(value);
                            }
                        }
                        productResult!.ProductCustomerHaveLot = productResult.HaveLot;
                        bool isProductExist = await repository.GetQuery<Product>().AnyAsync(p => p.CustomerId == customerId && p.ProductCode == productCode, ctx);
                        if (isProductExist)
                        {
                            action = 1;
                            lineUpdateCount++;
                            await productService.UpdateProductAsync(productResult, false, ctx);
                        }
                        else
                        {
                            action = 0;
                            lineInsertCount++;
                            await productService.CreateProductAsync(customerId, productResult, ctx);
                        }
                        string productSerializedString = quickAccessService.SerializeResult(productResult);
                        await toolsService.CreateLogAsync(customerId, 1, action, productResult.ProductCode, 0, "", productSerializedString, login);
                    }
                    catch (Exception ex)
                    {
                        string productSerializedString = quickAccessService.SerializeResult(productResult);
                        await toolsService.CreateLogAsync(customerId, 1, action, productResult.ProductCode, 1, ex.Message, productSerializedString, login);
                        errorMessage.AppendLine(string.Format(CultureInfo.InvariantCulture, "{0} {1} : {2}", await localizationService.GetLocalizationLabelValueAsync("Line", ctx),
                        lineReadCount, ex.Message));
                    }
                }
                if (!string.IsNullOrEmpty(errorMessage.ToString()))
                {
                    errorMessage.AppendLine(string.Format(CultureInfo.InvariantCulture, "{0}{1}", lineInsertCount.ToString(CultureInfo.InvariantCulture), await localizationService.GetLocalizationLabelValueAsync("Products.Created.Correctly", ctx)));

                    errorMessage.AppendLine(string.Format(
                        CultureInfo.InvariantCulture,
                        "{0}{1}",
                        lineUpdateCount.ToString(CultureInfo.InvariantCulture),
                        await localizationService.GetLocalizationLabelValueAsync("Products.Correctly.Modified", ctx)));
                }

                return errorMessage.ToString();
            }, ctx);
        }

        private async Task<OrderLineResult> GetOrderRetailLine(GetOrdersResult customerOrderEntity, string productCode)
        {
            if (string.IsNullOrEmpty(productCode))
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ProductCodeMustBeFirstField);
            }

            if (customerOrderEntity.Lines == null)
            {
                customerOrderEntity.Lines = new List<OrderLineResult>();
            }
            List<OrderLineResult> lineEntities = new List<OrderLineResult>(customerOrderEntity.Lines);

            OrderLineResult? lineEntity = customerOrderEntity.Lines.FirstOrDefault(x => string.Equals(x.Code, productCode, StringComparison.OrdinalIgnoreCase));

            if (lineEntity == null)
            {
                lineEntity = new OrderLineResult();
                lineEntity.Code = productCode;
                lineEntities.Add(lineEntity);
            }

            customerOrderEntity.Lines = lineEntities.ToList();
            return lineEntity;
        }
        public async Task<List<StandardListResult>> GetMappingFieldsAsync(string type, CancellationToken cancellationToken = default)
        {
            IOrderedQueryable<MappingField> query = repository.GetQuery<MappingField>()
               .Where(mf => mf.Type == type)
               .OrderBy(mf => mf.Name);

            List<StandardListResult> result = await query.Select(mf => new StandardListResult
            {
                Id = mf.MappingFieldId.ToString(CultureInfo.InvariantCulture),
                Label = mf.Name,
                Information = mf.Internal.ToString(CultureInfo.InvariantCulture)
            }).ToListAsync(cancellationToken);

            return result;
        }

        public async Task<MappingImport> CreateMappingImportAsync(MappingImportResult mappingRecord, int customerId, string type, CancellationToken cancellationToken)
        {
            return await repository.ExecuteInTransactionAsync(async () =>
            {
                List<StandardListResult> mappingFields = await GetMappingFieldsAsync(type, cancellationToken);
                bool isInternal = mappingRecord.MappingImportRetailResults.Any(retail =>
                    mappingFields.Any(f => int.Parse(f.Id, CultureInfo.InvariantCulture) == retail.MappingFieldId && f.Information == type));

                MappingImport mappingImport = new MappingImport
                {
                    Name = mappingRecord.Name,
                    Separator = mappingRecord.Separator,
                    Default = mappingRecord.Default,
                    CustomerId = customerId,
                    Type = int.Parse(type),
                    Internal = isInternal ? 1 : 0
                };

                await repository.AddAsync(mappingImport, cancellationToken: cancellationToken);

                List<MappingImportRetail> mappingImportRetails = mappingRecord.MappingImportRetailResults.Select(retail => new MappingImportRetail
                {
                    MappingImportId = mappingImport.MappingImportId,
                    MappingFieldId = retail.MappingFieldId,
                    FieldNumber = retail.FieldNumber,
                    DefaultValue = retail.DefaultValue,
                }).ToList();

                await repository.AddRangeAsync(mappingImportRetails, cancellationToken: cancellationToken);

                List<MappingImportCarrierResult> distinctCarriers = mappingRecord.MappingImportCarrierResults
                    .GroupBy(c => c.CarrierCode)
                    .Select(g => g.First())
                    .ToList();

                List<MappingImportCarrier> mappingImportCarriers = distinctCarriers.Select(carrier => new MappingImportCarrier
                {
                    MappingImportId = mappingImport.MappingImportId,
                    CarrierCode = carrier.CarrierCode,
                    Code = carrier.Code,
                }).ToList();

                await repository.AddRangeAsync(mappingImportCarriers, cancellationToken: cancellationToken);

                return mappingImport;
            }, cancellationToken);
        }


        public async Task AddUpdateMappingRecordsAsync(AddUpdateMappingRecordsCommand command, CancellationToken cancellationToken = default)
        {
            if (command.Name?.Trim().Length == 0)
                throw new CustomException("Name is Required", 400);

            int customerId = userContext.CustomerId;

            if (command.MappingImportId == 0)
            {
                var mappingRecord = new MappingImportResult
                {
                    Name = command.Name,
                    Separator = command.Separator,
                    Default = command.Default,
                    MappingImportRetailResults = command.MappingImportRetailResults,
                    MappingImportCarrierResults = command.MappingImportCarrierResults
                };
                await CreateMappingImportAsync(mappingRecord, customerId, command.Type, cancellationToken);
            }
            else
            {
                List<MappingImportRetail> existingRetails = await repository.GetQuery<MappingImportRetail>().AsNoTracking()
                    .Where(r => r.MappingImportId == command.MappingImportId)
                    .ToListAsync(cancellationToken);
                await repository.RemoveRangeAsync(existingRetails, cancellationToken: cancellationToken);

                List<MappingImportCarrier> existingCarriers = await repository.GetQuery<MappingImportCarrier>()
                    .Where(c => c.MappingImportId == command.MappingImportId)
                    .ToListAsync(cancellationToken);
                await repository.RemoveRangeAsync(existingCarriers, cancellationToken: cancellationToken);

                var existingMappingImport = await repository.GetByIdAsync<MappingImport>(command.MappingImportId);

                if (existingMappingImport != null)
                {
                    await repository.RemoveAsync(existingMappingImport, cancellationToken: cancellationToken);
                    var mappingRecords = new MappingImportResult
                    {
                        MappingImportId = command.MappingImportId,
                        Name = command.Name,
                        Separator = command.Separator,
                        Default = command.Default,
                        MappingImportRetailResults = command.MappingImportRetailResults,
                        MappingImportCarrierResults = command.MappingImportCarrierResults
                    };
                    await CreateMappingImportAsync(mappingRecords, customerId, command.Type, cancellationToken);
                }
                else
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.RecordNotFoundForUpdate, cancellationToken);
            }
        }

        public async Task<MappingImportResult?> GetMappingAsync(int mappingImportId, CancellationToken ctx)
        {
            if (mappingImportId == 0)
                return null;

            var mappingImport = await repository.GetQuery<MappingImport>()
                .Where(m => m.MappingImportId == mappingImportId)
                .Select(m => new
                {
                    m.MappingImportId,
                    m.Name,
                    m.Separator,
                    m.Default
                })
                .FirstOrDefaultAsync(ctx);

            if (mappingImport == null)
                return null;

            List<MappingImportRetailResult> mappingImportRetails = await (
                from mir in repository.GetQuery<MappingImportRetail>()
                join mf in repository.GetQuery<MappingField>()
                    on mir.MappingFieldId equals mf.MappingFieldId
                where mir.MappingImportId == mappingImportId
                orderby mir.FieldNumber
                select new MappingImportRetailResult
                {
                    MappingFieldId = mir.MappingFieldId,
                    FieldNumber = mir.FieldNumber.Length == 1 ? "0" + mir.FieldNumber : mir.FieldNumber,
                    Name = mf.Name,
                    DefaultValue = mir.DefaultValue ?? string.Empty,
                    Internal = mf.Internal
                })
                .ToListAsync(ctx);

            List<MappingImportCarrierResult> mappingImportCarriers = await repository.GetQuery<MappingImportCarrier>()
                .Where(c => c.MappingImportId == mappingImportId)
                .Select(c => new MappingImportCarrierResult
                {
                    CarrierCode = c.CarrierCode,
                    Code = c.Code,
                    Name = string.Empty,
                    Internal = 0
                })
                .ToListAsync(ctx);

            MappingImportResult result = new MappingImportResult
            {
                MappingImportId = mappingImport.MappingImportId,
                Name = mappingImport.Name,
                Separator = mappingImport.Separator,
                Default = mappingImport.Default,
                MappingImportRetailResults = mappingImportRetails,
                MappingImportCarrierResults = mappingImportCarriers
            };

            return result;
        }

        private async Task<decimal> ParseDecimal(string value, string fieldName, CancellationToken cancellationToken)
        {
            string localizedFieldName = await localizationService.GetLocalizationLabelValueAsync(fieldName, cancellationToken);
            if (!decimal.TryParse(value.Replace(".", ",", StringComparison.OrdinalIgnoreCase), out decimal result))
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.InvalidFieldFormat, new Dictionary<string, string> { { "[fieldName]", localizedFieldName } },
                     cancellationToken);
            return result;
        }

        private async Task<string> ImportCustomerOrderReturnAsync(int customerId, int mappingImportId, Stream content, string login, CancellationToken ctx)
        {
            return await repository.ExecuteInTransactionAsync(async () =>
            {
                MappingImportResult mappingImport = await toolsService.GetMappingAsync(mappingImportId, ctx);
                mappingImport.MappingImportRetailResults = await toolsService.GetMappingRetailAsync(mappingImportId, ctx);

                StreamReader streamReader = new StreamReader(content, Encoding.Default);
                int lineInsertCount = 0;
                int lineUpdateCount = 0;
                int lineReadCount = 0;
                StringBuilder errorMessage = new();
                int productCodeMaster = int.Parse(await globalCustomerService.GetParameterValueAsync(customerId, "product_code_master", ctx), CultureInfo.InvariantCulture);
                Dictionary<string, OrderReturnResult> dicoOrderRetailEntities = new Dictionary<string, OrderReturnResult>();

                if (!OrderHelper.RequiredFieldsIsReady(mappingImport))
                {
                    return await localizationService.GetLocalizationLabelValueAsync("ReturnNumber.ProductCode.Required", ctx);
                }
                while (!streamReader.EndOfStream)
                {
                    try
                    {
                        lineReadCount++;
                        string? line = await streamReader.ReadLineAsync();
                        if (!string.IsNullOrEmpty(line))
                        {
                            string productCode = string.Empty;
                            OrderReturnResult orderReturnResult = new OrderReturnResult();
                            orderReturnResult.CustomerId = customerId;
                            List<string> fields = new List<string>();
                            if (!string.IsNullOrEmpty(mappingImport.Separator))
                            {
                                fields = line.Split(new string[] { mappingImport.Separator }, StringSplitOptions.None).ToList();
                            }
                            foreach (MappingImportRetailResult mappingImportRetailEntity in mappingImport.MappingImportRetailResults)
                            {
                                string value = string.Empty;
                                if (!string.IsNullOrEmpty(mappingImport.Separator))
                                {
                                    value = OrderHelper.GetValuePosition(mappingImportRetailEntity, fields);
                                }
                                else
                                {
                                    value = OrderHelper.GetValueSize(mappingImportRetailEntity, line).ToUpper(CultureInfo.InvariantCulture).TrimEnd();
                                }
                                Dictionary<int, Func<string, Task>> handlers = new Dictionary<int, Func<string, Task>>
                                {
                                    [(int)ImportCustomerOrderReturnFiled.CodeProduit] = async v =>
                                    {
                                        Product? productEntity = null;
                                        if (productCodeMaster == 1)
                                        {
                                            productEntity = await repository
                                                .GetQuery<Product>()
                                                .Where(p => p.CustomerId == customerId && p.ProductCodeSecondary == v)
                                                .Select(p => new Product
                                                {
                                                    ProductCode = p.ProductCode,
                                                    CustomerId = p.CustomerId,
                                                    ProductCodeSecondary = p.ProductCodeSecondary
                                                })
                                                .FirstOrDefaultAsync(cancellationToken: ctx);

                                            if (productEntity != null)
                                                v = productEntity.ProductCode!;
                                        }

                                        productEntity = await repository
                                            .GetQuery<Product>()
                                            .Where(p => p.CustomerId == customerId && p.ProductCode == v)
                                            .FirstOrDefaultAsync(cancellationToken: ctx);

                                        if (productEntity != null)
                                        {
                                            productCode = v;
                                            OrderReturnResult.LineResult orderRetail = await GetOrderRetailLine(orderReturnResult, productCode);
                                            orderRetail.Code = v;
                                        }
                                        else
                                        {
                                            await customExceptionService
                                                .ThrowCustomExceptionAsync(ClientErrors.CustomerMissingProductCode, ctx);
                                        }
                                    },

                                    [(int)ImportCustomerOrderReturnFiled.QuantiteAnnoncee] = async v =>
                                    {
                                        if (!int.TryParse(v, out int initialQuantity))
                                            await customExceptionService
                                                .ThrowCustomExceptionAsync(ClientErrors.AnnotatedQuantityError, ctx);

                                        OrderReturnResult.LineResult obj = await GetOrderRetailLine(orderReturnResult, productCode);
                                        obj.InitialQuantity = initialQuantity;
                                    },

                                    [(int)ImportCustomerOrderReturnFiled.QuantiteReceptionnee] = async v =>
                                    {
                                        if (!int.TryParse(v, out int currentQuantity))
                                            await customExceptionService
                                                .ThrowCustomExceptionAsync(ClientErrors.QuantityReceivedError, ctx);

                                        OrderReturnResult.LineResult lineObj = await GetOrderRetailLine(orderReturnResult, productCode);
                                        lineObj.CurrentQuantity = currentQuantity;
                                    },

                                    [(int)ImportCustomerOrderReturnFiled.NumeroCommande] = v =>
                                    {
                                        orderReturnResult.OrderNumber = OrderHelper.Truncate(v, 30);
                                        return Task.CompletedTask;
                                    },

                                    [(int)ImportCustomerOrderReturnFiled.Commentaire] = v =>
                                    {
                                        orderReturnResult.Comment = OrderHelper.Truncate(v, 50);
                                        return Task.CompletedTask;
                                    },

                                    [(int)ImportCustomerOrderReturnFiled.EmailRMA] = v =>
                                    {
                                        orderReturnResult.CustomerEmail = OrderHelper.Truncate(v, 120);
                                        return Task.CompletedTask;
                                    },

                                    [(int)ImportCustomerOrderReturnFiled.NumeroRetour] = async v =>
                                    {
                                        if (string.IsNullOrEmpty(v))
                                            await customExceptionService
                                                .ThrowCustomExceptionAsync(ClientErrors.ReturnNumberRequired, ctx);

                                        orderReturnResult.ReturnNumber = OrderHelper.Truncate(v, 30);
                                    },

                                    [(int)ImportCustomerOrderReturnFiled.CodeMotive] = async v =>
                                    {
                                        if (!string.IsNullOrEmpty(v))
                                        {
                                            string truncated = OrderHelper.Truncate(v, 3);
                                            OrderReturnMotive? motiveReturn = await repository
                                                .GetQuery<OrderReturnMotive>()
                                                .Where(m => m.Code == truncated)
                                                .FirstOrDefaultAsync(cancellationToken: ctx);

                                            if (motiveReturn?.OrderReturnMotiveId > 0)
                                                orderReturnResult.MotiveCode = truncated;
                                            else
                                                await customExceptionService
                                                    .ThrowCustomExceptionAsync(ClientErrors.UnknownReasonCode, ctx);
                                        }
                                    }
                                };
                                if (handlers.TryGetValue(mappingImportRetailEntity.MappingFieldId, out Func<string, Task>? handle))
                                {
                                    await handle(value);
                                }
                            }
                            if (!dicoOrderRetailEntities.TryGetValue(orderReturnResult.OrderNumber, out OrderReturnResult? existingEntity))
                            {
                                dicoOrderRetailEntities[orderReturnResult.OrderNumber] = orderReturnResult;
                            }
                            else if (orderReturnResult.Lines?.Count > 0)
                            {
                                List<OrderReturnResult.LineResult> existingLines = existingEntity.Lines ?? new List<OrderReturnResult.LineResult>();
                                existingLines.Add(orderReturnResult.Lines[0]);
                                existingEntity.Lines = existingLines;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        errorMessage.AppendLine(string.Format(CultureInfo.InvariantCulture, "{0} {1} : {2}", await localizationService.GetLocalizationLabelValueAsync("Line"),
                            lineReadCount, ex.Message));
                        break;
                    }
                }
                foreach (KeyValuePair<string, OrderReturnResult> keyValue in dicoOrderRetailEntities)
                {
                    int action = 0;
                    string entitySerialized = quickAccessService.SerializeResult(keyValue.Value);
                    try
                    {
                        if (!await CustomerOrderReturnExistsAsync(customerId, keyValue.Value.OrderNumber, ctx))
                        {
                            action = 0;
                            lineInsertCount++;
                            await returnService.CreateCustomerReturnAsync(keyValue.Value, customerId, login, ctx);
                        }
                        else
                        {
                            action = 1;
                            lineUpdateCount++;
                            //remaining to implement
                            //UpdateCustomerReturn(customerId, keyValue.Value, login);
                        }

                        await toolsService.CreateLogAsync(customerId, 0, action, keyValue.Value.OrderNumber, 0, "", entitySerialized, login);
                    }
                    catch (Exception ex)
                    {
                        errorMessage.AppendLine(string.Format(CultureInfo.InvariantCulture, "{0} {1} : {2}", await localizationService.GetLocalizationLabelValueAsync("Error.Import.Return.Order", ctx),
                            keyValue.Key.ToString(CultureInfo.InvariantCulture), ex.Message));
                        await toolsService.CreateLogAsync(customerId, 0, action, keyValue.Value.OrderNumber, 1, ex.Message, entitySerialized, login);
                    }
                }
                if (string.IsNullOrEmpty(errorMessage.ToString()))
                {
                    errorMessage.AppendLine(string.Format(CultureInfo.InvariantCulture, "{0}{1}", lineInsertCount.ToString(CultureInfo.InvariantCulture),
                                await localizationService.GetLocalizationLabelValueAsync("Return.Correctly.Created", ctx)));

                    errorMessage.AppendLine(string.Format(CultureInfo.InvariantCulture, "{0}{1}", lineUpdateCount.ToString(CultureInfo.InvariantCulture),
                        await localizationService.GetLocalizationLabelValueAsync("Return.Correctly.Modified", ctx)));
                }
                return errorMessage.ToString();
            }, ctx);
        }

        private async Task<bool> CustomerOrderReturnExistsAsync(int customerId, string orderNumber, CancellationToken cancellationToken)
        {
            return await repository.GetQuery<OrderReturn>().AnyAsync(x => x.CustomerId == customerId && x.OrderNumber == orderNumber, cancellationToken);
        }

        private async Task<OrderReturnResult.LineResult> GetOrderRetailLine(OrderReturnResult orderReturnResult, string productCode)
        {
            if (string.IsNullOrEmpty(productCode))
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ProductCodeFirstField);

            if (orderReturnResult.Lines == null)
                orderReturnResult.Lines = new List<OrderReturnResult.LineResult>();

            List<OrderReturnResult.LineResult> lineEntities = new List<OrderReturnResult.LineResult>(orderReturnResult.Lines);
            OrderReturnResult.LineResult? lineEntity = orderReturnResult.Lines.FirstOrDefault(x => string.Equals(x.Code, productCode, StringComparison.OrdinalIgnoreCase));

            if (lineEntity == null)
            {
                lineEntity = new OrderReturnResult.LineResult();
                lineEntity.Code = productCode;
                lineEntities.Add(lineEntity);
            }
            orderReturnResult.Lines = lineEntities.ToList();
            return lineEntity;
        }
    }
}
