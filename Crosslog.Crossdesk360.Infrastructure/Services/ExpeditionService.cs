using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.OrderServices;
using Crosslog.Crossdesk360.Application.Features.ControlePesee.HandleBoxNumberChange;
using Crosslog.Crossdesk360.Application.Features.Order.CreateOrder;
using Crosslog.Crossdesk360.Application.Features.Order.GenerateReturnLabel;
using Crosslog.Crossdesk360.Application.Features.Order.GetByOrderNumber;
using Crosslog.Crossdesk360.Application.Features.Order.GetOrderLines;
using Crosslog.Crossdesk360.Application.Features.Order.GetOrders;
using Crosslog.Crossdesk360.Application.Features.Order.GetPacks;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.Results;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Models;
using Crosslog.Crossdesk360.Domain.RequestModels;
using Crosslog.Crossdesk360.Domain.Results;
using Crosslog.Crossdesk360.Domain.Shared;
using Crosslog.Crossdesk360.Domain.SqlQueries;
using Crosslog.Crossdesk360.Infrastructure.Utilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;
using Newtonsoft.Json;
using System.Globalization;
using System.Text.RegularExpressions;
using static Crosslog.Crossdesk360.Application.Features.Order.GetOrders.GetOrdersResult;
using static Crosslog.Crossdesk360.Application.Features.Stockage.Retour.Results.ProductEntity;
using static Crosslog.Crossdesk360.Domain.Shared.AppConsts;

namespace Crosslog.Crossdesk360.Infrastructure.Services
{
    public class ExpeditionService(IGlobalCustomerRepository repository,
        IQuickAccessService quickAccessService,
        IOrderSharedService orderSharedService,
        IReturnService returnService,
        IToolsService toolsService,
        IGlobalCustomerService globalCustomerService,
        ICustomerParameterService customerParameterService,
        IConfiguration configuration,
        ICustomExceptionService customExceptionService) : IExpeditionService
    {
        public async Task<Result> GenerateReturnParcelFileAsync(int customerId, string orderNumber, string shipmentUsername, string shipmentPassword, string carrierServiceCode, bool allowMultipleReturns, bool userInterface, CancellationToken cancellationToken = default)
        {
            GetOrdersResult? customerOrder = await orderSharedService.GetOrderRetailAsync(new GetByOrderNumberQuery { OrderNumber = orderNumber }, cancellationToken);
            if (customerOrder == null)
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.CustomerOrderNotFound, cancellationToken);

            Order? order = await returnService.GetOrderForReturnByOrderReferenceAsync(customerId, orderNumber, cancellationToken);
            if (order == null)
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.OrderNotFound, cancellationToken);

            customerOrder.Lines = await orderSharedService.GetOrderLinesAsync(new GetOrderLinesQuery { OrderNumber = order.OrderNumber }, cancellationToken);
            List<GetPacksResult>? getPacksData = (await orderSharedService.GetPacksAsync(new GetPacksQuery { OrderNumber = order.OrderNumber }, cancellationToken)).Data as List<GetPacksResult>;

            customerOrder.Packs = getPacksData!.Select(p => new PackResult
            {
                PackNumber = p.PackNumber,
                TrackingNumber = p.TrackingNumber,
                State = p.State,
                Poids = p.Poids,
                PackAmount = p.PackAmount,
                MasterPackId = p.MasterPackId ?? 0,
                TruckId = p.TruckId ?? 0,
            }).ToList();

            Result parcelBusinessResult = await CreatePackReturnAsync(customerId, orderNumber, shipmentUsername, shipmentPassword, carrierServiceCode, "PDF", allowMultipleReturns, userInterface, null, customerOrder, order, cancellationToken);
            if (parcelBusinessResult.IsFailure)
            {
                return parcelBusinessResult;
            }
            string fileName = ToolsHelper.GetTemporaryPath(configuration) + "EtiquetteRetour_" + orderNumber + ".pdf";
            File.WriteAllBytes(fileName, (parcelBusinessResult.Data as ParcelBusinessResult).DocumentContent);
            GenerateReturnParcelFileResult generateReturnParcelFileResult = new GenerateReturnParcelFileResult
            {
                FileName = "EtiquetteRetour_" + orderNumber + ".pdf",
                Packs = customerOrder.Packs
            };
            return Result.Success(generateReturnParcelFileResult);
        }

        private async Task<Result> CreatePackReturnAsync(int customerId, string orderReference, string shipmentUsername, string shipmentPassword, string carrierServiceCode, string parcelFormat, bool allowMultipleReturns, bool userInterface, string? carrierCode, GetOrdersResult? customerOrder, Order order, CancellationToken cancellationToken = default)
        {
            OrderNature? orderNature = await repository.GetQuery<OrderNature>()
                .FirstOrDefaultAsync(x => x.CustomerId == customerId && x.Code == order.OrderNature.ToString(), cancellationToken);

            int brand = await repository.GetQuery<Brand>()
                .Where(x => x.CustomerId == customerId && x.Code == order.BrandCode).Select(x => x.BrandId).FirstOrDefaultAsync(cancellationToken);

            if (!allowMultipleReturns)
            {
                PackReturn? packReturn = await repository.GetQuery<PackReturn>()
                    .FirstOrDefaultAsync(x => x.CustomerId == customerId && x.OrderNumber == order.OrderNumber, cancellationToken);

                if (packReturn != null && !string.IsNullOrEmpty(packReturn.ParcelId))
                {
                    Result documentResult = await quickAccessService.WsDocumentGetByIdAsync(Guid.Parse(packReturn.ParcelId), customerId, cancellationToken);
                    if (documentResult.IsFailure)
                    {
                        return documentResult;
                    }
                    ParcelBusinessResult activeParcelBusinessResult = new ParcelBusinessResult();
                    activeParcelBusinessResult.PackNumber = packReturn.PackNumber ?? string.Empty;
                    activeParcelBusinessResult.TrackingNumber = packReturn.TrackingNumber ?? string.Empty;
                    List<PackResult> returnPacks = await GetReturnPacksAsync(customerId, orderReference, cancellationToken);
                    foreach (PackResult returnPack in returnPacks)
                    {
                        if (returnPack.TrackingUrl.Contains(AppConsts.ExpeditionConst.Paack))
                        {
                            activeParcelBusinessResult.TrackingUrl = string.Format(returnPack.TrackingUrl, string.Concat(customerOrder.BrandCode, "-", orderReference), customerOrder.DeliveryAddress.ZipCode);
                        }
                        else if (returnPack.TrackingUrl.Contains(AppConsts.ExpeditionConst.Two))
                        {
                            activeParcelBusinessResult.TrackingUrl = string.Format(returnPack.TrackingUrl, "130", AppConsts.ExpeditionConst.LA74SE91C1, orderReference);
                        }
                        else if (returnPack.TrackingUrl.Contains(AppConsts.ExpeditionConst.One))
                        {
                            activeParcelBusinessResult.TrackingUrl = string.Format(returnPack.TrackingUrl, returnPack.TrackingNumber, customerOrder.DeliveryAddress.ZipCode);
                        }
                        else
                        {
                            activeParcelBusinessResult.TrackingUrl = string.Format(returnPack.TrackingUrl, returnPack.TrackingNumber);
                        }
                    }
                    activeParcelBusinessResult.DocumentContent = ((DocumentResult)documentResult.Data!).Content;

                    return Result.Success(activeParcelBusinessResult);
                }
            }
            HashSet<string> invalidStateCodes = new HashSet<string> { "10", "116", "101", "95" };

            if (invalidStateCodes.Contains(order.StateCode))
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(
                    ClientErrors.OrderStatusNotAllowedForReturnLabel,
                    cancellationToken
                );
            }

            FinalCustomerResult? finalCustomerResult = await GetFinalCustomerAsync(customerId, order.OrderNumber, cancellationToken);

            string carrierReturnCode = string.Empty;
            if (String.IsNullOrEmpty(carrierServiceCode))
                carrierReturnCode = await globalCustomerService.GetParameterValueAsync(customerId, AppConsts.ExpeditionConst.CARRIER_RETURN_CODE, cancellationToken, order.OrderNature.ToString());
            else
                carrierReturnCode = carrierServiceCode;

            int phoneFlag = string.IsNullOrEmpty(finalCustomerResult?.MobileNumber) ? 0 : 1;


            if (await customerParameterService.UseTransportPLANV2Async(customerId, cancellationToken))
            {
                await ManageFillProductsAsync(customerId, userInterface, customerOrder);

                TransportPlanEvaluatedResult transportPlanEvaluatedEntity;
                //Build
                transportPlanEvaluatedEntity = BuildReturnTransportPlanEvaluatedResult(finalCustomerResult, customerOrder, userInterface);
                //Evaluate
                await EvaluateTransportPlanAsync(transportPlanEvaluatedEntity);
                //Actions
                carrierReturnCode = transportPlanEvaluatedEntity.CrosslogCarrierServiceCode;

            }
            else
            {
                if (userInterface)
                {
                    ValidateCarrierCodeRequest validateRequest = new ValidateCarrierCodeRequest
                    {
                        CustomerId = customerId,
                        CarrierCode = carrierReturnCode,
                        CountryCode = finalCustomerResult!.CountryCode,
                        ProductsWeight = order.Gauge!.Value,
                        ProductsAmount = order.TotalItems,
                        ZipCode = finalCustomerResult.PostalCode,
                        PhoneFlag = phoneFlag,
                        ProductNatureId = 0,
                        OrderNatureId = orderNature!.OrderNatureId,
                        BrandId = brand
                    };
                    if (!await orderSharedService.ValidateCarrierCodeAsync(validateRequest, cancellationToken))
                    {
                        throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ReturnServiceNotConfigured, cancellationToken);
                    }
                }
                else
                {
                    if (carrierCode != null)
                    {
                        carrierReturnCode = await GetForcedCarrierCodeAsync(customerId, carrierReturnCode, finalCustomerResult!.CountryCode, 0, 0, finalCustomerResult.PostalCode, 0, 0, orderNature!.OrderNatureId, brand, carrierCode, cancellationToken);
                    }
                    else
                    {
                        carrierReturnCode = await orderSharedService.GetCarrierCodeAsync(customerId, carrierReturnCode, finalCustomerResult!.CountryCode, 0, 0, finalCustomerResult.PostalCode, 0, 0, orderNature!.OrderNatureId, brand, cancellationToken);
                    }
                }
            }

            if (string.IsNullOrEmpty(carrierReturnCode))
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.NoReturnServiceConfigured, cancellationToken);

            XLCarrierFinalCustomerBusinessResult xlCarrierFinalCustomerBusinessResult = new XLCarrierFinalCustomerBusinessResult()
            {
                AccessCode = finalCustomerResult!.AccessCode,
                Address1 = finalCustomerResult.Address1,
                Address2 = finalCustomerResult.Address2,
                Address3 = finalCustomerResult.Address3,
                City = finalCustomerResult.City,
                CustomerCode = finalCustomerResult.Code,
                Comment = finalCustomerResult.Comment,
                CompanyName = finalCustomerResult.CompanyName,
                CountryCode = finalCustomerResult.CountryCode,
                Email = finalCustomerResult.Email,
                FirstName = finalCustomerResult.FirstName,
                LastName = finalCustomerResult.LastName,
                MobileNumber = finalCustomerResult.MobileNumber,
                PhoneNumber = finalCustomerResult.PhoneNumber,
                PostalCode = finalCustomerResult.PostalCode,
                State = finalCustomerResult.State
            };

            XLCarrierCustomerOrderBusinessResult xlCarrierCustomerOrderBusinessResult = new XLCarrierCustomerOrderBusinessResult()
            {
                BillingTypeCode = order.ShippingBillTypeCode ?? string.Empty,
                CustomerBillNumber = order.CustomerBillNumber?.ToString(CultureInfo.InvariantCulture),
                Brand = order.BrandCode ?? string.Empty,
                Currency = order.Currency ?? string.Empty,
                DiscountAmountExcludingTax = order.DiscountHT,
                DiscountTaxRate = order.DiscountTaxRate,
                FinalCustomer = xlCarrierFinalCustomerBusinessResult,
                FreightAmountExcludingTax = order.ShipmentPriceHT,
                FreightTaxRate = order.ShipmentPriceTaxRate,
                Language = order.Language ?? string.Empty,
                OrderNumber = order.OrderNumber,
                TotalAmountExcludingTax = order.TotalOrderHT,
                PackCount = 1,
                OrderNumberMother = order.OrderNumberMother
            };
            Carrier? carrier = await repository.GetQuery<Carrier>().FirstOrDefaultAsync(x => x.CarrierCode == carrierReturnCode, cancellationToken: cancellationToken);

            XLCarrierShippingServiceBusinessResult xlCarrierShippingServiceBusinessResult = new XLCarrierShippingServiceBusinessResult()
            {
                CarrierId = Guid.Parse(carrier!.CarrierPlateformId),
                CarrierServiceCode = carrierReturnCode,
                CarrierServiceId = Guid.Parse(carrier.CarrierServiceId)
            };

            List<OrderParameter> orderParameters = await repository.GetQuery<OrderParameter>()
                .Where(p => p.CustomerId == customerId && p.OrderNumber == order.OrderNumber)
                .ToListAsync(cancellationToken: cancellationToken);

            List<XLParameterBusinessResult> xlParameterBusinessEntities = orderParameters
                .Select(p => new XLParameterBusinessResult
                {
                    ParameterName = p.ParameterName!,
                    ParameterValue = p.ParameterValue!
                })
                .ToList();

            xlCarrierCustomerOrderBusinessResult.Parameters = xlParameterBusinessEntities;
            int packReturnId = await CreatePackReturnDbAsync(customerId, order.OrderNumber, carrierReturnCode, cancellationToken);
            XLCarrierPackBusinessResult xLCarrierPackBusinessResult = null;
            Result parcelBusinessResult = await quickAccessService.WsShipmentCreateReturnAsync(xlCarrierCustomerOrderBusinessResult, xlCarrierShippingServiceBusinessResult, parcelFormat, xLCarrierPackBusinessResult, customerId, cancellationToken);
            if (parcelBusinessResult.IsSuccess && parcelBusinessResult.Data != null)
            {
                ParcelBusinessResult parcelBusiness = parcelBusinessResult.Data as ParcelBusinessResult;
                await UpdatePackReturnAsync(packReturnId, parcelBusiness!.PackNumber, parcelBusiness.TrackingNumber, parcelBusiness.DocumentId.ToString(), cancellationToken);
            }
            return Result.Success();
        }

        private static TransportPlanEvaluatedResult BuildReturnTransportPlanEvaluatedResult(FinalCustomerResult? finalCustomerResult, GetOrdersResult? customerOrder, bool userInterface)
        {
            TransportPlanEvaluatedResult transportPlan = new TransportPlanEvaluatedResult
            {
                IsManualOrder = userInterface,
                CustomerId = customerOrder!.CustomerId,
                CmsCarrierServiceCode = customerOrder.CarrierCode,
                BrandCode = customerOrder.BrandCode,
                LanguageCode = customerOrder.Language,
                City = finalCustomerResult!.City,
                Zipcode = finalCustomerResult.PostalCode,
                CountryCode = finalCustomerResult.CountryCode,
                HavePhone = !string.IsNullOrEmpty(finalCustomerResult.PhoneNumber),
                HaveMail = !string.IsNullOrEmpty(finalCustomerResult.Email),
                HaveCompany = !string.IsNullOrEmpty(finalCustomerResult.CompanyName),
                Incoterm = customerOrder.BillingAttribute.DdpFlag,
                PackDeveloppedMax = 0,
                PackHeightMax = 0,
                PackLengthMax = 0,
                PackWidthMax = 0,
                PackWeightMax = 0,
                PackVolumeMax = 0,
                CurrentDayOfWeek = DateTime.Now.DayOfWeek.ToString()
            };

            if (transportPlan.IsManualOrder)
            {
                transportPlan.Weight = customerOrder.Gauge;
                transportPlan.Price = customerOrder.BillingAttribute.TotalItems;
            }

            List<ProductResult> products = customerOrder.Products;

            transportPlan.OrderLinesCount = customerOrder.Lines.Count;
            transportPlan.OrderNatureCode = customerOrder.Nature;
            transportPlan.ProductsCount = products.Count;
            transportPlan.ProductCodes = products.Select(x => x.ProductCode).ToList();
            transportPlan.ProductNatureCodes = products.Where(x => !string.IsNullOrEmpty(x.Nature)).Select(x => x.Nature).ToList();
            transportPlan.ProductFamilyCodes = products.Where(x => !string.IsNullOrEmpty(x.Family)).Select(x => x.Family).ToList();
            transportPlan.ProductSizes = products.Where(x => !string.IsNullOrEmpty(x.Size)).Select(x => x.Size).ToList();
            transportPlan.ProductCategoryCodes = products.Where(x => !string.IsNullOrEmpty(x.ProductTypeCategory)).Select(x => x.ProductTypeCategory).ToList();
            transportPlan.PackCount = customerOrder.Packs.Count;

            return transportPlan;
        }

        private async Task UpdatePackReturnAsync(int packReturnId, string packNumber, string trackingNumber, string parcelId, CancellationToken cancellationToken = default)
        {
            PackReturn? packReturn = await repository.GetQuery<PackReturn>().FirstOrDefaultAsync(p => p.PackReturnId == packReturnId, cancellationToken: cancellationToken);

            if (packReturn != null)
            {
                packReturn.PackNumber = packNumber;
                packReturn.TrackingNumber = trackingNumber;
                packReturn.ParcelId = parcelId;

                await repository.UpdateAsync(packReturn, cancellationToken: cancellationToken);
            }
        }

        private async Task<int> CreatePackReturnDbAsync(int customerId, string orderNumber, string carrierReturnCode, CancellationToken cancellationToken = default)
        {
            PackReturn packReturn = new PackReturn
            {
                CustomerId = customerId,
                OrderNumber = orderNumber,
                CarrierCode = carrierReturnCode,
                CreatedDate = DateTime.UtcNow
            };

            await repository.AddAsync(packReturn, true, cancellationToken);
            return packReturn.PackReturnId;
        }

        private async Task<string> GetForcedCarrierCodeAsync(int customerId, string carrierServiceCode, string countryCode, decimal productsWeight, decimal productsAmount, string zipCode, int phoneFlag, int productNatureId, int orderNatureId, int brandId, string carrierCode, CancellationToken cancellationToken = default)
        {
            string? result = await repository
               .GetSqlQuery<string>(OrderQueries.SQL_CARRIER_CODE_GET_FORCED,
                    new MySqlParameter("CustomerId", customerId),
                    new MySqlParameter("Code", carrierServiceCode),
                    new MySqlParameter("CountryCode", countryCode),
                    new MySqlParameter("ProductsWeight", productsWeight),
                    new MySqlParameter("ProductsAmount", productsAmount),
                    new MySqlParameter("ZipCode", zipCode),
                    new MySqlParameter("PhoneFlag", phoneFlag),
                    new MySqlParameter("ProductNatureId", productNatureId),
                    new MySqlParameter("OrderNatureId", orderNatureId),
                    new MySqlParameter("BrandId", brandId),
                    new MySqlParameter("CarrierCode", carrierCode))
                .FirstOrDefaultAsync(cancellationToken);

            return result ?? string.Empty;
        }

        public async Task<List<PackResult>> GetReturnPacksAsync(int customerId, string orderNumber, CancellationToken cancellationToken = default)
        {
            List<PackResult> packReturns = await repository.GetQuery<PackReturn>()
                .Where(pr => pr.CustomerId == customerId && pr.OrderNumber == orderNumber)
                .Join(
                    repository.GetQuery<Carrier>(),
                    pr => pr.CarrierCode,
                    c => c.CarrierCode,
                    (pr, c) => new PackResult
                    {
                        PackNumber = pr.PackNumber ?? string.Empty,
                        TrackingNumber = pr.TrackingNumber ?? string.Empty,
                        TrackingUrl = c.TrackingUrl ?? string.Empty,
                        CarrierName = c.Name,
                        ReturnUsageDate = pr.UsageDate,
                        ReturnDeliveryDate = pr.DeliveryDate,
                        ReturnCreatedDate = pr.CreatedDate,
                        ParcelId = Guid.Parse(pr.ParcelId ?? string.Empty),
                        PackId = pr.PackReturnId
                    }
                ).ToListAsync(cancellationToken: cancellationToken);

            return packReturns;
        }

        private async Task<FinalCustomerResult?> GetFinalCustomerAsync(int customerId, string orderNumber, CancellationToken cancellationToken = default)
        {
            DeliveryAddress? deliveryAddress = await repository
                .GetQuery<DeliveryAddress>()
                .Where(x => x.CustomerId == customerId && x.OrderNumber == orderNumber)
                .FirstOrDefaultAsync(cancellationToken: cancellationToken);

            if (deliveryAddress == null)
                return null;

            return new FinalCustomerResult
            {
                AccessCode = deliveryAddress.DoorEntryCode ?? string.Empty,
                Address1 = deliveryAddress.Address1 ?? string.Empty,
                Address2 = deliveryAddress.Address2 ?? string.Empty,
                Address3 = deliveryAddress.Address3 ?? string.Empty,
                City = deliveryAddress.City ?? string.Empty,
                Code = deliveryAddress.CustomerNumber,
                Comment = deliveryAddress.Comments,
                CompanyName = deliveryAddress.CorporateName ?? string.Empty,
                CountryCode = deliveryAddress.Country ?? string.Empty,
                Email = deliveryAddress.Email ?? string.Empty,
                FirstName = deliveryAddress.FirstName ?? string.Empty,
                LastName = deliveryAddress.LastName ?? string.Empty,
                MobileNumber = deliveryAddress.MobilePhone ?? string.Empty,
                PhoneNumber = deliveryAddress.Phone1 ?? string.Empty,
                PostalCode = deliveryAddress.ZipCode ?? string.Empty,
                State = deliveryAddress.Province ?? string.Empty,
                PickupPointNumber = deliveryAddress.PickupPointNumber ?? string.Empty
            };
        }

        private async Task ManageFillProductsAsync(int customerId, bool fillProductsProperty, GetOrdersResult customerOrder)
        {
            if (fillProductsProperty)
            {
                customerOrder.Products ??= new List<ProductResult>();

                foreach (OrderLineResult line in customerOrder.Lines)
                {
                    ProductResult productEntity = await toolsService.GetProductInformationAsync(customerId, line.Code);
                    if (productEntity != null)
                        customerOrder.Products.Add(productEntity);
                }

            }
        }

        public async Task<TransportPlanEvaluatedResult> EvaluateTransportPlanAsync(TransportPlanEvaluatedResult transportPlanEvaluatedResult)
        {
            List<TransportplanRuleResult> transportPlanRules = new List<TransportplanRuleResult>();
            List<CustomerTransportPlanRule> customerTransportPlanRules = await repository.GetQuery<CustomerTransportPlanRule>().Where(x => x.CustomerId == transportPlanEvaluatedResult.CustomerId).ToListAsync();

            foreach (CustomerTransportPlanRule customertransportplanrule in customerTransportPlanRules)
            {
                TransportplanRuleResult transportPlanRule;
                transportPlanRule = JsonConvert.DeserializeObject<TransportplanRuleResult>(customertransportplanrule.Content);
                transportPlanRule!.CustomerId = customertransportplanrule.CustomerId;
                transportPlanRule.CustomerTransportPlanRuleId = customertransportplanrule.CustomerTransportPlanRuleId;
                transportPlanRules.Add(transportPlanRule);
            }
            return await EvaluateTransportPlan(transportPlanEvaluatedResult, transportPlanRules);
        }

        private async Task<TransportPlanEvaluatedResult> EvaluateTransportPlan(TransportPlanEvaluatedResult transportPlanEvaluatedResult, List<TransportplanRuleResult> rules)
        {
            foreach (TransportplanRuleResult rule in rules)
            {
                bool ruleApplies = true;

                foreach (TransportplanStructuredCondition condition in rule.StructuredConditions)
                {
                    bool result = await EvaluateCondition(transportPlanEvaluatedResult, condition);
                    if (!result)
                    {
                        ruleApplies = false;
                        break;
                    }
                }

                if (ruleApplies)
                {
                    await ExecuteActions(transportPlanEvaluatedResult, rule.Actions);
                }
            }
            return transportPlanEvaluatedResult;
        }

        private async Task<bool> EvaluateCondition(TransportPlanEvaluatedResult transportPlanEvaluatedResult, TransportplanStructuredCondition condition)
        {
            System.Reflection.PropertyInfo? property = typeof(TransportPlanEvaluatedResult).GetProperty(condition.PropertyName);

            if (property == null)
            {
                Dictionary<string, string> errorParams = new Dictionary<string, string>
                {
                    { "[propertyName]", condition.PropertyName }
                };
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.PropertyNotFoundOnType, errorParams);
            }

            var propertyValue = property.GetValue(transportPlanEvaluatedResult);
            var conditionValue = condition.Value;

            if (property.PropertyType == typeof(bool) && (conditionValue is int || conditionValue is bool))
            {
                return await EvaluateBooleanCondition((bool)propertyValue, Convert.ToBoolean(conditionValue), condition.Operator);
            }

            if (propertyValue is IConvertible && conditionValue is IConvertible)
            {
                Type propertyType = property.PropertyType;
                if (propertyType == typeof(decimal) || propertyType == typeof(double) || propertyType == typeof(float) || propertyType == typeof(int))
                {
                    decimal aDecimal = Convert.ToDecimal(propertyValue);
                    decimal bDecimal = Convert.ToDecimal(conditionValue);
                    return await EvaluateNumericCondition(aDecimal, bDecimal, condition.Operator);
                }
            }

            if (condition.Operator == "IN")
            {
                return EvaluateInCondition(propertyValue, conditionValue.ToString());
            }

            if (propertyValue is Array propertyArray && conditionValue is string conditionStringForArray)
            {
                return await EvaluateArrayCondition(propertyArray, conditionStringForArray, condition.Operator);
            }

            if (propertyValue is string propertyString && conditionValue is string conditionString)
            {
                return await EvaluateStringCondition(propertyString, conditionString, condition.Operator);
            }

            throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.UnsupportedPropertyOrConditionType);

        }

        private async Task<bool> EvaluateBooleanCondition(bool a, bool b, string op)
        {
            return op switch
            {
                "==" => a == b,
                "!=" => a != b,
                _ => throw await customExceptionService.ThrowCustomExceptionAsync(
                        ClientErrors.UnsupportedStringComparisonOperator,
                        new Dictionary<string, string> { ["[operator]"] = op })
            };
        }


        private async Task<bool> EvaluateNumericCondition(decimal a, decimal b, string op)
        {
            return op switch
            {
                ">" => a > b,
                ">=" => a >= b,
                "<" => a < b,
                "<=" => a <= b,
                "==" => a == b,
                "!=" => a != b,
                _ => throw await customExceptionService.ThrowCustomExceptionAsync(
                        ClientErrors.UnsupportedStringComparisonOperator,
                        new Dictionary<string, string> { ["[operator]"] = op })
            };
        }

        private async Task<bool> EvaluateArrayCondition(Array propertyArray, string conditionString, string op)
        {
            string[] conditionValues = conditionString.Split(',');

            switch (op)
            {
                case AppConsts.ExpeditionConst.CONTAINS_ALT:
                    return conditionValues.Any(val => propertyArray.Cast<string>().Contains(val));
                case AppConsts.ExpeditionConst.CONTAINS_STR:
                    return conditionValues.All(val => propertyArray.Cast<string>().Contains(val));
                case AppConsts.ExpeditionConst.CONTAINS_NOT:
                    return conditionValues.All(val => !propertyArray.Cast<string>().Contains(val));
                default:
                    {
                        Dictionary<string, string> errorParams = new Dictionary<string, string>
                    {
                        { "[operator]", op }
                    };
                        throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.UnsupportedStringComparisonOperator, errorParams);
                    }
            }
        }

        private async Task<bool> EvaluateStringCondition(string a, string b, string op)
        {
            a ??= string.Empty;
            b ??= string.Empty;

            return op switch
            {
                "==" => a == b,
                "!=" => a != b,
                "Contains" => a.Contains(b, StringComparison.OrdinalIgnoreCase),
                _ => throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.UnsupportedStringComparisonOperator,
                         new Dictionary<string, string> { ["[operator]"] = op })
            };
        }


        private static bool EvaluateInCondition(object propertyValue, string conditionValue)
        {
            string[] patterns = conditionValue.Split('*');
            Regex regex = new Regex(@"(\[(\d+),(\d+)\])|(\{([\dA-Z,]+)\})");

            foreach (string pattern in patterns)
            {
                MatchCollection matches = regex.Matches(pattern.Trim());

                foreach (Match match in matches)
                {
                    if (match.Groups[1].Success)
                    {
                        // Range match
                        decimal rangeStart = Convert.ToDecimal(match.Groups[2].Value);
                        decimal rangeEnd = Convert.ToDecimal(match.Groups[3].Value);
                        decimal propertyDecimal = Convert.ToDecimal(propertyValue);

                        if (propertyDecimal >= rangeStart && propertyDecimal <= rangeEnd)
                        {
                            return true;
                        }
                    }
                    else if (match.Groups[4].Success)
                    {
                        // Set match
                        string[] setValues = match.Groups[5].Value.Split(',');

                        if (setValues.Contains(propertyValue.ToString()))
                        {
                            return true;
                        }
                    }
                }
            }

            return false;
        }

        private async Task ExecuteActions(TransportPlanEvaluatedResult transportPlanEvaluatedResult, List<TransportplanAction> actions)
        {
            foreach (TransportplanAction action in actions)
            {
                System.Reflection.PropertyInfo? property = typeof(TransportPlanEvaluatedResult).GetProperty(action.Field);

                if (property == null)
                {
                    Dictionary<string, string> errorParams = new Dictionary<string, string>
                    {
                        { "[field]", action.Field }
                    };

                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.TransportPlanInvalidProperty, errorParams);
                }

                var convertedValue = Convert.ChangeType(action.Value, property.PropertyType);
                property.SetValue(transportPlanEvaluatedResult, convertedValue);
            }
        }

        public async Task DeleteTemporaryPackAsync(int customerId, string orderNumber, CancellationToken ctx)
        {
            List<TemporaryPack> tempPacks = await repository
                .GetQuery<TemporaryPack>()
                .Where(x => x.CustomerId == customerId && x.OrderNumber == orderNumber)
                .ToListAsync(ctx);

            if (tempPacks.Count != 0)
            {
                await repository.RemoveRangeAsync(tempPacks, cancellationToken: ctx);
            }
        }

        public async Task<Guid> GetCN23DocumentForOrderAsync(int customerId, Guid customerGuid, string orderNumber, CancellationToken cancellationToken)
        {
            Guid documentId = Guid.Empty;
            string[] carriersCodesWithAlreadyGeneratedCN23 =
            {
                AppConsts.CarrierCodesHelper.CARRIERCODE_Colissimo_International,
                AppConsts.CarrierCodesHelper.CARRIERCODE_Colissimo_Outre_Mer
            };
            string? carrierCode = await repository.GetQuery<Order>()
                .Where(x => x.OrderNumber == orderNumber && x.CustomerId == customerId)
                .Select(x => x.CarrierCode)
                .FirstOrDefaultAsync(cancellationToken);
            string trackingNb = await GetTrackingNumberAsync(customerId, orderNumber, cancellationToken) ?? string.Empty;
            if (carriersCodesWithAlreadyGeneratedCN23.Contains(carrierCode))
            {
                OrderDocument? orderDocument = await repository.GetQuery<OrderDocument>()
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.OrderNumber == orderNumber && x.CustomerId == customerId && x.DocumentType == AppConsts.ExpeditionConst.CN23, cancellationToken);
                if (orderDocument != null)
                {
                    documentId = Guid.Parse(orderDocument.DocumentId);
                }
                else
                {
                    Result result = await quickAccessService.WsDocumentGenerateCustomerAsync(customerGuid, customerId, AppConsts.ExpeditionConst.CN23, AppConsts.ExpeditionConst.GlobalCustomer, orderNumber, new string[] { trackingNb, orderNumber, customerId.ToString(CultureInfo.InvariantCulture) }, "PDF", cancellationToken);
                    if (result.IsSuccess && result.Data != null)
                    {
                        documentId = (Guid)result.Data;
                    }
                }
            }
            else
            {
                Result result = await quickAccessService.WsDocumentGenerateCustomerAsync(customerGuid, customerId, AppConsts.ExpeditionConst.CN23, AppConsts.ExpeditionConst.GlobalCustomer, orderNumber, new string[] { trackingNb, orderNumber, customerId.ToString() }, "PDF", cancellationToken);
                if (result.IsSuccess && result.Data != null)
                {
                    documentId = (Guid)result.Data;
                }
            }
            return documentId;
        }
        public async Task<StandardListResult?> GetParcelIdByPackNumberAsync(int customerId, string packNumber, CancellationToken cancellationToken = default)
        {
            StandardListResult? result = await repository.GetQuery<Pack>()
                .Where(p => p.CustomerId == customerId && p.PackNumber == packNumber)
                .Select(p => new StandardListResult
                {
                    Id = p.OrderNumber,
                    Label = p.ParcelId
                })
                .FirstOrDefaultAsync(cancellationToken);

            return result;
        }


        private async Task<string?> GetTrackingNumberAsync(int customerId, string orderNumber, CancellationToken cancellationToken)
        {
            return await repository.GetQuery<Pack>()
                .Where(x => x.OrderNumber == orderNumber && x.CustomerId == customerId)
                .Select(x => x.TrackingNumber)
                .FirstOrDefaultAsync(cancellationToken);
        }
        public async Task UpdateDocumentPrintedAsync(int customerId, string orderNumber, int state, CancellationToken cancellationToken = default)
        {
            Order? order = await repository.GetQuery<Order>()
                .FirstOrDefaultAsync(o => o.CustomerId == customerId && o.OrderNumber == orderNumber, cancellationToken);

            if (order == null)
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.OrderNotFound, cancellationToken);
            }
            order!.DocumentPrinted = (short)state;
            await repository.UpdateAsync(order, true, cancellationToken);
        }

        public async Task<List<OrderProductsResult>> GetOrderProductsAsync(string boxNumber, Order order, CancellationToken cancellationToken)
        {
            List<Order> orders = await GetOrderRetailAsync(boxNumber, cancellationToken);

            if (orders == null || orders.Count == 0)
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ContainerIsNotBeingPackaged, cancellationToken);
            }

            order = orders.FirstOrDefault(x => x.StateCode == "101");

            if (order == null)
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.OrderNumberUnknown, cancellationToken);
            }

            if (await IsOrderPartialAsync(order.CustomerId, order.OrderNumber, cancellationToken))
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.PartialOrder, cancellationToken);
            }
            if (order.LockCode == "1")
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.OrderBlockedPackingImpossible, cancellationToken);
            }

            List<OrderProductsResult> orderProductsResult = await GetOrderProductsAsync(order.CustomerId, order.OrderNumber, "", cancellationToken);
            foreach (OrderProductsResult productResult in orderProductsResult)
            {
                if (productResult.MultiPack!.Value)
                {
                    productResult.ProductComponents = await GetComponentCodesAsync(order.CustomerId, productResult.ProductCode, cancellationToken);
                }
                if (productResult.SerialNumber)
                {
                    List<ProductSerial> productSerials = await repository
                        .GetQuery<OrderSerialNumber>()
                        .Where(x =>
                            x.CustomerId == order.CustomerId &&
                            x.OrderNumber == order.OrderNumber &&
                            x.ProductCode == productResult.ProductCode)
                        .Select(x => new ProductEntity.ProductSerial
                        {
                            SerialNumber = x.SerialNumber
                        })
                        .ToListAsync(cancellationToken);

                    productResult.ProductSerials = productSerials.ToList();
                }
            }

            if (await globalCustomerService.GetParameterValueAsync(order.CustomerId, ExpeditionConst.CONTROLE_EXPEDITION_LOT, cancellationToken, order.OrderNature.ToString()) == "1")
            {
                List<PickingLot> pickingLots = await GetPickingLotAsync(order.CustomerId, order.OrderNumber, cancellationToken);
                foreach (OrderProductsResult productResult in orderProductsResult)
                {
                    IEnumerable<PickingLot> productPickingLot = pickingLots.Where(pickingLot => pickingLot.ProductCode == productResult.ProductCode);
                    if (productPickingLot != null)
                    {
                        productResult.Pickinglots = productPickingLot.ToList();
                    }
                }
            }

            return orderProductsResult;
        }

        private async Task<List<OrderProductsResult>> GetOrderProductsAsync(int customerId, string orderNumber, string productCode, CancellationToken cancellationToken)
        {
            var query =
        from ol in repository.GetQuery<OrderLine>()
        join p in repository.GetQuery<Product>()
            on new { ol.CustomerId, ol.ProductCode }
            equals new { p.CustomerId, p.ProductCode }
        where ol.CustomerId == customerId
              && ol.OrderNumber == orderNumber
        select new
        {
            Product = p,
            OrderLineQuantity = ol.Quantity,
            BoxPreparation = ol.BoxPreparation,

            MultiBarCodes =
                repository.GetQuery<ProductBarCode>()
                    .Where(pb => pb.ProductId == p.ProductId)
                    .Select(pb => pb.BarCode)
                    .ToList(),

            Variants =
                repository.GetQuery<ProductVariant>()
                    .Where(v => v.CustomerId == p.CustomerId
                                && v.ProductCode == p.ProductCode)
                    .Select(v => new { v.ProductVariantCode, v.Quantity })
                    .ToList()
        };

            var list = await query.ToListAsync(cancellationToken);

            List<OrderProductsResult> orderProducts = new List<OrderProductsResult>();

            foreach (var item in list)
            {
                bool addProduct = true;

                if ((!string.IsNullOrEmpty(productCode) &&
                    item.Product.ProductCode != productCode) || (string.IsNullOrEmpty(productCode) && item.BoxPreparation == 0))
                {
                    addProduct = false;
                }

                if (!addProduct)
                    continue;

                OrderProductsResult orderProductsResult = new OrderProductsResult
                {
                    ProductCode = item.Product.ProductCode ?? string.Empty,
                    ProductCodeExternal = item.Product.ExternalCode,
                    BarCode = item.Product.BarCode ?? string.Empty,
                    MultiBarCodes = (item.MultiBarCodes.Count != 0
                        ? "§" + string.Join("§", item.MultiBarCodes)
                        : null) ?? string.Empty,
                    Variants = (item.Variants.Count != 0
                        ? "§" + string.Join("§",
                              item.Variants.Select(v => $"{v.ProductVariantCode}<=sep=>{v.Quantity}")
                          )
                        : null) ?? string.Empty,
                    BarCodeInternal = item.Product.BarCodeInternal ?? string.Empty,
                    ProductTypeCategory = item.Product.CategoryTypeCode.ToString(CultureInfo.InvariantCulture),
                    Title = item.Product.ProductName ?? string.Empty,
                    Model = item.Product.Model ?? string.Empty,
                    Size = item.Product.Size ?? string.Empty,
                    Color = item.Product.Color ?? string.Empty,
                    MultiPack = item.Product.MultiPack == 1,
                    SerialNumber = item.Product.SerialNumber == 1,
                    PackageCode = item.Product.PackingTypeCode ?? string.Empty,
                };

                if (item.Product.Height != null)
                {
                    orderProductsResult.Height = item.Product.Height.Value;
                    orderProductsResult.Length = item.Product.Length!.Value;
                    orderProductsResult.Width = item.Product.Width!.Value;
                }

                if (item.Product.CalculatedWeight != null)
                    orderProductsResult.Weight = item.Product.CalculatedWeight.Value;

                orderProductsResult.Quantity = (string.IsNullOrEmpty(productCode)
                    ? (item.OrderLineQuantity ?? 1)
                    : 1);

                orderProducts.Add(orderProductsResult);
            }

            return orderProducts;
        }

        private async Task<List<Order>> GetOrderRetailAsync(string boxNumber, CancellationToken cancellationToken)
        {
            IQueryable<Order> query =
                from order in repository.GetQuery<Order>()
                join orderBox in repository.GetQuery<OrderBox>()
                    on new { order.OrderNumber, order.CustomerId }
                    equals new { orderBox.OrderNumber, orderBox.CustomerId }
                where orderBox.BoxNumber == boxNumber
                      && orderBox.State == 0
                select new Order
                {
                    OrderId = order.OrderId,
                    CustomerId = order.CustomerId,
                    OrderNumber = order.OrderNumber,
                    CarrierCode = order.CarrierCode,
                    GiftFlag = order.GiftFlag,
                    Gauge = order.Gauge,
                    InsuranceValue = order.InsuranceValue,
                    GiftPackagingInstructionId = order.GiftPackagingInstructionId,
                    PackagingInstructionId = order.PackagingInstructionId,
                    OrderNature = order.OrderNature,
                    StateCode = order.StateCode,
                    LockCode = order.LockCode
                };

            return await query.ToListAsync(cancellationToken);
        }

        private async Task<bool> IsOrderPartialAsync(int customerId, string orderNumber, CancellationToken cancellationToken)
        {
            bool isPartial =
                await (from ol in repository.GetQuery<OrderLine>()
                       join o in repository.GetQuery<Order>()
                           on new { ol.CustomerId, ol.OrderNumber }
                           equals new { o.CustomerId, o.OrderNumber }
                       where ol.CustomerId == customerId
                             && ol.OrderNumber == orderNumber
                             && ol.InitialQuantity > ol.Quantity
                             && o.LockCode == "1"
                       select ol)
                .AnyAsync(cancellationToken);

            return isPartial;
        }

        private async Task<bool> HaveGiftCardAsync(int customerId, string orderNumber, CancellationToken cancellationToken)
        {
            return await repository
                .GetQuery<OrderDocument>()
                .Where(d =>
                    d.OrderNumber == orderNumber &&
                    d.CustomerId == customerId &&
                    d.DocumentType == PreparationConsts.GIFT_CARD)
                .AnyAsync(cancellationToken);
        }

        private async Task<List<ProductEntity.ProductComponent>> GetComponentCodesAsync(int customerId, string productCode, CancellationToken cancellationToken)
        {
            return await repository
                .GetQuery<Domain.Models.ProductComponent>()
                .Where(pc =>
                    pc.CustomerId == customerId &&
                    pc.ProductCode == productCode)
                .Select(pc => new ProductEntity.ProductComponent
                {
                    ComponentCode = pc.ComponentCode,
                    Quantity = pc.Quantity
                })
                .ToListAsync(cancellationToken);
        }

        private async Task<List<PickingLot>> GetPickingLotAsync(int customerId, string orderNumber, CancellationToken cancellationToken)
        {
            return await repository
                .GetQuery<PickingLot>()
                .Where(pl => pl.CustomerId == customerId && pl.OrderNumber == orderNumber)
                .GroupBy(pl => new { pl.ProductCode, pl.ProductLotCode })
                .Select(g => new PickingLot
                {
                    ProductCode = g.Key.ProductCode,
                    ProductLotCode = g.Key.ProductLotCode,
                    Quantity = g.Sum(x => x.Quantity)
                })
                .ToListAsync(cancellationToken);
        }
    }
}