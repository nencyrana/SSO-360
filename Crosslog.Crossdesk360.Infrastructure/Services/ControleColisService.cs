using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.ControleColis.AffectTemporaryPack;
using Crosslog.Crossdesk360.Application.Features.ControleColis.GetControlPack;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Models;
using Crosslog.Crossdesk360.Domain.Shared;
using Microsoft.EntityFrameworkCore;
using static Crosslog.Crossdesk360.Domain.Shared.AppConsts;

namespace Crosslog.Crossdesk360.Infrastructure.Services
{
    public class ControleColisService(IGlobalCustomerRepository repository,
        IGlobalCustomerService globalCustomerService,
        ICustomExceptionService customExceptionService,
        IToolsService toolsService,
        IUserContext userContext) : IControleColisService
    {
        public async Task<GetControlPackResult> GetControlPackAsync(string boxNumber, string productCode, CancellationToken cancellationToken = default)
        {
            ControlPackResult controlPackResult = new ControlPackResult();

            OrderBox? orderbox = await repository.GetQuery<OrderBox>()
                .Where(x => x.BoxNumber == boxNumber && x.State == 0)
                .FirstOrDefaultAsync(cancellationToken);
            if (orderbox == null)
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.BinNotFoundOrAlreadyPacked, cancellationToken);
            }
            controlPackResult.CustomerId = orderbox.CustomerId;
            controlPackResult.OrderNumber = orderbox.OrderNumber;

            List<TemporaryPack> temporaryPack = await repository
                .GetQuery<TemporaryPack>()
                .Where(tp => tp.CustomerId == controlPackResult.CustomerId &&
                             tp.OrderNumber == controlPackResult.OrderNumber)
                .ToListAsync(cancellationToken);

            if (temporaryPack.Count == 0)
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.NoParcelsForOrder, cancellationToken);

            controlPackResult.TemporaryPacks = temporaryPack;

            controlPackResult.TemporaryPackRetails = await GetTemporaryPackRetailsAsync(controlPackResult.CustomerId, controlPackResult.OrderNumber, cancellationToken);
            controlPackResult.OrderRetails = await GetControlOrderRetailsAsync(controlPackResult.CustomerId, controlPackResult.OrderNumber, cancellationToken);
            Order? order = await repository.GetQuery<Order>()
                .Where(o => o.CustomerId == orderbox.CustomerId && o.OrderNumber == orderbox.OrderNumber)
                .FirstOrDefaultAsync(cancellationToken);

            Dictionary<string, string> paramValues = await globalCustomerService.GetParametersValueAsync(
                orderbox.CustomerId,
                $"{ControleColisConsts.CONTROL_EXPEDITION_BTOB},{ControleColisConsts.CONTROLE_EXPEDITION}",
                cancellationToken,
                order?.OrderNature?.ToString()
            );

            controlPackResult.ControlBtoB = paramValues.TryGetValue(ControleColisConsts.CONTROL_EXPEDITION_BTOB, out var btob) && btob == "1";
            controlPackResult.ControlType = paramValues.TryGetValue(ControleColisConsts.CONTROLE_EXPEDITION, out var type) ? type : string.Empty;

            return new GetControlPackResult
            {
                ControlPack = controlPackResult,
                ProductCode = !string.IsNullOrEmpty(productCode) ? await GetProductCodeAsync(productCode, cancellationToken: cancellationToken) : string.Empty
            };
        }

        public async Task<string> UpdateControlPackAsync(ControlPackResult controlPack, bool global, string productCode, bool isDatabind = false, CancellationToken cancellationToken = default)
        {
            await repository.ExecuteInTransactionAsync(async () =>
            {
                // LOAD ALL existing TemporaryPacks
                List<TemporaryPack> existingPacks = await repository.GetQuery<TemporaryPack>()
                .Where(tp => tp.CustomerId == controlPack.CustomerId &&
                             tp.OrderNumber == controlPack.OrderNumber)
                .ToListAsync(cancellationToken);

                Dictionary<int, TemporaryPack> existingPackMap = existingPacks.ToDictionary(p => p.TemporaryPackId);

                List<TemporaryPack> incomingPacks = controlPack.TemporaryPacks;
                HashSet<int> incomingPackIds = incomingPacks.Select(p => p.TemporaryPackId).ToHashSet();

                // DELETE packs that no longer exist in input
                List<int> idsToDelete = existingPacks
                    .Where(p => !incomingPackIds.Contains(p.TemporaryPackId))
                    .Select(p => p.TemporaryPackId)
                    .ToList();

                if (idsToDelete.Count > 0)
                {
                    await repository.GetQuery<TemporaryPack>()
                        .Where(tp => idsToDelete.Contains(tp.TemporaryPackId))
                        .ExecuteDeleteAsync(cancellationToken);
                }

                // Temp lists for bulk insert
                List<TemporaryPack> newTemporaryPacks = new List<TemporaryPack>();
                List<TemporaryPackRetail> newTemporaryPackRetails = new List<TemporaryPackRetail>();

                // UPDATE or COLLECT new TemporaryPacks for AddRange
                foreach (TemporaryPack incoming in incomingPacks)
                {
                    if (existingPackMap.TryGetValue(incoming.TemporaryPackId, out var existing))
                    {
                        existing.Weight = incoming.Weight;
                    }
                    else
                    {
                        newTemporaryPacks.Add(incoming);
                    }
                }

                if (newTemporaryPacks.Count > 0)
                    await repository.AddRangeAsync(newTemporaryPacks, false, cancellationToken: cancellationToken);

                // DELETE ALL retail lines for all packs
                List<int> allIncomingPackIds = incomingPackIds.ToList();

                await repository.GetQuery<TemporaryPackRetail>()
                    .Where(r => allIncomingPackIds.Contains(r.TemporaryPackId))
                    .ExecuteDeleteAsync(cancellationToken);

                // BULK add new retail rows
                List<TemporaryPackRetail> incomingRetailRows = controlPack.TemporaryPackRetails;

                foreach (TemporaryPackRetail retail in incomingRetailRows)
                {
                    newTemporaryPackRetails.Add(new TemporaryPackRetail
                    {
                        TemporaryPackId = retail.TemporaryPackId,
                        ProductCode = retail.ProductCode,
                        Quantity = retail.Quantity
                    });
                }

                if (newTemporaryPackRetails.Count > 0)
                    await repository.AddRangeAsync(newTemporaryPackRetails, false, cancellationToken: cancellationToken);

                if (global)
                {
                    await repository.GetQuery<OrderBox>()
                        .Where(o => o.CustomerId == controlPack.CustomerId &&
                                    o.OrderNumber == controlPack.OrderNumber)
                        .ExecuteUpdateAsync(s => s.SetProperty(o => o.ControlState, 1),
                            cancellationToken);
                }
                await repository.SaveChangesAsync(cancellationToken);
            }, cancellationToken);

            if (isDatabind)
            {
                return await GetProductCodeAsync(productCode, cancellationToken: cancellationToken);
            }
            else return string.Empty;
        }

        public async Task<string> GetProductCodeAsync(string productCode, bool throwExceptionIfNotFound = true, CancellationToken cancellationToken = default)
        {
            int customerId = userContext.CustomerId;
            string productCodeFromGs1 = await toolsService.ReadProductCodeAsync(customerId, productCode, cancellationToken);

            List<Product> productInformation = new List<Product>
            {
                new Product
                {
                    CustomerId = customerId,
                    ProductCode = productCodeFromGs1
                }
            };

            List<string> productCodeInternal = await toolsService.GetProductCodesAsync(productInformation, cancellationToken);
            if (throwExceptionIfNotFound && string.IsNullOrEmpty(productCodeInternal.FirstOrDefault()))
            {
                Dictionary<string, string> errorParams = new Dictionary<string, string> { { "{productCode}", productCode } };
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ProductCodeUnknownWithValue, errorParams, cancellationToken);
            }
            return productCodeInternal.FirstOrDefault()!;
        }

        public async Task<AffectTemporaryPackResult> AffectTemporaryPackAsync(AffectTemporaryPackCommand command, CancellationToken cancellationToken)
        {
            TemporaryPack? temporaryPack = await repository
                .GetQuery<TemporaryPack>()
                .Where(tp => tp.TemporaryPackId == command.TemporaryPackId)
                .FirstOrDefaultAsync(cancellationToken);

            if (temporaryPack == null)
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.BinNotFoundOrAlreadyPacked, cancellationToken);

            if (!string.IsNullOrEmpty(temporaryPack.OrderNumber))
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ParcelIdAlreadyUsed, cancellationToken);

            string login = await globalCustomerService.GetCurrentUserLoginAsync(cancellationToken);
            temporaryPack.CreatedDate = DateTime.Now;
            temporaryPack.CustomerId = userContext.CustomerId;
            temporaryPack.Login = login;
            temporaryPack.OrderNumber = command.OrderNumber;
            temporaryPack.PackNumber = command.PackNumber;

            await repository.UpdateAsync(temporaryPack, cancellationToken: cancellationToken);

            return new AffectTemporaryPackResult
            {
                TemporaryPack = temporaryPack,
                ProductCode = !string.IsNullOrEmpty(command.ProductCode) ? await GetProductCodeAsync(command.ProductCode, cancellationToken: cancellationToken) : string.Empty
            };
        }

        private async Task<List<TemporaryPackRetail>> GetTemporaryPackRetailsAsync(int customerId, string orderNumber, CancellationToken cancellationToken)
        {
            return await repository.GetQuery<TemporaryPackRetail>()
                 .Where(r => r.TemporaryPack.CustomerId == customerId
                             && r.TemporaryPack.OrderNumber == orderNumber)
                 .ToListAsync(cancellationToken);
        }

        private async Task<List<ControlPackResult.OrderRetail>> GetControlOrderRetailsAsync(int customerId, string orderNumber, CancellationToken cancellationToken)
        {
            return await repository
               .GetQuery<OrderLine>()
               .Where(ol => ol.CustomerId == customerId && ol.OrderNumber == orderNumber)
               .Join(
                   repository.GetQuery<Product>(),
                   ol => ol.ProductId,
                   p => p.ProductId,
                   (ol, p) => new { ol, p }
               )
               .Where(x => x.p.Type == 'P')
               .Select(x => new ControlPackResult.OrderRetail
               {
                   ProductId = x.p.ProductId,
                   ProductCode = x.p.ProductCode ?? string.Empty,
                   ProductWeight = x.p.Weight ?? 0,
                   BarCode = x.p.BarCode ?? string.Empty,
                   ProductName = x.p.ProductName ?? string.Empty,
                   Model = x.p.Model ?? string.Empty,
                   Size = x.p.Size ?? string.Empty,
                   Color = x.p.Color ?? string.Empty,
                   TotalQuantity = x.ol.Quantity ?? 0
               }).ToListAsync(cancellationToken);
        }
    }
}
