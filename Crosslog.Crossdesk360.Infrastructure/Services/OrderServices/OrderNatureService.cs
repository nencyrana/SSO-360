using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.OrderServices;
using Crosslog.Crossdesk360.Application.Features.Order.GetOrderNatures;
using Crosslog.Crossdesk360.Application.Features.Order.GetOrders;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Domain.Models;
using Crosslog.Crossdesk360.Infrastructure.Utilities;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using static Crosslog.Crossdesk360.Application.Features.Order.GetOrders.GetOrdersResult;

namespace Crosslog.Crossdesk360.Infrastructure.Services.OrderServices
{
    public class OrderNatureService(IProductService productService,
        IUserContext userContext,
        IGlobalCustomerRepository repository) : IOrderNatureService
    {
        public async Task<string> GetOrderNatureAsync(int customerId,
            GetOrdersResult customerOrder,
            CancellationToken cancellationToken = default)
        {
            int score = 0;
            string orderNatureCode = "0";
            bool productsInformationLoaded = false;

            List<OrderNature> orderNatureList = await repository.GetQuery<OrderNature>()
             .AsNoTracking()
             .Where(x => x.CustomerId == customerId && x.Active == 1)
             .ToListAsync(cancellationToken);

            foreach (OrderNature? orderNature in orderNatureList)
            {
                bool validSerie = true;

                if (orderNature.Score > score)
                {
                    for (int i = 0; i < orderNature.SerieCount; i++)
                    {
                        List<OrderNatureIntegrationRule> orderNatureIntegrationRules = await GetOrderNatureIntegrationRulesAsync(orderNature.OrderNatureId, i + 1, cancellationToken);
                        foreach (OrderNatureIntegrationRule orderNatureIntegrationRule in orderNatureIntegrationRules)
                        {
                            validSerie = false;
                            switch (orderNatureIntegrationRule.IntegrationRuleId)
                            {
                                case 1:
                                    validSerie = OrderHelper.IntegrationRuleValid(customerOrder!.Lines.Count, orderNatureIntegrationRule.Operator, int.Parse(orderNatureIntegrationRule.Value, CultureInfo.InvariantCulture));
                                    break;
                                case 2:
                                    int quantity = customerOrder.Lines.Sum(line => line.Quantity);
                                    validSerie = OrderHelper.IntegrationRuleValid(quantity, orderNatureIntegrationRule.Operator, int.Parse(orderNatureIntegrationRule.Value, CultureInfo.InvariantCulture));
                                    break;
                                case 3:
                                    validSerie = OrderHelper.IntegrationRuleValid(customerOrder.DeliveryAddress.Country, orderNatureIntegrationRule.Operator, orderNatureIntegrationRule.Value);
                                    break;
                                case 4:
                                    validSerie = OrderHelper.IntegrationRuleValid(customerOrder.BrandCode, orderNatureIntegrationRule.Operator, orderNatureIntegrationRule.Value);
                                    break;
                                case 5:
                                    validSerie = OrderHelper.IntegrationRuleValid(customerOrder.DeliveryAddress.CorporateName, orderNatureIntegrationRule.Operator, orderNatureIntegrationRule.Value);
                                    break;
                                case 6:
                                    validSerie = OrderHelper.IntegrationRuleValid(customerOrder.DeliveryAddress.ZipCode, orderNatureIntegrationRule.Operator, orderNatureIntegrationRule.Value);
                                    break;
                                case 7:
                                    if (!productsInformationLoaded)
                                    {
                                        await LoadProductInformationAsync(customerId, customerOrder, cancellationToken);
                                        productsInformationLoaded = true;
                                    }
                                    foreach (OrderLineResult lineEntity in customerOrder.Lines)
                                    {
                                        if (orderNatureIntegrationRule.Exclusif == 0)
                                        {
                                            if (lineEntity.ProductInformation.CalculatedWeight != null && OrderHelper.IntegrationRuleValid((int)lineEntity.ProductInformation.CalculatedWeight, orderNatureIntegrationRule.Operator, decimal.Parse(orderNatureIntegrationRule.Value)))
                                            {
                                                validSerie = true;
                                                break;
                                            }
                                        }
                                        else
                                        {
                                            if (lineEntity.ProductInformation.CalculatedWeight != null && OrderHelper.IntegrationRuleValid((int)lineEntity.ProductInformation.CalculatedWeight, orderNatureIntegrationRule.Operator, decimal.Parse(orderNatureIntegrationRule.Value)))
                                            {
                                                validSerie = true;
                                            }
                                            else
                                            {
                                                validSerie = false;
                                                break;
                                            }
                                        }
                                    }
                                    break;
                                case 8:
                                    validSerie = OrderHelper.IntegrationRuleValid(customerOrder.BillingAttribute.TotalOrder, orderNatureIntegrationRule.Operator, decimal.Parse(orderNatureIntegrationRule.Value));
                                    break;
                                case 9:
                                    if (!productsInformationLoaded)
                                    {
                                        await LoadProductInformationAsync(customerId, customerOrder, cancellationToken);
                                        productsInformationLoaded = true;
                                    }
                                    foreach (OrderLineResult lineEntity in customerOrder.Lines)
                                    {
                                        decimal volume = 0;
                                        if (lineEntity.ProductInformation.Height != null && lineEntity.ProductInformation.Width != null && lineEntity.ProductInformation.Length != null)
                                        {
                                            volume = (decimal)lineEntity.ProductInformation.Height * (decimal)lineEntity.ProductInformation.Width * (decimal)lineEntity.ProductInformation.Length ;
                                        }

                                        if (orderNatureIntegrationRule.Exclusif == 0)
                                        {
                                            if (volume > 0 && OrderHelper.IntegrationRuleValid(volume, orderNatureIntegrationRule.Operator, decimal.Parse(orderNatureIntegrationRule.Value)))
                                            {
                                                validSerie = true;
                                                break;
                                            }
                                        }
                                        else
                                        {
                                            if (volume > 0 && OrderHelper.IntegrationRuleValid(volume, orderNatureIntegrationRule.Operator, decimal.Parse(orderNatureIntegrationRule.Value)))
                                            {
                                                validSerie = true;
                                            }
                                            else
                                            {
                                                validSerie = false;
                                                break;
                                            }
                                        }
                                    }
                                    break;
                                case 10:
                                    validSerie = OrderHelper.IntegrationRuleValid(customerOrder.CarrierCode, orderNatureIntegrationRule.Operator, orderNatureIntegrationRule.Value);
                                    break;
                                case 11:
                                    if (!productsInformationLoaded)
                                    {
                                        await LoadProductInformationAsync(customerId, customerOrder, cancellationToken);
                                        productsInformationLoaded = true;
                                    }
                                    foreach (OrderLineResult lineEntity in customerOrder.Lines)
                                    {
                                        if (orderNatureIntegrationRule.Exclusif == 0)
                                        {
                                            if (OrderHelper.IntegrationRuleValid(lineEntity.ProductInformation.CategoryTypeCode, orderNatureIntegrationRule.Operator, int.Parse(orderNatureIntegrationRule.Value)))
                                            {
                                                validSerie = true;
                                                break;
                                            }
                                        }
                                        else
                                        {
                                            if (OrderHelper.IntegrationRuleValid(lineEntity.ProductInformation.CategoryTypeCode, orderNatureIntegrationRule.Operator, int.Parse(orderNatureIntegrationRule.Value)))
                                            {
                                                validSerie = true;
                                            }
                                            else
                                            {
                                                validSerie = false;
                                                break;
                                            }
                                        }
                                    }
                                    break;
                                case 12:
                                    if (!productsInformationLoaded)
                                    {
                                        await LoadProductInformationAsync(customerId, customerOrder, cancellationToken);
                                        productsInformationLoaded = true;
                                    }
                                    foreach (OrderLineResult lineEntity in customerOrder.Lines)
                                    {
                                        if (orderNatureIntegrationRule.Exclusif == 0)
                                        {
                                            if (OrderHelper.IntegrationRuleValid((int)lineEntity.ProductInformation.Nature , orderNatureIntegrationRule.Operator, int.Parse(orderNatureIntegrationRule.Value)))
                                            {
                                                validSerie = true;
                                                break;
                                            }
                                        }
                                        else
                                        {
                                            if (OrderHelper.IntegrationRuleValid((int)lineEntity.ProductInformation.Nature, orderNatureIntegrationRule.Operator, int.Parse(orderNatureIntegrationRule.Value)))
                                            {
                                                validSerie = true;
                                            }
                                            else
                                            {
                                                validSerie = false;
                                                break;
                                            }
                                        }
                                    }
                                    break;
                                case 13:
                                    if (!productsInformationLoaded)
                                    {
                                        await LoadProductInformationAsync(customerId, customerOrder, cancellationToken);
                                        productsInformationLoaded = true;
                                    }
                                    foreach (OrderLineResult lineEntity in customerOrder.Lines)
                                    {
                                        if (orderNatureIntegrationRule.Exclusif == 0)
                                        {
                                            if (OrderHelper.IntegrationRuleValid(lineEntity.ProductInformation.Family, orderNatureIntegrationRule.Operator, orderNatureIntegrationRule.Value))
                                            {
                                                validSerie = true;
                                                break;
                                            }
                                        }
                                        else
                                        {
                                            if (OrderHelper.IntegrationRuleValid(lineEntity.ProductInformation.Family, orderNatureIntegrationRule.Operator, orderNatureIntegrationRule.Value))
                                            {
                                                validSerie = true;
                                            }
                                            else
                                            {
                                                validSerie = false;
                                                break;
                                            }
                                        }
                                    }
                                    break;
                                case 14:
                                    if (!productsInformationLoaded)
                                    {
                                        await LoadProductInformationAsync(customerId, customerOrder, cancellationToken);
                                        productsInformationLoaded = true;
                                    }
                                    foreach (OrderLineResult lineEntity in customerOrder.Lines)
                                    {
                                        if (orderNatureIntegrationRule.Exclusif == 0)
                                        {
                                            if (OrderHelper.IntegrationRuleValid((int)lineEntity.ProductInformation.Height, orderNatureIntegrationRule.Operator, decimal.Parse(orderNatureIntegrationRule.Value, CultureInfo.InvariantCulture)))
                                            {
                                                validSerie = true;
                                                break;
                                            }
                                        }
                                        else
                                        {
                                            if (OrderHelper.IntegrationRuleValid((int)lineEntity.ProductInformation.Height, orderNatureIntegrationRule.Operator, decimal.Parse(orderNatureIntegrationRule.Value)))
                                            {
                                                validSerie = true;
                                            }
                                            else
                                            {
                                                validSerie = false;
                                                break;
                                            }
                                        }
                                    }
                                    break;
                                case 15:
                                    if (!productsInformationLoaded)
                                    {
                                        await LoadProductInformationAsync(customerId, customerOrder, cancellationToken);
                                        productsInformationLoaded = true;
                                    }
                                    validSerie = false;
                                    foreach (OrderLineResult lineEntity in customerOrder.Lines)
                                    {
                                        if (orderNatureIntegrationRule.Exclusif == 0)
                                        {
                                            if (lineEntity.ProductInformation.Width != null && OrderHelper.IntegrationRuleValid((int)lineEntity.ProductInformation.Width, orderNatureIntegrationRule.Operator, decimal.Parse(orderNatureIntegrationRule.Value)))
                                            {
                                                validSerie = true;
                                                break;
                                            }
                                        }
                                        else
                                        {
                                            if (lineEntity.ProductInformation.Width != null && OrderHelper.IntegrationRuleValid((int)lineEntity.ProductInformation.Width, orderNatureIntegrationRule.Operator, decimal.Parse(orderNatureIntegrationRule.Value)))
                                            {
                                                validSerie = true;
                                            }
                                            else
                                            {
                                                validSerie = false;
                                                break;
                                            }
                                        }
                                    }
                                    break;
                                case 16:
                                    if (!productsInformationLoaded)
                                    {
                                        await LoadProductInformationAsync(customerId, customerOrder, cancellationToken);
                                        productsInformationLoaded = true;
                                    }
                                    validSerie = false;
                                    foreach (OrderLineResult lineEntity in customerOrder.Lines)
                                    {
                                        if (orderNatureIntegrationRule.Exclusif == 0)
                                        {
                                            if (lineEntity.ProductInformation.Length != null && OrderHelper.IntegrationRuleValid((int)lineEntity.ProductInformation.Length, orderNatureIntegrationRule.Operator, decimal.Parse(orderNatureIntegrationRule.Value)))
                                            {
                                                validSerie = true;
                                                break;
                                            }
                                        }
                                        else
                                        {
                                            if (lineEntity.ProductInformation.Length != null && OrderHelper.IntegrationRuleValid((int)lineEntity.ProductInformation.Length, orderNatureIntegrationRule.Operator, decimal.Parse(orderNatureIntegrationRule.Value)))
                                            {
                                                validSerie = true;
                                            }
                                            else
                                            {
                                                validSerie = false;
                                                break;
                                            }
                                        }
                                    }
                                    break;
                                case 17:
                                    if (!productsInformationLoaded)
                                    {
                                        await LoadProductInformationAsync(customerId, customerOrder, cancellationToken);
                                        productsInformationLoaded = true;
                                    }
                                    foreach (OrderLineResult lineEntity in customerOrder.Lines)
                                    {
                                        if (orderNatureIntegrationRule.Exclusif == 0)
                                        {
                                            if (lineEntity.ProductInformation.ProductBillingTypeId != null && OrderHelper.IntegrationRuleValid(lineEntity.ProductInformation.ProductBillingTypeId.Value, orderNatureIntegrationRule.Operator, decimal.Parse(orderNatureIntegrationRule.Value)))
                                            {
                                                validSerie = true;
                                                break;
                                            }
                                        }
                                        else
                                        {
                                            if (lineEntity.ProductInformation.ProductBillingTypeId != null && OrderHelper.IntegrationRuleValid(lineEntity.ProductInformation.ProductBillingTypeId.Value, orderNatureIntegrationRule.Operator, decimal.Parse(orderNatureIntegrationRule.Value)))
                                            {
                                                validSerie = true;
                                            }
                                            else
                                            {
                                                validSerie = false;
                                                break;
                                            }
                                        }
                                    }
                                    break;
                                case 18:
                                    validSerie = OrderHelper.IntegrationRuleValid(customerOrder.Priority, orderNatureIntegrationRule.Operator, decimal.Parse(orderNatureIntegrationRule.Value));
                                    break;
                                case 19:
                                    if (orderNatureIntegrationRule.Exclusif == 0)
                                    {
                                        validSerie = customerOrder.Lines.Any(x => OrderHelper.IntegrationRuleValid(x.Code, orderNatureIntegrationRule.Operator, orderNatureIntegrationRule.Value));
                                    }
                                    else
                                    {
                                        validSerie = !customerOrder.Lines.Any(x => !OrderHelper.IntegrationRuleValid(x.Code, orderNatureIntegrationRule.Operator, orderNatureIntegrationRule.Value));
                                    }
                                    break;
                                case 20:
                                    validSerie = OrderHelper.IntegrationRuleValid(customerOrder.Gauge, orderNatureIntegrationRule.Operator, decimal.Parse(orderNatureIntegrationRule.Value));
                                    break;
                                case 21:
                                    validSerie = OrderHelper.IntegrationRuleValid(customerOrder.GiftFlag, orderNatureIntegrationRule.Operator, int.Parse(orderNatureIntegrationRule.Value));
                                    break;
                                case 22:
                                    validSerie = OrderHelper.IntegrationRuleValid(customerOrder.DeliveryAddress.LastName, orderNatureIntegrationRule.Operator, orderNatureIntegrationRule.Value);
                                    break;
                                case 23:
                                    validSerie = OrderHelper.IntegrationRuleValid(customerOrder.FinalCustomerNumber, orderNatureIntegrationRule.Operator, orderNatureIntegrationRule.Value);
                                    break;
                                case 24:
                                    validSerie = OrderHelper.IntegrationRuleValid(customerOrder.OrderNumber, orderNatureIntegrationRule.Operator, orderNatureIntegrationRule.Value);
                                    break;
                                case 25:
                                    if (!productsInformationLoaded)
                                    {
                                        await LoadProductInformationAsync(customerId, customerOrder, cancellationToken);
                                        productsInformationLoaded = true;
                                    }
                                    foreach (OrderLineResult lineEntity in customerOrder.Lines)
                                    {
                                        if (orderNatureIntegrationRule.Exclusif == 0)
                                        {
                                            if (OrderHelper.IntegrationRuleValid(lineEntity.ProductInformation.Model, orderNatureIntegrationRule.Operator, orderNatureIntegrationRule.Value))
                                            {
                                                validSerie = true;
                                                break;
                                            }
                                        }
                                        else
                                        {
                                            if (OrderHelper.IntegrationRuleValid(lineEntity.ProductInformation.Model, orderNatureIntegrationRule.Operator, orderNatureIntegrationRule.Value))
                                            {
                                                validSerie = true;
                                            }
                                            else
                                            {
                                                validSerie = false;
                                                break;
                                            }
                                        }
                                    }
                                    break;
                                case 26:
                                    if (!productsInformationLoaded)
                                    {
                                        await LoadProductInformationAsync(customerId, customerOrder, cancellationToken);
                                        productsInformationLoaded = true;
                                    }
                                    foreach (OrderLineResult lineEntity in customerOrder.Lines)
                                    {
                                        if (orderNatureIntegrationRule.Exclusif == 0)
                                        {
                                            if (OrderHelper.IntegrationRuleValid(lineEntity.ProductInformation.Size, orderNatureIntegrationRule.Operator, orderNatureIntegrationRule.Value))
                                            {
                                                validSerie = true;
                                                break;
                                            }
                                        }
                                        else
                                        {
                                            if (OrderHelper.IntegrationRuleValid(lineEntity.ProductInformation.Size, orderNatureIntegrationRule.Operator, orderNatureIntegrationRule.Value))
                                            {
                                                validSerie = true;
                                            }
                                            else
                                            {
                                                validSerie = false;
                                                break;
                                            }
                                        }
                                    }
                                    break;
                                case 27:
                                    if (customerOrder.Parameters != null)
                                    {
                                        foreach (ParameterResult parameterEntity in customerOrder.Parameters)
                                        {
                                            if (orderNatureIntegrationRule.Exclusif == 0)
                                            {
                                                if (OrderHelper.IntegrationRuleValid(string.Concat(parameterEntity.Key, parameterEntity.Value), orderNatureIntegrationRule.Operator, orderNatureIntegrationRule.Value))
                                                {
                                                    validSerie = true;
                                                    break;
                                                }
                                            }
                                            else
                                            {
                                                if (OrderHelper.IntegrationRuleValid(string.Concat(parameterEntity.Key, parameterEntity.Value), orderNatureIntegrationRule.Operator, orderNatureIntegrationRule.Value))
                                                {
                                                    validSerie = true;
                                                }
                                                else
                                                {
                                                    validSerie = false;
                                                    break;
                                                }
                                            }
                                        }
                                    }
                                    break;
                                case 28:
                                    if (!productsInformationLoaded)
                                    {
                                        await LoadProductInformationAsync(customerId, customerOrder, cancellationToken);
                                        productsInformationLoaded = true;
                                    }
                                    if (orderNatureIntegrationRule.Exclusif == 0)
                                    {
                                        validSerie = customerOrder.Lines.Exists(x => OrderHelper.IntegrationRuleValid((int)x.ProductInformation.Type , orderNatureIntegrationRule.Operator, int.Parse(orderNatureIntegrationRule.Value)));
                                    }
                                    else
                                    {
                                        validSerie = !customerOrder.Lines.Exists(x => !OrderHelper.IntegrationRuleValid((int)x.ProductInformation.Type, orderNatureIntegrationRule.Operator, int.Parse(orderNatureIntegrationRule.Value)));
                                    }
                                    break;
                            }
                            if (!validSerie)
                            {
                                break;
                            }
                        }
                        if (validSerie)
                        {
                            break;
                        }
                    }
                    if (validSerie)
                    {
                        score = orderNature.Score;
                        orderNatureCode = orderNature.Code;
                    }
                }
            }

            return orderNatureCode;
        }

        public async Task<bool> OrderNatureExistAsync(int customerId, string code, CancellationToken cancellationToken = default)
        {
            OrderNature? OrderNatureExist = await repository.GetQuery<OrderNature>()
                .Where(x => x.CustomerId == customerId && x.Code == code && x.Active == 1)
                .FirstOrDefaultAsync(cancellationToken);
            return OrderNatureExist != null;
        }

        public async Task<OrderNature?> GetOrderNatureByCodeAsync(int customerId,
            string nature,
            CancellationToken cancellationToken = default)
            => await repository.GetQuery<OrderNature>()
               .AsNoTracking()
               .Where(ON => ON.CustomerId == customerId && ON.Code == nature)
               .FirstOrDefaultAsync(cancellationToken);

        public async Task<List<OrderNatureIntegrationRule>> GetOrderNatureIntegrationRulesAsync(int orderNatureId, int serie, CancellationToken cancellationToken = default)
        => await repository.GetQuery<OrderNatureIntegrationRule>()
                .AsNoTracking()
                .Where(r => r.OrderNatureId == orderNatureId && r.Serie == serie)
                .ToListAsync(cancellationToken);

        public async Task<List<GetOrderNaturesResult>> GetOrderNaturesAsync(CancellationToken cancellationToken = default)
        => await repository.GetQuery<OrderNature>()
                   .Where(x => x.CustomerId == userContext.CustomerId)
                   .Select(x => new GetOrderNaturesResult
                   {
                       OrderNatureId = x.OrderNatureId,
                       Code = x.Code,
                       Label = x.Label
                   })
                  .ToListAsync(cancellationToken: cancellationToken);

        private async Task LoadProductInformationAsync(int customerId, GetOrdersResult customerOrder, CancellationToken cancellationToken = default)
        {
            List<Product> products = await productService.GetProductsByCodesAsync(customerId,
                customerOrder.Lines.Select(l => l.Code).ToList(), cancellationToken);

            foreach (OrderLineResult lineEntity in customerOrder.Lines)
            {
                lineEntity.ProductInformation = products.FirstOrDefault(p => p.ProductCode == lineEntity.Code)!;
            }
        }
    }
}
