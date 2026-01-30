using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Order.GetOrders;
using Crosslog.Crossdesk360.Application.Features.Toolbar.GlobalOrderSearch;
using Crosslog.Crossdesk360.Domain.EFQueryResults;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Helpers;
using Crosslog.Crossdesk360.Domain.Models;
using Crosslog.Crossdesk360.Domain.RequestModels.PreparationAutoRequestModels;
using Crosslog.Crossdesk360.Domain.Results;
using Crosslog.Crossdesk360.Domain.SqlQueries;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Text;

namespace Crosslog.Crossdesk360.Infrastructure.Services
{
    public class ToolsService(IGlobalCustomerRepository repository, IGlobalCustomerService globalCustomerService, ICustomExceptionService customExceptionService) : IToolsService
    {
        public async Task<Tuple<string, string>> HaveLockRecordAsync(HaveLockRecordRequest request, CancellationToken cancellationToken)
        {
            string alreadyLockingLogin = string.Empty;
            RecordLock? recordLockEntity = await GetLockRecordAsync(request.CustomerId, request.LockType, request.Identifiant, request.Login, cancellationToken);
            if (recordLockEntity == null)
                return new Tuple<string, string>(String.Empty, alreadyLockingLogin);
            alreadyLockingLogin = recordLockEntity.Login;
            if (!string.Equals(recordLockEntity.Login, request.Login, StringComparison.OrdinalIgnoreCase))
            {
                if (recordLockEntity.CreatedDate.AddMinutes(request.Delay) > DateTime.Now)
                {
                    return new Tuple<string, string>(recordLockEntity.Login, alreadyLockingLogin);
                }
                else
                {
                    await UnLockRecordAsync(request.CustomerId, request.LockType, request.Identifiant, cancellationToken);
                }
            }
            else if (string.IsNullOrEmpty(request.Login))
            {
                if (recordLockEntity.CreatedDate.AddMinutes(request.Delay) > DateTime.Now)
                {
                    return new Tuple<string, string>("tous les utilisateurs", alreadyLockingLogin);
                }
                else
                {
                    await UnLockRecordAsync(request.CustomerId, request.LockType, request.Identifiant, cancellationToken);
                }
            }

            return new Tuple<string, string>(string.Empty, alreadyLockingLogin);
        }

        public async Task<RecordLock?> GetLockRecordAsync(int customerId, string lockType, string? identifiant, string login = "¤NoUser¤", CancellationToken cancellationToken = default)
        {
            IQueryable<RecordLock> query = repository.GetQuery<RecordLock>();
            query = query.Where(rl => rl.CustomerId == customerId && rl.Type == lockType);
            if (string.IsNullOrEmpty(identifiant))
            {
                query = query.Where(rl => rl.Identifiant == null);
            }
            else
            {
                query = query.Where(rl => rl.Identifiant == identifiant);
            }
            return await query.Select(rl => new RecordLock
            {
                Login = rl.Login,
                CreatedDate = rl.CreatedDate
            }).FirstOrDefaultAsync(cancellationToken);
        }

        public async Task UnLockRecordAsync(int customerId, string lockType, string? identifiant, CancellationToken cancellationToken)
        {
            IQueryable<RecordLock> query = repository.GetQuery<RecordLock>()
                .Where(rl => rl.CustomerId == customerId && rl.Type == lockType);

            if (string.IsNullOrEmpty(identifiant))
                query = query.Where(rl => rl.Identifiant == null);
            else
                query = query.Where(rl => rl.Identifiant == identifiant);

            await query.ExecuteDeleteAsync(cancellationToken);
        }

        public async Task<string> GetProductCodeAsync(int customerId, string productCode, CancellationToken ctx)
        {
            string productCodeFromGs1 = await ReadProductCodeAsync(customerId, productCode, ctx);
            List<Product> productInformations = new List<Product>
                {
                    new Product
                    {
                        CustomerId = customerId,
                        ProductCode = productCodeFromGs1
                    }
                };
            return (await GetProductCodesAsync(productInformations, ctx)).FirstOrDefault() ?? string.Empty;
        }

        public async Task<List<Product>> GetProductionInformationByCodeAsync(int customerId, string productCode, CancellationToken cancellationToken = default)
        {
            List<Product> productInformations = await repository
                           .GetQuery<Product>()
                           .Where(x => x.CustomerId == customerId && x.ProductCode == productCode)
                           .Select(x => new Product
                           {
                               ProductId = x.ProductId,
                               CustomerId = x.CustomerId,
                               ProductCode = x.ProductCode
                           })
                           .ToListAsync(cancellationToken);
            return productInformations;
        }

        public async Task<List<string>> GetProductCodesAsync(List<Product> productsInformations, CancellationToken cancellationToken = default)
        {
            string sqlQuery = string.Format(null, CompositeFormat.Parse(ManageReturnQueries.SQL_PRODUCTCODE_GET), string.Join(" union all ", productsInformations.Select(x => $" select {x.CustomerId} pCustomerId, '{SqlQueryTools.EscapeString(x.ProductCode!)}' pProductCode ").Distinct()));
            List<GetProductCodesEFQueryResult> result = await repository.GetSqlQuery<GetProductCodesEFQueryResult>(sqlQuery).ToListAsync(cancellationToken);
            return result.Select(x => x.ProductCode).ToList();
        }

        public async Task<string> ReadProductCodeAsync(int customerId, string productCode, CancellationToken ctx = default)
        {
            ProductInformationsInGS1Result productInformationsInGS1Result = await TryReadGs1Product(customerId, productCode, ctx: ctx);
            ProductInformationsInGS1 productInformationsInGS1 = productInformationsInGS1Result.ProductInformationsInGS1;
            if (productInformationsInGS1 != null && productInformationsInGS1.IsValidGs1)
            {
                productCode = productInformationsInGS1.ProductBarCode;
            }

            return productCode;
        }

        public async Task<ProductInformationsInGS1Result> TryReadGs1Product(int customerId,
            string txtProductCode = "",
            string txtLotCode = "",
            string txtLotDate = "",
            CancellationToken ctx = default)
        {
            ProductInformationsInGS1 productInformationsInGS1 = new ProductInformationsInGS1();
            string GS1TreatementCode = "3";
            if (customerId > 0)
            {
                GS1TreatementCode = await globalCustomerService.GetParameterValueAsync(customerId, "reference_gs1_treatment_code", ctx);
            }
            switch (GS1TreatementCode)
            {
                case "1":
                    if (!string.IsNullOrEmpty(txtLotCode))
                    {
                        txtLotCode = txtLotCode.Replace("]C1", string.Empty, StringComparison.InvariantCulture);

                        if (txtLotCode.Length == 29 || txtLotCode.Length == 30)
                        {
                            productInformationsInGS1.BatchNumber = txtLotCode.Substring(18);
                        }
                        else if (txtLotCode.Length == 37 || txtLotCode.Length == 38)
                        {
                            int year = int.Parse(txtLotCode.AsSpan(18, 2), CultureInfo.InvariantCulture);
                            int month = int.Parse(txtLotCode.AsSpan(20, 2), CultureInfo.InvariantCulture);
                            int day = int.Parse(txtLotCode.AsSpan(22, 2), CultureInfo.InvariantCulture);
                            productInformationsInGS1.BatchNumber = txtLotCode.Substring(26);
                            productInformationsInGS1.BestBeforeDate = new DateTime(year, month, day);

                        }
                    }
                    break;
                case "2":
                    txtProductCode = txtProductCode.Replace("]C1", string.Empty, StringComparison.InvariantCulture);

                    if (txtProductCode.Length > 18 && txtProductCode.Substring(0, 3) == "010" && txtProductCode.Substring(16, 2) == "10")
                    {
                        productInformationsInGS1.ProductBarCode = txtProductCode.Substring(3, 13);
                        productInformationsInGS1.IsValidGs1 = true;
                    }

                    if (!string.IsNullOrEmpty(txtLotDate))
                    {
                        if (txtLotDate.Length >= 6)
                        {
                            productInformationsInGS1.BestBeforeDate = DateTime.ParseExact(txtLotDate[^6..], "ddMMyy", CultureInfo.InvariantCulture);
                            productInformationsInGS1.IsValidGs1 = true;
                        }
                        else
                        {
                            throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.IncorrectBarcodeScan, ctx);
                        }
                    }

                    if (!string.IsNullOrEmpty(txtLotCode))
                    {
                        if (txtLotCode.Length >= 23)
                        {
                            productInformationsInGS1.ProductBarCode = txtProductCode.Substring(3, 13);
                            string lotCode = txtLotCode.Substring(0, txtLotCode.Length - 5);
                            productInformationsInGS1.BatchNumber = lotCode.Substring(18);
                            productInformationsInGS1.IsValidGs1 = true;
                        }
                        else
                        {
                            productInformationsInGS1.BatchNumber = txtLotCode;
                        }
                    }
                    break;

                case "3":
                    string anycode = txtProductCode;
                    if (string.IsNullOrEmpty(anycode))
                    {
                        anycode = txtLotCode;
                    }
                    if (string.IsNullOrEmpty(anycode))
                    {
                        anycode = txtLotDate;
                    }
                    productInformationsInGS1 = ProductInformationsInGS1.ParseGs1Barcode(anycode);
                    break;
            }

            return new ProductInformationsInGS1Result
            {
                ProductInformationsInGS1 = productInformationsInGS1,
                LotCode = txtLotCode,
                ProductCode = txtProductCode,
                LotDate = txtLotDate
            };
        }

        public async Task CreateLogAsync(int customerId, int type, int action, string entityCode, int state, string message, string entityXml, string login)
        {
            Trace trace = new Trace()
            {
                CustomerId = customerId,
                Type = type,
                Action = action,
                Code = entityCode,
                State = state,
                Message = message,
                Content = entityXml,
                CreatedLogin = login,
                Error = state,
            };
            await repository.AddAsync<Trace>(trace);
        }

        public async Task<Trace?> GetTheLastTraceByInformationsAsync(Trace trace, CancellationToken ctx = default)
        => await repository.GetQuery<Trace>().AsNoTracking()
           .FirstOrDefaultAsync(x => x.CustomerId == trace.CustomerId
           && x.Code == trace.Code && x.Action == trace.Action
           && x.State == trace.State && x.Type == trace.Type, ctx);


        public async Task<ProductResult> GetProductInformationAsync(int customerId, string productCode, CancellationToken cancellationToken = default)
        {
            ProductResult? product = await repository.GetQuery<Product>()
               .Where(p => p.CustomerId == customerId && p.ProductCode == productCode)
               .Select(p => new ProductResult
               {
                   ProductId = p.ProductId,
                   ProductCode = p.ProductCode ?? string.Empty,
                   Quantity = (p.Quantity) - (p.ReservedQuantity),
                   QuantityReserve = p.ReservedQuantity,
                   QuantityReceipt = p.ReceiptQuantity,
                   QuantityRebut = p.RubbishQuantity,
                   SecurityQuantity = p.SecurityQuantity,
                   PreparationInstruction = p.PreparationInstruction,
                   UnitPriceTTC = p.UnitPriceIncludingTva ?? 0,
                   CodeTVA = p.TvaCode,
                   BarCode = p.BarCode ?? string.Empty,
                   Title = p.ProductName ?? string.Empty,
                   ProductType = p.Type.ToString(),
                   Nature = p.Nature.ToString(),
                   HaveLot = p.LotManaged == 1,
                   Weight = p.CalculatedWeight > 0 ? p.CalculatedWeight : p.Weight > 0 ? p.Weight : 0,
                   ProductTypeCategory = p.CategoryTypeCode.ToString(CultureInfo.InvariantCulture),
                   Family = p.Family,
                   CustomsNomenclature = p.CustomsNomenclature,
                   OriginCountry = p.OriginCountry
               })
               .FirstOrDefaultAsync(cancellationToken);
            return product!;
        }


        public Task<MappingImportResult?> GetMappingAsync(int mappingImportId, CancellationToken ctx = default)
        => repository.GetQuery<MappingImport>().Where(x => x.MappingImportId == mappingImportId)
                .Select(x => new MappingImportResult
                {
                    MappingImportId = x.MappingImportId,
                    Name = x.Name,
                    Separator = x.Separator,
                    Default = x.Default
                })
                .FirstOrDefaultAsync(ctx);

        public async Task<List<MappingImportRetailResult>> GetMappingRetailAsync(int mappingImportId, CancellationToken ctx = default)
        {
            IQueryable<MappingImportRetailResult> query = from mir in repository.GetQuery<MappingImportRetail>()
                                                          join mf in repository.GetQuery<MappingField>()
                                                          on mir.MappingFieldId equals mf.MappingFieldId
                                                          where mir.MappingImportId == mappingImportId
                                                          orderby mir.FieldNumber
                                                          select new MappingImportRetailResult
                                                          {
                                                              MappingFieldId = mir.MappingFieldId,
                                                              FieldNumber = mir.FieldNumber,
                                                              Name = mf.Name,
                                                              DefaultValue = mir.DefaultValue ?? string.Empty,
                                                              Internal = mf.Internal
                                                          };

            return await query.ToListAsync(ctx);
        }

        public async Task<List<MappingImportCarrierResult>> GetMappingCarrierAsync(int customerId, int mappingImportId, CancellationToken ctx = default)
        {
            IQueryable<MappingImportCarrierResult> query = from mic in repository.GetQuery<MappingImportCarrier>()
                                                           join cs in repository.GetQuery<CarrierService>()
                                                           on mic.CarrierCode equals cs.Code
                                                           where cs.CustomerId == customerId && mic.MappingImportId == mappingImportId
                                                           orderby cs.Code
                                                           select new MappingImportCarrierResult
                                                           {
                                                               CarrierCode = cs.Code,
                                                               Code = mic.Code,
                                                               Name = cs.Code + " - " + cs.ServiceName
                                                           };

            return await query.ToListAsync(ctx);
        }

        public async Task<int> GetCounterAsync(int? warehouseId, int? customerId, string code, bool increment, CancellationToken cancellationToken = default)
        {
            Counter? counter = await repository.GetQuery<Counter>().Where(c => c.Code == code &&
                      (warehouseId == null ? c.WarehouseId == null : c.WarehouseId == warehouseId) &&
                      (customerId == null ? c.CustomerId == null : c.CustomerId == customerId))
           .FirstOrDefaultAsync(cancellationToken);

            if (counter == null)
                return 0;

            if (increment)
            {
                counter.Value++;
                await repository.UpdateAsync(counter, cancellationToken: cancellationToken);
            }
            return counter.Value;
        }

        public async Task<string> GetMailAddressAsync(string login, CancellationToken cancellationToken)
        => await repository.GetQuery<AuthenticationUser>()
                .Where(x => x.Login == login)
                .Select(x => x.Email)
                .FirstOrDefaultAsync(cancellationToken) ?? string.Empty;

        public async Task<List<int>> GetCustomersIdOfWarehouseAsync(int warehouseId, bool internalCustomers, int? customerGroupId = null, CancellationToken cancellationToken = default)
        {
            IQueryable<Domain.Models.Customer> query = repository.GetQuery<Domain.Models.Customer>().Where(c => c.WarehouseId == warehouseId && c.IsActive == 1);

            if (internalCustomers)
            {
                query = query.Where(c => c.Type != 1);
            }

            if (customerGroupId.HasValue)
            {
                query = query.Where(c =>
                    c.CustomerGroupCustomers.Any(cgc =>
                        cgc.CustomerGroupId == customerGroupId &&
                        cgc.CustomerGroup.CustomerGroupTypeId == 2));
            }

            return await query.OrderBy(c => c.Code).Select(c => new { c.CustomerId, c.Code }).Distinct().OrderBy(x => x.Code).Select(x => x.CustomerId)
                   .ToListAsync(cancellationToken);
        }

        public async Task<int?> GetInvoiceNumberAsync(int customerId, string orderNumber, CancellationToken cancellationToken)
        {
            var order = await repository.GetQuery<Order>().Where(o => o.CustomerId == customerId && o.OrderNumber == orderNumber).Select(o => new { o.CustomerBillNumber })
                .FirstOrDefaultAsync(cancellationToken);

            if (order == null || order.CustomerBillNumber == null)
            {
                Dictionary<string, string> errorParams = new Dictionary<string, string> { { "[0]", orderNumber } };
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.NoInvoiceAssociatedWithOrder, errorParams, cancellationToken);
            }

            return order!.CustomerBillNumber;
        }

        public async Task<string?> GetOrderNatureForPrinterDocumentsAsync(int customerId, string orderNumber, CancellationToken cancellationToken = default)
        {
            char? orderNature = await repository.GetQuery<Order>().Where(o => o.CustomerId == customerId && o.OrderNumber == orderNumber).Select(o => o.OrderNature)
                .FirstOrDefaultAsync(cancellationToken);

            return orderNature.ToString();
        }

        public async Task<List<string>> GetOrderPackNumbersAsync(int customerId, string orderNumber, CancellationToken cancellationToken = default)
         => await repository.GetQuery<Domain.Models.Pack>()
           .Where(p => p.CustomerId == customerId && p.OrderNumber == orderNumber)
           .Select(p => p.PackNumber).ToListAsync(cancellationToken);


        public async Task<List<GlobalOrderSearchResult>> GlobalOrderSearchAsync(GlobalOrderSearchQuery request, CancellationToken cancellationToken)
        {
            SqlBuilder sqlBuilder;
            if (request.OrderSearchBy == OrderSearchBy.OrderNumber)
                sqlBuilder = OrderQueries.GetGlobalOrderSearchByOrderNumberSQL(request.Number);
            else sqlBuilder = OrderQueries.GetGlobalOrderSearchByTrackingNumberSQL(request.Number);

            List<GlobalOrderSearchResult> orders = await repository.GetSqlQuery<GlobalOrderSearchResult>(sqlBuilder.ToSql(), sqlBuilder.GetMySqlParams())
                             .ToListAsync(cancellationToken);
            return orders;
        }

        public async Task<string> ReadLotDateAsync(int customerId, string lotDate, CancellationToken cancellationToken)
        {
            ProductInformationsInGS1Result productInformationsInGS1Result = await TryReadGs1Product(customerId, ctx: cancellationToken);
            if (productInformationsInGS1Result.ProductInformationsInGS1 != null &&
                productInformationsInGS1Result.ProductInformationsInGS1.IsValidGs1 &&
                productInformationsInGS1Result.ProductInformationsInGS1.BestBeforeDate.HasValue)
            {
                lotDate = productInformationsInGS1Result.ProductInformationsInGS1.BestBeforeDate.Value.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
            }
            return lotDate;
        }

        public async Task<string?> GetProductTypeAsync(int customerId, string productCode, CancellationToken cancellationToken)
        => await repository.GetQuery<Product>()
                .Where(p => p.CustomerId == customerId && p.ProductCode == productCode)
                .Select(p => p.Type.ToString())
                .FirstOrDefaultAsync(cancellationToken);

        public async Task<ReadLotCodeResult> ReadLotCodeAsync(int customerId, string lotCode, string lotDate, CancellationToken cancellationToken)
        {
            ProductInformationsInGS1Result productInformationsInGS1Result = await TryReadGs1Product(customerId, ctx: cancellationToken);
            if (productInformationsInGS1Result != null && productInformationsInGS1Result.ProductInformationsInGS1 != null && productInformationsInGS1Result.ProductInformationsInGS1.IsValidGs1)
            {
                lotCode = productInformationsInGS1Result.ProductInformationsInGS1.BatchNumber;
                if (productInformationsInGS1Result.ProductInformationsInGS1.BestBeforeDate.HasValue)
                {
                    lotDate = productInformationsInGS1Result.ProductInformationsInGS1.BestBeforeDate.Value.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                }
            }
            return new ReadLotCodeResult
            {
                LotCode = lotCode,
                LotDate = lotDate
            };
        }

        public async Task<string> GetPackagingInstructionAsync(int customerId, int presentPackageType, CancellationToken cancellationToken)
        {
            string? description = await repository
                .GetQuery<PackagingInstruction>()
                .Where(p =>
                    p.CustomerId == customerId &&
                    p.Code == presentPackageType)
                .Select(p => p.Description)
                .FirstOrDefaultAsync(cancellationToken);

            return description ?? string.Empty;
        }

        public async Task<PackagingInstruction?> IsThereAPackagingInstructionForProductInOrderAsync(int customerId, string orderNumber, CancellationToken cancellationToken = default)
        {
            return await (from ol in repository.GetQuery<OrderLine>()
                          join popi in repository.GetQuery<ProductInOrderPackagingInstruction>()
                              on ol.ProductId equals popi.ProductId
                          join pi in repository.GetQuery<PackagingInstruction>()
                              on popi.PackagingInstructionId equals pi.PackagingInstructionId
                          where ol.CustomerId == customerId
                                && ol.OrderNumber == orderNumber
                          orderby pi.PackagingInstructionId descending
                          select pi)
            .FirstOrDefaultAsync(cancellationToken);
        }
    }
}
