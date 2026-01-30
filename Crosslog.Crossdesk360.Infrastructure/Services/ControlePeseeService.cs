using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.OrderServices;
using Crosslog.Crossdesk360.Application.Features.ControlePesee.HandleBoxNumberChange;
using Crosslog.Crossdesk360.Application.Features.ControlePesee.HandleBoxWeightChange;
using Crosslog.Crossdesk360.Application.Features.ControlePesee.HandleValidateClick;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Models;
using static Crosslog.Crossdesk360.Domain.Shared.AppConsts;

namespace Crosslog.Crossdesk360.Infrastructure.Services
{
    public class ControlePeseeService
        (IGlobalCustomerService globalCustomerService,
        IOrderBoxService orderBoxService,
        IUserContext userContext,
        IProductCategoriesService productCategoriesService,
        IExpeditionService expeditionService,
        ICustomExceptionService customExceptionService) : IControlePeseeService
    {
        public async Task<HandleBoxNumberChangeResult> HandleBoxNumberChangeAsync(HandleBoxNumberChangeCommand command, CancellationToken cancellationToken = default)
        {
            Order order = new Order { };
            int customerId = userContext.CustomerId;
            string login = await globalCustomerService.GetCurrentUserLoginAsync(cancellationToken);

            List<OrderProductsResult> orderProductsResult = await expeditionService.GetOrderProductsAsync(command.BoxNumber, order, cancellationToken);

            if (orderProductsResult.Count == 0)
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.NoProductShouldBePackagedInBin, cancellationToken);
            }

            string messageTypeColisage = "\r\nType de colisage standard.";
            if (await globalCustomerService.GetParameterValueAsync(customerId, ControlePeseeConsts.PROCEDURE_COLISAGE, cancellationToken, order.OrderNature.ToString()) != "0")
            {
                messageTypeColisage = "\r\nType de colisage spécifique.";
            }
            string controleExpedition = await globalCustomerService.GetParameterValueAsync(customerId, ControlePeseeConsts.CONTROLE_EXPEDITION, cancellationToken, command.OrderNature);
            string productString = string.Empty;
            if (controleExpedition == "5")
            {
                Dictionary<string, string> errorParams = new Dictionary<string, string>
                            {
                                { "{messageTypeColisage}", messageTypeColisage }
                            };
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ContainerDoesNotNeedToBeChecked, errorParams, cancellationToken);
            }
            else if (controleExpedition == "4")
            {
                await orderBoxService.UpdateBoxControlStateAsync(command.OrderNumber, customerId, command.BoxNumber, 1, login, cancellationToken);
                Dictionary<string, string> errorParams = new Dictionary<string, string>
                            {
                                { "{messageTypeColisage}", messageTypeColisage }
                            };
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ContainerDoesNotNeedToBeChecked, errorParams, cancellationToken);
            }
            else if (controleExpedition == "0")
            {
                bool productsHaveWeight = true;

                foreach (OrderProductsResult productResult in orderProductsResult)
                {
                    productString += $"{productResult.ProductCode}¤{productResult.ProductCodeExternal}¤{productResult.BarCode}¤{productResult.BarCodeInternal}¤{productResult.Weight.ToString().Replace(',', '.')}|";

                    if (productResult.Weight == 0)
                    {
                        productsHaveWeight = false;
                    }
                }

                if (productsHaveWeight)
                {
                    await orderBoxService.UpdateBoxControlStateAsync(command.OrderNumber, customerId, command.BoxNumber, 1, login, cancellationToken);
                    Dictionary<string, string> errorParams = new Dictionary<string, string>
                            {
                                { "{messageTypeColisage}", messageTypeColisage }
                            };
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ContainerDoesNotNeedToBeChecked, errorParams, cancellationToken);
                }
            }
            return new HandleBoxNumberChangeResult
            {
                ProductString = productString,
                ControleExpeditionParameter = controleExpedition,
                CustomerId = order.CustomerId,
                OrderProducts = orderProductsResult
            };
        }

        public async Task<HandleValidateClickResult> HandleValidateClickAsync(HandleValidateClickCommand command, CancellationToken cancellationToken = default)
        {
            int customerId = userContext.CustomerId;
            string productStringIn = string.Empty;
            string messageTypeColisage = "\r\nType de colisage standard.";
            if (await globalCustomerService.GetParameterValueAsync(customerId, ControlePeseeConsts.PROCEDURE_COLISAGE, cancellationToken, command.OrderNature) != "0")
            {
                messageTypeColisage = "\r\nType de colisage spécifique.";
            }
            string controleExpedition = await globalCustomerService.GetParameterValueAsync(customerId, ControlePeseeConsts.CONTROLE_EXPEDITION, cancellationToken, command.OrderNature);
            if (!string.IsNullOrEmpty(command.BoxNumber))
            {
                if ((controleExpedition == "1" || controleExpedition == "2") && string.IsNullOrEmpty(command.BoxWeight))
                {
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.WeightIsMandatory, cancellationToken);
                }

                if (string.IsNullOrEmpty(command.ProductOut))
                {
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.NoProductsWereScanned, cancellationToken);
                }

                bool errorQuantity = false;

                Dictionary<string, OrderProductsResult> dicoProductResult = new Dictionary<string, OrderProductsResult>();

                foreach (OrderProductsResult productResult in command.OrderProductsResult)
                {
                    dicoProductResult.Add(productResult.ProductCode, productResult);
                }

                string[] productsString = command.ProductOut.Split('|');

                foreach (string productString in productsString)
                {
                    string[] productParameters = productString.Split('¤');

                    if (productParameters.Length == 3)
                    {
                        string productCode = productParameters[0];
                        decimal weight = Math.Round(decimal.Parse(productParameters[1].Replace(".", ",")), 3);
                        int quantity = int.Parse(productParameters[2]);

                        if (!dicoProductResult.ContainsKey(productCode))
                        {
                            dicoProductResult.Add(productCode, new OrderProductsResult());
                        }
                        else
                        {
                            if (dicoProductResult[productCode].Weight != weight)
                            {
                                await productCategoriesService.UpdateProductWeightAsync(customerId, productCode, weight, cancellationToken);
                                dicoProductResult[productCode].Weight = weight;
                            }
                        }
                        dicoProductResult[productCode].QuantityReceipt = quantity;
                    }
                }

                foreach (OrderProductsResult productResult in command.OrderProductsResult)
                {
                    if (productResult.Quantity != productResult.QuantityReceipt)
                    {
                        errorQuantity = true;
                        break;
                    }
                }
                    
                string login = await globalCustomerService.GetCurrentUserLoginAsync(cancellationToken);
                if (!errorQuantity)
                {
                    if (controleExpedition == "0" || controleExpedition == "3")
                    {
                        await orderBoxService.UpdateBoxControlStateAsync(command.OrderNumber, customerId, command.BoxNumber, 1, login, cancellationToken);
                        Dictionary<string, string> errorParams = new Dictionary<string, string>
                            {
                                { "{messageTypeColisage}", messageTypeColisage }
                            };
                        throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ContainerCheckComplete, errorParams, cancellationToken);
                    }
                    else
                    {
                        decimal productsWeight = 0;

                        foreach (OrderProductsResult productResult in command.OrderProductsResult)
                        {
                            productStringIn += productResult.ProductCode + "¤" + productResult.ProductCodeExternal + "¤" + productResult.BarCode + "¤" + productResult.BarCodeInternal + "¤|";
                            productsWeight += (decimal)(productResult.Weight * productResult.Quantity)!;
                        }

                        decimal boxWeight = decimal.Parse(command.BoxWeight.Replace(".", ",")) - decimal.Parse(await globalCustomerService.GetParameterValueAsync(customerId, ControlePeseeConsts.TARE_BAC, cancellationToken));
                        decimal productsTolerance = productsWeight * decimal.Parse(await globalCustomerService.GetParameterValueAsync(customerId, ControlePeseeConsts.PESEE_PRODUIT_TOLERANCE, cancellationToken)) / 100;

                        if (boxWeight > productsWeight + productsTolerance || boxWeight < productsWeight - productsTolerance)
                        {
                            if (!command.FirstControl)
                            {
                                await orderBoxService.UpdateBoxControlStateAsync(command.OrderNumber, customerId, command.BoxNumber, 2, login, cancellationToken);
                                Dictionary<string, string> errorParams = new Dictionary<string, string>
                            {
                                { "{messageTypeColisage}", messageTypeColisage }
                            };
                                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ContainerCheckComplete, errorParams, cancellationToken);
                            }
                        }
                        else
                        {
                            await orderBoxService.UpdateBoxControlStateAsync(command.OrderNumber, customerId, command.BoxNumber, 1, login, cancellationToken);
                            Dictionary<string, string> errorParams = new Dictionary<string, string>
                            {
                                { "{messageTypeColisage}", messageTypeColisage }
                            };
                            throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ContainerCheckComplete, errorParams, cancellationToken);
                        }
                    }
                }
                else
                {
                    await orderBoxService.UpdateBoxControlStateAsync(command.OrderNumber, customerId, command.BoxNumber, 3, login, cancellationToken);
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.PlaceTrayInAnomalyPosition, cancellationToken);
                }
            }
            return new HandleValidateClickResult
            {
                ProductStringIn = productStringIn,
                FirstControl = false
            };
        }

        public async Task<HandleBoxWeightChangeResult> HandleBoxWeightChangeAsync(HandleBoxWeightChangeCommand command, CancellationToken cancellationToken = default)
        {
            string controlWeight = string.Empty;
            int customerId = userContext.CustomerId;
            string login = await globalCustomerService.GetCurrentUserLoginAsync(cancellationToken);
            string messageTypeColisage = "\r\nType de colisage standard.";
            if (await globalCustomerService.GetParameterValueAsync(customerId, ControlePeseeConsts.PROCEDURE_COLISAGE, cancellationToken, command.OrderNature) != "0")
            {
                messageTypeColisage = "\r\nType de colisage spécifique.";
            }

            string productString = "";
            if (!string.IsNullOrEmpty(command.BoxNumber) && !string.IsNullOrEmpty(command.BoxWeight) && command.OrderProductsResult != null)
            {
                bool productsHaveWeight = true;
                decimal productsWeight = 0;

                foreach (OrderProductsResult productResult in command.OrderProductsResult)
                {
                    productString += productResult.ProductCode + "¤" + productResult.ProductCodeExternal + "¤" + productResult.BarCode + "¤" + productResult.BarCodeInternal + "¤" + productResult.Weight.ToString().Replace(',', '.') + "|";
                    if (productResult.Weight == 0)
                    {
                        productsHaveWeight = false;
                    }
                    productsWeight += (decimal)(productResult.Weight * productResult.Quantity)!;
                }
                if (productsHaveWeight)
                {
                    decimal boxWeight = decimal.Parse(command.BoxWeight.Replace(".", ",")) - decimal.Parse(await globalCustomerService.GetParameterValueAsync(customerId, ControlePeseeConsts.TARE_BAC, cancellationToken));
                    decimal productsTolerance = productsWeight * decimal.Parse(await globalCustomerService.GetParameterValueAsync(customerId, ControlePeseeConsts.PESEE_PRODUIT_TOLERANCE, cancellationToken)) / 100;

                    if (boxWeight > productsWeight + productsTolerance || boxWeight < productsWeight - productsTolerance)
                    {
                        controlWeight = "1";
                    }
                    else if (await globalCustomerService.GetParameterValueAsync(customerId, ControlePeseeConsts.CONTROLE_EXPEDITION, cancellationToken, command.OrderNature) == "2")
                    {
                        controlWeight = "0";
                    }
                    else
                    {
                        await orderBoxService.UpdateBoxControlStateAsync(command.OrderNumber, customerId, command.BoxNumber, 1, login, cancellationToken);
                        Dictionary<string, string> errorParams = new Dictionary<string, string>
                            {
                                { "{messageTypeColisage}", messageTypeColisage }
                            };
                        throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ContainerCheckComplete, errorParams, cancellationToken);
                    }
                }
                else
                {
                    controlWeight = "1";
                }
            }
            return new HandleBoxWeightChangeResult
            {
                ControlWeight = controlWeight,
                ProductString = productString
            };
        }
    }
}
