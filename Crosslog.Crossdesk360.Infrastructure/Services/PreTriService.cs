using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.OrderServices;
using Crosslog.Crossdesk360.Application.Features.PreTri.ProductCodeChange;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Models;
using Crosslog.Crossdesk360.Domain.RequestModels;
using Microsoft.EntityFrameworkCore;
using Serilog;
using System.Text;
using static Crosslog.Crossdesk360.Domain.RequestModels.PreTriResults;

namespace Crosslog.Crossdesk360.Infrastructure.Services
{
    public class PreTriService(
        IGlobalCustomerRepository repository,
        IToolsService toolsService,
        IUserContext userContext,
        IReturnService returnService,
        IOrderService orderService,
        IQuickAccessService quickAccessService,
        IProductSheetService productSheetService,
        IMailService mailService,
        ICustomExceptionService customExceptionService,
        IPrelevementService prelevementService,
        IGlobalCustomerService globalCustomerService) : IPreTriService
    {
        public async Task<Result> ProductCodeChangeAsync(PreTriProductCodeChangeCommand command, CancellationToken cancellationToken)
        {
            int customerId = userContext.CustomerId;
            string login = await globalCustomerService.GetCurrentUserLoginAsync(cancellationToken);
            string productCode = await toolsService.GetProductCodeAsync(customerId, command.ProductCode, cancellationToken);
            if (string.IsNullOrEmpty(productCode))
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ProductNotExistSetItAside, cancellationToken);
            }

            int burstGlobalId = await GetBurstGlobalIdForProductAsync(productCode, customerId, cancellationToken);

            if (burstGlobalId != -1)
            {
                string orderNumber = await GetBurstGlobalOrderNumberAsync(burstGlobalId, cancellationToken);

                await prelevementService.UpdateOrderDatePreleveAsync(customerId, orderNumber, false, cancellationToken);
                await UpdateOrderDateTrieAsync(customerId, orderNumber, false, cancellationToken);
                await UpdateBurstGlobalStateByIdAsync(burstGlobalId, 1, cancellationToken);
                await repository.SaveChangesAsync(cancellationToken);
                return Result.Success(ProductCodeChangeResult.MONOPRODUIT);
            }

            else
            {
                int burstRetailId = await GetBurstRetailForProductAsync(productCode, customerId, cancellationToken);

                if (burstRetailId == -1)
                {
                    await CreateSortingInitialAsync(customerId, productCode, 0, login, cancellationToken);
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ProductIsNotAffectedByAnyGust, cancellationToken);
                }

                int burstId = await GetBurstForBurstRetailAsync(burstRetailId, cancellationToken);
                await CreateSortingInitialAsync(customerId, productCode, burstId, login, cancellationToken);

                await AddSortedInitialQuantityToProductOfBurstAsync(burstRetailId, cancellationToken);
                await repository.SaveChangesAsync(cancellationToken);
                string boxNumber = await GetBoxNumberOfBurstAsync(burstId, cancellationToken);
                return Result.Success(boxNumber);
            }
        }
        public async Task<Result> ClotureSortingAsync(CancellationToken cancellationToken)
        {
            int customerId = userContext.CustomerId;
            string login = await globalCustomerService.GetCurrentUserLoginAsync(cancellationToken);
            string customerCode = await returnService.GetCustomerCodeByIdAsync(customerId);

            int burstMode = int.Parse(await globalCustomerService.GetParameterValueAsync(customerId, "mode_prepa_cmd_ramasse", cancellationToken));
            if (burstMode != 2)
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ClientNotOperateInDepositeMode, cancellationToken);
            }
            string orderMissing = "";
            List<string> orderBlockedNumbers = await GetOrderBlockedNumbersAsync(customerId, cancellationToken);
            foreach (string orderNumber in orderBlockedNumbers)
            {
                await orderService.ResetOrderLineReservedQuantityAsync(customerId, orderNumber, false, cancellationToken);
            }

            List<int> burstIds = await GetBurstOpenedAsync(customerId, cancellationToken);
            if (burstIds != null && burstIds.Count > 0)
            {
                foreach (int burstId in burstIds)
                {
                    List<string> orderNumbers = await GetOrderNumberOfBurstAsync(burstId, cancellationToken);

                    foreach (string orderNumber in orderNumbers)
                    {
                        var productsFound = await GetProductFoundAsync(burstId, orderNumber, cancellationToken);

                        foreach (PreTriResults.ProductFoundResult productFound in productsFound)
                        {
                            UpdateOrderLineReservedQuantityCommand updateCommand = new UpdateOrderLineReservedQuantityCommand
                            {
                                CustomerId = customerId,
                                OrderNumber = orderNumber,
                                ProductCode = productFound.ProductCode,
                                SortedInitialQuantity = productFound.SortedInitialQuantity,
                            };
                            await UpdateOrderLineReservedQuantityAsync(updateCommand, cancellationToken);
                        }
                    }
                    List<string> orderNumbersNotComplete = await GetOrderNumberNotCompleteAsync(burstId, cancellationToken);

                    foreach (string orderNumber in orderNumbersNotComplete)
                    {
                        orderMissing += await GetProductMissingAsync(burstId, orderNumber, cancellationToken);
                        await DeleteOrderNotCompleteInBurstAsync(burstId, orderNumber, cancellationToken);
                        await HangeStateOrderNotCompleteofBurstAsync(customerId, orderNumber, cancellationToken);

                        CreateOrderEventCommand command = new CreateOrderEventCommand
                        {
                            OrderNumber = orderNumber,
                            EventCode = "20",
                            Comment = "Préparation annulée, commande bloquée - produit manquant dans la réception du jour",
                            OrderState = "10",
                            LockCode = "0"
                        };
                        await quickAccessService.CreateOrderEventAsync(command, false, cancellationToken);
                    }
                    if (await GetCountOrderNumberOfBurstAsync(burstId, cancellationToken) == 0)
                    {
                        await productSheetService.DeleteBurstAsync(burstId, false, cancellationToken);
                    }
                    await UpdateBurstStateAsync(burstId, "30", login, false, cancellationToken);
                }
            }
            List<GetBurstGlobalAllStateResult> burstGlobalResults = await GetBurstGlobalAllStateAsync(customerId, cancellationToken);
            foreach (GetBurstGlobalAllStateResult burstGlobalResult in burstGlobalResults)
            {
                if (burstGlobalResult.State == 0)
                {
                    orderMissing += await GetMonoProductMissingAsync(customerId, burstGlobalResult.OrderNumber, cancellationToken);
                    await productSheetService.DeleteBurstGlobalAsync(customerId, burstGlobalResult.OrderNumber, false, cancellationToken);
                    await ChangeStateOrderNotCompleteofBurst(customerId, burstGlobalResult.OrderNumber, cancellationToken);

                    CreateOrderEventCommand command = new CreateOrderEventCommand
                    {
                        OrderNumber = burstGlobalResult.OrderNumber,
                        EventCode = "20",
                        Comment = "Préparation annulée, commande bloquée - produit manquant dans la réception du jour",
                        OrderState = "10",
                        LockCode = "0"
                    };
                    await quickAccessService.CreateOrderEventAsync(command, false, cancellationToken);
                }
                else
                {
                    UpdateOrderLineReservedQuantityCommand updateCommand = new UpdateOrderLineReservedQuantityCommand
                    {
                        CustomerId = customerId,
                        OrderNumber = burstGlobalResult.OrderNumber,
                        ProductCode = burstGlobalResult.ProductCode,
                        SortedInitialQuantity = 1,
                    };
                    await UpdateOrderLineReservedQuantityAsync(updateCommand, cancellationToken);
                }
            }
            string productRejected = await GetProductRejectedAsync(customerId, cancellationToken);
            if (!string.IsNullOrEmpty(orderMissing) || !string.IsNullOrEmpty(productRejected))
            {
                SendMailCommand sendMailCommand = new SendMailCommand
                {
                    CustomerId = customerId,
                    OrderMissing = orderMissing,
                    ProductRejected = productRejected,
                    CustomerCode = customerCode
                };
                await SendMailAsync(sendMailCommand, cancellationToken);
            }
            await repository.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
        private async Task<int> GetBurstGlobalIdForProductAsync(string productCode, int customerId, CancellationToken cancellationToken)
        {
            var burstGlobalId = await repository.GetQuery<BurstGlobal>()
                .Where(x=>x.CustomerId == customerId 
                && x.ProductCode == productCode 
                && x.State == 0).Select(x=>x.BurstGlobalId).FirstOrDefaultAsync(cancellationToken);
            return burstGlobalId == 0 ? -1 : burstGlobalId;
        }
        private async Task<string> GetBurstGlobalOrderNumberAsync(int burstGlobalId, CancellationToken cancellationToken)
        {
            return await repository.GetQuery<BurstGlobal>().Where(x=>x.BurstGlobalId  == burstGlobalId).Select(x=>x.OrderNumber).FirstOrDefaultAsync(cancellationToken)?? "";
        }
        public async Task UpdateOrderDateTrieAsync(int customerId, string orderNumber, bool saveChanges, CancellationToken cancellationToken)
        {
            Order? order = await repository.GetQuery<Order>().Where(x => x.CustomerId == customerId && x.OrderNumber == orderNumber).FirstOrDefaultAsync(cancellationToken);
            if (order != null)
            {
                order.SortDate = DateTime.Now;
                await repository.UpdateAsync(order, saveChanges, cancellationToken: cancellationToken);
            }
        }
        private async Task UpdateBurstGlobalStateByIdAsync(int burstGlobalId, int state, CancellationToken cancellationToken)
        {
            BurstGlobal? burstGlobal = await repository.GetQuery<BurstGlobal>().Where(x=>x.BurstGlobalId == burstGlobalId).FirstOrDefaultAsync(cancellationToken);
            if(burstGlobal != null)
            {
                burstGlobal.State = state;
                await repository.UpdateAsync<BurstGlobal>(burstGlobal, saveChanges: false, cancellationToken: cancellationToken);
            }
        }
        private async Task<int> GetBurstRetailForProductAsync(string productCode, int customerId, CancellationToken cancellationToken)
        {
            var burstRetailId = await repository.GetQuery<Burst>().
                Join(repository.GetQuery<BurstRetail>(), x=>x.BurstId, y=>y.BurstId, (x, y) => new {Burst = x, BurstRetail = y})
                .Where(a=>a.BurstRetail.ProductCode == productCode 
                && a.BurstRetail.SortedInitialQuantity < a.BurstRetail.Quantity 
                && a.Burst.State == "10"
                && a.Burst.CustomerId == customerId && a.Burst.BoxNumber != null).Select(x=>x.BurstRetail.BurstRetailId).FirstOrDefaultAsync(cancellationToken);
            return burstRetailId == 0 ? -1 : burstRetailId;
        }
        private async Task CreateSortingInitialAsync(int customerId, string productCode, int burstId, string login, CancellationToken cancellationToken)
        {
            SortingInitial sortingInitial = new SortingInitial
            {
                CustomerId = customerId,
                ProductCode = int.Parse(productCode),
                BurstId = burstId == 0 ? null : burstId,
                Login = login,
                SortingInitialTime = DateTime.Now,
            };
            await repository.AddAsync<SortingInitial>(sortingInitial, saveChanges: false, cancellationToken: cancellationToken);
        }
        private async Task<int> GetBurstForBurstRetailAsync(int burstRetailId, CancellationToken cancellationToken)
        {
            return await repository.GetQuery<BurstRetail>().Where(x=>x.BurstRetailId == burstRetailId).Select(x=>x.BurstId).FirstOrDefaultAsync(cancellationToken);
        }
        private async Task AddSortedInitialQuantityToProductOfBurstAsync(int burstRetailId, CancellationToken cancellationToken)
        {
            BurstRetail? burstRetail = await repository.GetQuery<BurstRetail>().Where(x=>x.BurstRetailId == burstRetailId).FirstOrDefaultAsync(cancellationToken);
            if(burstRetail != null)
            {
                burstRetail.SortedQuantity += 1;
                await repository.UpdateAsync<BurstRetail>(burstRetail, saveChanges: false, cancellationToken: cancellationToken);
            }
        }
        private async Task<string> GetBoxNumberOfBurstAsync(int burstId, CancellationToken cancellationToken)
        {
            return await repository.GetQuery<Burst>().Where(x=>x.BurstId == burstId).Select(x=>x.BoxNumber).FirstOrDefaultAsync(cancellationToken)?? "";
        }
        private async Task<List<string>> GetOrderBlockedNumbersAsync(int customerId, CancellationToken cancellationToken)
        {
            return await repository.GetQuery<Order>().Where(x=>x.CustomerId == customerId && x.StateCode == "101").Select(x=>x.OrderNumber).ToListAsync(cancellationToken);
        }
        private async Task<List<int>> GetBurstOpenedAsync(int customerId, CancellationToken cancellationToken)
        {
            return await repository.GetQuery<Burst>().Where(x=>x.State == "10" && x.CustomerId == customerId).Select(x=>x.BurstId).ToListAsync(cancellationToken);
        }
        private async Task<List<string>> GetOrderNumberOfBurstAsync(int burstId, CancellationToken cancellationToken)
        {
            return await repository.GetQuery<BurstRetail>().Where(x => x.BurstId == burstId).OrderBy(x => x.OrderNumber).Select(x => x.OrderNumber).ToListAsync(cancellationToken);
        }
        private async Task<List<PreTriResults.ProductFoundResult>> GetProductFoundAsync(int burstId, string orderNumber, CancellationToken cancellationToken)
        {
            return await repository.GetQuery<BurstRetail>()
                .Where(x=>x.BurstId == burstId 
                && x.OrderNumber == orderNumber)
                .Select(x => new PreTriResults.ProductFoundResult
                {
                    ProductCode = x.ProductCode,
                    SortedInitialQuantity = x.SortedInitialQuantity
                }).ToListAsync(cancellationToken);
        }
        private async Task UpdateOrderLineReservedQuantityAsync(UpdateOrderLineReservedQuantityCommand command, CancellationToken cancellationToken)
        {
            OrderLine? orderLine = await repository.GetQuery<OrderLine>()
                .Where(x=>x.CustomerId == command.CustomerId
                && x.ProductCode == command.ProductCode
                && x.OrderNumber == command.OrderNumber).FirstOrDefaultAsync(cancellationToken);
            if(orderLine != null)
            {
                orderLine.CurrentQuantity = command.SortedInitialQuantity;
                await repository.UpdateAsync<OrderLine>(orderLine, saveChanges: false, cancellationToken: cancellationToken);
            }
        }
        private async Task<List<string>> GetOrderNumberNotCompleteAsync(int burstId, CancellationToken cancellationToken)
        {
            return await repository.GetQuery<BurstRetail>()
                .Where(x=>x.BurstId == burstId)
                .GroupBy(x=>x.OrderNumber)
                .Where(a=>a.Sum(b=>b.SortedInitialQuantity) != a.Sum(b=>b.Quantity))
                .Select(x=>x.Key).ToListAsync(cancellationToken);
        }
        private async Task<string> GetProductMissingAsync(int burstId, string orderNumber, CancellationToken cancellationToken)
        {
            var temp = await repository.GetQuery<BurstRetail>()
                .Where(x=>x.BurstId == burstId && x.OrderNumber == orderNumber)
                .Select(x=> new GetProductMissingResult
                { 
                    ProductCode = x.ProductCode!,
                    QuantityMissing = x.Quantity - x.SortedInitialQuantity
                }).FirstOrDefaultAsync(cancellationToken);

            return orderNumber + ";" + temp?.ProductCode + ";" + temp?.QuantityMissing.ToString();
        }
        private async Task DeleteOrderNotCompleteInBurstAsync(int burstId, string orderNumber, CancellationToken cancellationToken)
        {
            BurstRetail? burstRetail = await repository.GetQuery<BurstRetail>().Where(x=>x.BurstId == burstId && x.OrderNumber == orderNumber).FirstOrDefaultAsync(cancellationToken);
            if(burstRetail != null)
            {
                await repository.RemoveAsync<BurstRetail>(burstRetail, saveChanges: false, cancellationToken: cancellationToken);
            }
        }
        private async Task HangeStateOrderNotCompleteofBurstAsync(int customerId, string orderNumber, CancellationToken cancellationToken)
        {
            Order? order = await repository.GetQuery<Order>().Where(x=>x.OrderNumber == orderNumber && x.CustomerId == customerId).FirstOrDefaultAsync(cancellationToken);
            if(order != null)
            {
                order.StateCode = "10";
                await repository.UpdateAsync<Order>(order, saveChanges: false, cancellationToken);
            }
        }
        private async Task<int> GetCountOrderNumberOfBurstAsync(int burstId, CancellationToken cancellationToken)
        {
            return await repository.GetQuery<BurstRetail>().Where(x=>x.BurstId == burstId).CountAsync(cancellationToken);
        }
        public async Task UpdateBurstStateAsync(int burstId, string state, string login, bool saveChanges, CancellationToken cancellationToken)
        {
            Burst? burst = await repository.GetQuery<Burst>().Where(x=>x.BurstId == burstId).FirstOrDefaultAsync(cancellationToken);
            if(burst != null)
            {
                burst.State = state;
                burst.PickingStart = DateTime.Now;
                burst.PickingLogin = login;
                await repository.UpdateAsync<Burst>(burst, saveChanges, cancellationToken);
            }
        }
        private async Task<List<GetBurstGlobalAllStateResult>> GetBurstGlobalAllStateAsync(int customerId, CancellationToken cancellationToken)
        {
            return await repository.GetQuery<BurstGlobal>()
                .Where(x=>x.CustomerId == customerId && (x.State == 0 || x.State == 1))
                .Select(x=> new GetBurstGlobalAllStateResult
                {
                    BurstGlobalId = x.BurstGlobalId,
                    OrderNumber = x.OrderNumber,
                    ProductCode = x.ProductCode!,
                    State = x.State
                }).ToListAsync(cancellationToken);
        }
        private async Task<string> GetMonoProductMissingAsync(int customerId, string orderNumber, CancellationToken cancellationToken)
        {
            string? productCode = await repository.GetQuery<BurstGlobal>()
                    .Where(x=>x.CustomerId == customerId && x.OrderNumber == orderNumber)
                    .Select(x=>x.ProductCode)
                    .FirstOrDefaultAsync(cancellationToken);
            return orderNumber + ";" + productCode + ";1";
        }
        private async Task ChangeStateOrderNotCompleteofBurst(int customerId, string orderNumber, CancellationToken cancellationToken)
        {
            Order? order = await repository.GetQuery<Order>().Where(x=>x.OrderNumber == orderNumber && x.CustomerId == customerId).FirstOrDefaultAsync(cancellationToken);
            if(order != null)
            {
                order.StateCode = "10";
                await repository.UpdateAsync<Order>(order, saveChanges: false, cancellationToken);
            }
        }
        private async Task<string> GetProductRejectedAsync(int customerId, CancellationToken cancellationToken)
        {
            var sortingInitial = await repository.GetQuery<SortingInitial>()
                .Where(x=>x.BurstId != null 
                && x.SortingInitialTime >= DateTime.Today 
                && x.CustomerId == customerId)
                .GroupBy(x=>x.ProductCode)
                .Select(a=> new GetProductRejectedResult
                {
                    ProductCode = a.Key,
                    Count = a.Count()
                }).FirstOrDefaultAsync(cancellationToken);
            return sortingInitial?.ProductCode + ";" + sortingInitial?.Count.ToString() + "\r\n";

        }
        private async Task SendMailAsync(SendMailCommand command, CancellationToken cancellationToken)
        {
            string mailClient = await GetCustomerMailAsync(command.CustomerId, cancellationToken);

            if (!string.IsNullOrEmpty(mailClient))
            {
                var sb = new StringBuilder();

                sb.AppendLine("Bonjour,<br><br>");
                sb.AppendLine("Veuillez trouver ci-dessous la liste des commandes qui n'ont pas pu être traitées du fait du manque de certains produits dans votre envoi.<br>");
                sb.AppendLine("Merci de renvoyer les produits correspondants à ces commandes et de les débloquer par les flux EDI ou par l'interface Crossdesk.com.<br><br>");

                if (!string.IsNullOrEmpty(command.OrderMissing))
                {
                    sb.AppendLine("<b>Commandes impactées :</b><br>");
                    sb.AppendLine("<pre>Commande;Produit;Besoin<br>");
                    sb.AppendLine(command.OrderMissing.Replace("\r\n", "<br>"));
                    sb.AppendLine("</pre><br>");
                }

                if (!string.IsNullOrEmpty(command.ProductRejected))
                {
                    sb.AppendLine("<b>Liste des produits rejetés lors du prétri :</b><br><br>");
                    sb.AppendLine("<pre>Produit;Quantité<br>");
                    sb.AppendLine(command.ProductRejected.Replace("\r\n", "<br>"));
                    sb.AppendLine("</pre><br>");
                }

                sb.AppendLine("Cordialement,<br>");
                sb.AppendLine("L'équipe Crosslog.<br><br>");
                sb.AppendLine("<i>Ce mail est généré automatiquement, merci de ne pas y répondre.</i><br>");

                string body = sb.ToString();

                var mailRequest = new MailRequest
                {
                    ToEmails = new List<string> { mailClient },
                    CCEmails = new List<string> { "service.client@crosslog.fr" },
                    Subject = $"[{command.CustomerCode}] Commandes bloquées suite à produits manquants",
                    Body = body,
                };

                await mailService.SendEmailAsync(mailRequest);
            }
        }
        private async Task<string> GetCustomerMailAsync(int customerId, CancellationToken cancellationToken)
        {
            return await repository.GetQuery<Customer>().Where(x=>x.CustomerId == customerId).Select(x=>x.CustomerMail).FirstOrDefaultAsync(cancellationToken) ??"";
        }
    }
}
