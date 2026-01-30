#region Using Directives
using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.OrderServices;
using Crosslog.Crossdesk360.Application.Features.Incidents.AddClaimEvent;
using Crosslog.Crossdesk360.Application.Features.Incidents.CreateInvoiceRetailScheduled;
using Crosslog.Crossdesk360.Application.Features.Incidents.EditPackageList;
using Crosslog.Crossdesk360.Application.Features.Incidents.GetClaimList;
using Crosslog.Crossdesk360.Application.Features.Incidents.GetClaimsForCustomer;
using Crosslog.Crossdesk360.Application.Features.Incidents.LoadLitige;
using Crosslog.Crossdesk360.Application.Features.Incidents.UpdateClaimDestinataire;
using Crosslog.Crossdesk360.Application.Features.Incidents.UpdateLitigeState;
using Crosslog.Crossdesk360.Application.Features.Order.CreateLitige;
using Crosslog.Crossdesk360.Application.Features.Order.GetOrderLines;
using Crosslog.Crossdesk360.Application.Features.Order.GetOrders;
using Crosslog.Crossdesk360.Application.Features.Parcel.Finish;
using Crosslog.Crossdesk360.Application.SqlQueryBuilders;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.EFQueryResults;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Models;
using Crosslog.Crossdesk360.Domain.RequestModels;
using Crosslog.Crossdesk360.Domain.Results;
using Crosslog.Crossdesk360.Infrastructure.SqlQueries;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;
using System.Globalization;
using System.Text;
using static Crosslog.Crossdesk360.Application.Features.Order.GetOrders.GetOrdersResult;
using static Crosslog.Crossdesk360.Domain.Results.BillingResult;
#endregion

namespace Crosslog.Crossdesk360.Infrastructure.Services
{
    public class IncidentService(
        IGlobalCustomerRepository repository,
        IGlobalCustomerService globalCustomerService,
        IUserContext userContext,
        IMailService mailService,
        IOrderService orderService,
        ICustomExceptionService customExceptionService,
        IQuickAccessService quickAccessService,
        IToolsService toolsService,
        IExpeditionService expeditionService,
        IReturnService returnService,
        IPackService packService,
        IOrderSharedService orderSharedService) : IIncidentService
    {
        public async Task<List<StandardListResult>> GetClaimListAsync(GetClaimListQuery query, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrEmpty(query.TreatmentCode))
                return new List<StandardListResult>();

            List<string> treatmentCodes = query.TreatmentCode
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(tc => tc.Trim().ToUpperInvariant())
                .ToList();

            List<StandardListResult> claimStates = await repository
                .GetQuery<ClaimState>()
                .Where(cs => treatmentCodes.Contains(cs.TreatmentCode.ToUpper()))
                .OrderBy(cs => cs.Label)
                .Select(cs => new StandardListResult
                {
                    Id = cs.Code.ToString(CultureInfo.InvariantCulture),
                    Label = cs.Label
                })
                .ToListAsync(cancellationToken);

            return claimStates;
        }

        public async Task<ClaimResult?> GetClaimByIdAsync(int claimId, CancellationToken ctx)
        {
            ClaimEFQyeryResults? claimEFQyeryResults = await repository.GetSqlQuery<ClaimEFQyeryResults>(IncidentsQueries.SQL_CLAIM_GET, new MySqlParameter("ClaimId", claimId)).FirstOrDefaultAsync(ctx);
            ClaimResult claimResult = MapClaimEFQyeryResultsToClaimResult(claimEFQyeryResults);
            return claimResult;
        }
        public static ClaimResult MapClaimEFQyeryResultsToClaimResult(ClaimEFQyeryResults? claimEFQyeryResults)
        {
            ClaimResult claim = new ClaimResult();
            if (claimEFQyeryResults == null)
            {
                return null;
            }
            claim.ClaimId = claimEFQyeryResults.ClaimId ?? 0;
            claim.CustomerId = claimEFQyeryResults.CustomerId ?? 0;
            claim.BrandId = claimEFQyeryResults.BrandId ?? 0;
            claim.Comment = claimEFQyeryResults.Comment ?? string.Empty;
            claim.CreatedDate = claimEFQyeryResults.CreatedDate ?? DateTime.UtcNow;
            claim.CreatedLogin = claimEFQyeryResults.Login ?? string.Empty;
            claim.OrderNumber = claimEFQyeryResults.OrderNumber ?? string.Empty;
            claim.State = claimEFQyeryResults.StateCode?.ToString(CultureInfo.InvariantCulture) ?? string.Empty;
            claim.NatureName = claimEFQyeryResults.NatureName ?? string.Empty;
            claim.BrandName = claimEFQyeryResults.BrandName ?? string.Empty;
            claim.NatureCode = claimEFQyeryResults.NatureCode ?? string.Empty;
            claim.GlobalState = claimEFQyeryResults.State ?? 0;
            claim.ZipCode = claimEFQyeryResults.ZipCode ?? string.Empty;
            claim.LastName = claimEFQyeryResults.LastName ?? string.Empty;
            claim.PackNumber = claimEFQyeryResults.PackNumber ?? string.Empty;
            claim.CarrieInvoiceId = claimEFQyeryResults.CarrierInvoiceId ?? claim.CarrieInvoiceId;
            claim.CustomerInvoiceId = claimEFQyeryResults.CustomerInvoiceId ?? claim.CustomerInvoiceId;
            claim.ClaimRecipientId = claimEFQyeryResults.ClaimRecipientId ?? claim.ClaimRecipientId;
            claim.OwnerAuthenticationUserId = claimEFQyeryResults.OwnerAuthenticationUserId ?? claim.OwnerAuthenticationUserId;
            claim.ClaimCategoryId = claimEFQyeryResults.ClaimCategoryId ?? claim.ClaimCategoryId;
            if (!string.IsNullOrEmpty(claimEFQyeryResults.ClaimCategoryLabel))
                claim.ClaimCategoryLabel = claimEFQyeryResults.ClaimCategoryLabel;

            if (!string.IsNullOrEmpty(claimEFQyeryResults.ExternalReference))
                claim.ExternalReference = claimEFQyeryResults.ExternalReference;

            return claim;
        }

        public async Task<LoadLitigeResult> LoadLitigeAsync(string? claim, CancellationToken ctx = default)
        {
            int customerId = userContext.CustomerId;
            ClaimResult? claimResult = await GetClaimAsync(int.Parse(claim!, CultureInfo.InvariantCulture), ctx);
            List<DocumentGridResult> ddlFacture = GetOrderDocumentsQuery(customerId, claimResult!.OrderNumber);

            IQueryable<ClaimRecipient> claimRecipients = repository.GetQuery<ClaimRecipient>();

            List<ItemListResult> ddlDestinataire;
            List<ItemListResult> ddlAffectation = new();

            List<ClaimRecipient> recipientsForCustomer = await claimRecipients.Where(x => x.CustomerId == customerId).ToListAsync(ctx);
            if (recipientsForCustomer.Count > 0)
            {
                List<ClaimRecipient> brandRecipients = recipientsForCustomer.Where(x => x.BrandId == claimResult.BrandId).OrderBy(x => x.Label).ToList();
                if (brandRecipients.Count > 0)
                {
                    ddlDestinataire = brandRecipients.Select(x => new ItemListResult
                    {
                        Id = x.ClaimRecipientId.ToString(CultureInfo.InvariantCulture),
                        Label = x.Label
                    }).ToList();
                }
                else
                {
                    ddlDestinataire = recipientsForCustomer.Where(x => x.BrandId == null).OrderBy(x => x.Label)
                    .Select(x => new ItemListResult
                    {
                        Id = x.ClaimRecipientId.ToString(CultureInfo.InvariantCulture),
                        Label = x.Label ?? ""
                    }).ToList();
                }
            }
            else
            {
                ddlDestinataire = await claimRecipients.Where(x => x.CustomerId == null).OrderBy(x => x.Label)
                    .Select(x => new ItemListResult
                    {
                        Id = x.ClaimRecipientId.ToString(CultureInfo.InvariantCulture),
                        Label = x.Label
                    }).ToListAsync(ctx);

            }

            string? selectedDestinataireId = null;
            if (claimResult.ClaimRecipientId != 0)
            {
                selectedDestinataireId = claimResult.ClaimRecipientId.ToString(CultureInfo.InvariantCulture);
                ddlAffectation = await repository.GetSqlQuery<ItemListResult>(IncidentsQueries.SQL_CLAIMUSER_GET,
                    new MySqlParameter("@ClaimRecipientId", claimResult.ClaimRecipientId))
                    .ToListAsync(ctx);

                ddlAffectation.Insert(0, new ItemListResult { Id = "0", Label = "" });
            }

            ItemListResult? selectedRecipient = ddlDestinataire.FirstOrDefault(x => x.Id == selectedDestinataireId);
            if (selectedRecipient != null && selectedRecipient.Label.ToUpper(CultureInfo.InvariantCulture).Contains("CROSSLOG", StringComparison.InvariantCultureIgnoreCase))
            {
                ddlAffectation = new();
                ddlAffectation.Add(new ItemListResult { Id = "0", Label = "Service Client CrossLog" });

            }
            List<StandardListResult> claimState = await GetClaimListAsync(new GetClaimListQuery { TreatmentCode = "ETT,CLO,INI" }, ctx);
            List<StandardListResult> ddlClaimState = claimState.Where(x => x.Id != "10").Where(x => x.Id != "6").Where(x => x.Id != "5").OrderBy(x => x.Label).ToList();

            List<StandardListResult> ddlStateManual = await GetClaimListAsync(new GetClaimListQuery { TreatmentCode = "CLO" }, ctx);

            List<ItemListResult> ddlInternalState = await repository.GetQuery<ClaimCategory>()
                               .Select(c => new ItemListResult
                               {
                                   Id = c.ClaimCategoryId.ToString(CultureInfo.InvariantCulture),
                                   Label = c.Label
                               })
                               .ToListAsync(ctx);

            LoadLitigeResult result = new LoadLitigeResult
            {
                claimResult = claimResult,
                ddlDestinataire = ddlDestinataire,
                ddlAffectation = ddlAffectation,
                ddlInternalState = ddlInternalState,
                ddlClaimState = ddlClaimState,
                ddlFacture = ddlFacture,
                ddlStateManual = ddlStateManual,
            };
            return result;
        }
        
        public async Task<List<ItemListResult>> LoadReportAsync(int customerId, CancellationToken cancellationToken = default)
        {
            UserInfoResult? authUser = await globalCustomerService.GetCurrentUserAsync(cancellationToken);
            int authenticationUserId = authUser?.AuthenticationUserId ?? 8753;
            string sql;
            List<MySqlParameter> sqlParams = new List<MySqlParameter> { new MySqlParameter("CustomerId", customerId) };
            List<int> userBrands = await repository.GetQuery<AuthenticationUserBrand>()
                .Where(ub => ub.AuthenticationUserId == authenticationUserId)
                .Select(ub => ub.BrandId)
                .ToListAsync(cancellationToken);

            if (userBrands.Count == 0)
            {
                sql = IncidentsQueries.SQL_TOPPAGE_CLAIM_GET;
            }
            else
            {
                sql = IncidentsQueries.SQL_TOPPAGE_BRANDFILTERED_CLAIM_GET;
                sqlParams.Add(new MySqlParameter("AuthenticationUserId", authenticationUserId));
            }

            List<ItemListResult> claimReport = await repository
                .GetSqlQuery<ToppageClaimQueryResult>(sql, sqlParams.ToArray())
                .Select(r => new ItemListResult
                {
                    Id = r.State.ToString(CultureInfo.InvariantCulture),
                    Label = r.Total.ToString(CultureInfo.InvariantCulture)
                })
                .ToListAsync(cancellationToken);

            return claimReport;
        }

        public async Task<List<ClaimByStateResult>> GetClaimsForCustomerAndStateAsync(int customerId, int state, CancellationToken cancellationToken = default)
        {
            string getOldestCommentClaim = await globalCustomerService.GetParameterValueAsync(customerId, "get_oldest_comment_claim", cancellationToken);

            var builder = new ClaimByStateSqlQueryBuilder(customerId, state, getOldestCommentClaim);
            (string sql, List<MySqlParameter> parameters) = builder.Build();

            List<ClaimByStateResult> claimByStateResults = await repository.GetSqlQuery<ClaimByStateResult>(
                sql,
               parameters.ToArray())
            .ToListAsync(cancellationToken);
            return claimByStateResults.Where(x => !x.State.Equals("Cloturé", StringComparison.OrdinalIgnoreCase)).ToList();
        }
        
        public async Task<List<ClaimForCustomersEFQueryResult>> GetClaimsForCustomerAsync(GetClaimsForCustomerQuery query, CancellationToken ctx = default)
        {
            int customerId = userContext.CustomerId;
            string getOldestCommentClaim = await globalCustomerService.GetParameterValueAsync(customerId, "get_oldest_comment_claim", ctx);

            ClaimForCustomerSqlQueryBuilder builder = new ClaimForCustomerSqlQueryBuilder(query, customerId, getOldestCommentClaim);
            (string sql, List<MySqlParameter> parameters) = builder.Build();

            List<ClaimForCustomersEFQueryResult> claimEntities = await repository
                .GetSqlQuery<ClaimForCustomersEFQueryResult>(sql, parameters.ToArray())
                .ToListAsync(ctx);

            UserInfoResult? authUser = await globalCustomerService.GetCurrentUserAsync(ctx);
            List<int> userBrands = await repository.GetQuery<AuthenticationUserBrand>()
                .Where(ub => ub.AuthenticationUserId == authUser!.AuthenticationUserId)
                .Select(ub => ub.BrandId)
                .ToListAsync(cancellationToken: ctx);

            if (userBrands.Count > 0)
            {
                return claimEntities.Where(c => c.BrandId.HasValue && userBrands.Contains(c.BrandId.Value)).ToList();
            }
            return claimEntities;
        }

        public async Task SaveInvoiceClaimDocumentAsync(string claimId, string orderNumber, string documentOriginalId, IFormFile file, CancellationToken ctx = default)
        {
            string documentId = !string.IsNullOrEmpty(documentOriginalId) ? new Guid(documentOriginalId).ToString() : Guid.NewGuid().ToString();
            if (!int.TryParse(claimId, NumberStyles.Integer, CultureInfo.InvariantCulture, out var id))
            {
                return;
            }

            Claim? claim = await repository.GetQuery<Claim>()
                .FirstOrDefaultAsync(c => c.ClaimId == id, ctx);

            if (claim != null)
            {
                claim.CustomerInvoiceId = documentId.ToString(System.Globalization.CultureInfo.InvariantCulture);
                await repository.UpdateAsync(claim, cancellationToken: ctx);
            }
        }
        
        public async Task SendInvoiceEmailAsync(int claimId, string orderNumber, string customerName, CancellationToken ctx = default)
        {
            string content;
            ClaimResult? claimResult;
            string? mailCustomer = await (
                from claim in repository.GetQuery<Claim>()
                join user in repository.GetQuery<AuthenticationUser>()
                    on claim.Login equals user.Login
                where claim.ClaimId == claimId
                select user.Email
            ).FirstOrDefaultAsync(ctx);

            if (!string.IsNullOrEmpty(mailCustomer))
            {
                claimResult = await GetClaimAsync(claimId, ctx);
                if (claimResult == null)
                {
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ClaimNotFound, ctx);
                }
                content = "Bonjour,\r\n\r\nAfin de pouvoir traiter votre demande, merci de nous faire parvenir la facture relative au litige n°" + claimId + " sur la commande n°" + orderNumber;
                content += "\r\n\r\nCordialement,\r\n\r\nLe service client CrossLog.";

                MailRequest mailRequest = new MailRequest
                {
                    ToEmails = new List<string> { mailCustomer },
                    Subject = "Suivi litige commande" + orderNumber,
                    Body = content,
                    Attachments = new List<IFormFile>()
                };
                await mailService.SendEmailAsync(mailRequest);
            }
            else
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.EmailNotFoundForCustomer, ctx);
            }
        }

        public async Task AddClaimReminderAsync(int claimId, DateTime reminderDate, string reminderComment, CancellationToken ctx = default)
        {
            UserInfoResult? user = await globalCustomerService.GetCurrentUserAsync(ctx);
            ClaimReminder reminder = new ClaimReminder
            {
                ClaimId = claimId,
                AuthenticationUserId = user!.AuthenticationUserId,
                Comment = reminderComment,
                CreatedDate = DateTime.UtcNow,
                ReminderDate = reminderDate
            };

            await repository.AddAsync<ClaimReminder>(reminder, cancellationToken: ctx);
        }
        
        public async Task<List<ClaimRetailResult>> GetClaimRetailsAsync(int claimId, CancellationToken cancellationToken = default)
        {
            List<ClaimRetailResult> result = await (
                from cr in repository.GetQuery<ClaimRetail>()
                    .Where(cr => cr.ClaimId == claimId)
                    .AsNoTracking()
                join p in repository.GetQuery<Domain.Models.Pack>()
                    .AsNoTracking()
                    on cr.PackId equals p.PackId
                orderby cr.PackId
                select new ClaimRetailResult
                {
                    ClaimId = cr.ClaimId,
                    ClaimRetailId = cr.ClaimRetailId,
                    PackId = cr.PackId,
                    DeclaredAmount = cr.DeclaredAmount,
                    AcceptedAmount = cr.AcceptedAmount,
                    TrackingNumber = p.TrackingNumber,
                    PackNumber = p.PackNumber
                }
            ).ToListAsync(cancellationToken);

            return result;
        }

        public async Task<EditPackageListResult> GetEditPackageListAsync(int claimId, string claimMature, string orderNumber, CancellationToken ctx)
        {
            int customerId = userContext.CustomerId;
            List<ClaimRetailResult> claimRetails = await GetClaimRetailsAsync(claimId, ctx);
            List<ClaimRetailResult> claimReturnRetails = await GetClaimReturnRetailsAsync(claimId, ctx);
            List<PackResult> returnPacks = await expeditionService.GetReturnPacksAsync(customerId, orderNumber, ctx);
            List<PackResult> packs = await packService.GetOrderPacksAsync(orderNumber, customerId, ctx) ?? new List<PackResult>();

            List<PackResult> allPacks = returnPacks.Concat(packs).ToList();

            GetOrdersResult? customerOrderResult = await orderSharedService.GetOrderRetailAsync(
                new Application.Features.Order.GetByOrderNumber.GetByOrderNumberQuery { OrderNumber = orderNumber }, ctx);

            customerOrderResult!.Lines = await orderSharedService.GetOrderLinesAsync(
                new GetOrderLinesQuery { OrderNumber = orderNumber }, ctx);

            List<string> packNumbers = allPacks.Select(p => p.PackNumber).ToList();

            var packRetailList = await repository
                .GetQuery<PackRetail>()
                .Where(p => p.CustomerId == customerId && packNumbers.Contains(p.PackNumber))
                .Select(x => new { x.PackNumber, x.ProductCode, x.Quantity })
                .ToListAsync(ctx);

            var packRetailGroups = packRetailList
                .GroupBy(x => x.PackNumber)
                .ToDictionary(g => g.Key, g => g.ToList());

            Dictionary<string, OrderLineResult> lineDict = customerOrderResult.Lines?.ToDictionary(line => line.Code) ?? new Dictionary<string, Application.Features.Order.GetOrders.GetOrdersResult.OrderLineResult>();

            foreach (PackResult? pack in allPacks)
            {
                if (packRetailGroups.TryGetValue(pack.PackNumber, out var packRetails))
                {
                    foreach (var retail in packRetails)
                    {
                        if (lineDict.TryGetValue(retail.ProductCode, out OrderLineResult? line))
                        {
                            pack.PackAmount += line.UnitPriceTTC * retail.Quantity;
                        }
                    }
                }
            }

            return new EditPackageListResult
            {
                ClaimRetails = claimRetails,
                ClaimReturnRetails = claimReturnRetails,
                ClaimRetailUpdate = allPacks
            };
        }

        public async Task<Result> AddClaimEventAsync(AddClaimEventCommand command, CancellationToken cancellationToken = default)
        {
            int customerId = userContext.CustomerId;
            string userName = userContext.UserName;
            string customerCode = await returnService.GetCustomerCodeByIdAsync(customerId);
            List<ClaimNature> natureLitiges = await repository.GetQuery<ClaimNature>().ToListAsync(cancellationToken);
            await orderService.CreateLitigeEventAsync(customerId, command.ClaimId, command.StateCode, userName, command.Comment, "80", string.Empty, cancellationToken);
            await RecClaimCustomerUpdateAsync(command.ClaimId, command.Origine, command.Comment, command.GlobalState, command.StateCode, cancellationToken);
            if (command.GlobalState == 3)
            {
                if (natureLitiges.FirstOrDefault(x => x.Code == command.TypeLitige)?.CustomerId == null)
                {
                    await quickAccessService.UpdateOrderStateAsync(customerId, command.OrderNumber, "90", cancellationToken);
                    await quickAccessService.CreateOrderEventAsync(new CreateOrderEventCommand
                    {
                        OrderNumber = command.OrderNumber,
                        EventCode = "30",
                        Comment = command.Comment,
                        OrderState = "90",
                        LockCode = "0"

                    }, true, cancellationToken);
                }
                if (natureLitiges.FirstOrDefault(x => x.Code == command.TypeLitige)?.CustomerId != null)
                {
                    ClaimNature? claimNature = await repository.GetQuery<ClaimNature>().FirstOrDefaultAsync(x => x.Code == command.TypeLitige, cancellationToken);

                    if (claimNature?.CustomerId != null)
                    {
                        Order? order = await repository.GetQuery<Order>().FirstOrDefaultAsync(o => o.CustomerId == customerId && o.OrderNumber == command.OrderNumber, cancellationToken);

                        if (order != null)
                        {
                            int typeMessage = (command.GlobalState == 3) ? 2 : 1;

                            AuthenticationUser? author = await repository.GetQuery<AuthenticationUser>().FirstOrDefaultAsync(a => a.Login == command.Login, cancellationToken);
                            Claim? claim = await repository.GetQuery<Claim>().FirstOrDefaultAsync(c => c.ClaimId == command.ClaimId, cancellationToken);
                            await orderService.SendClaimPersonalizedMailAsync(new SendClaimMailRequest { MessageType = typeMessage, TypeLitige = command.TypeLitige, AuthorLogin = command.Login, AuthorEmail = author?.Email ?? string.Empty, Comment = command.Comment, LitigeNumber = command.ClaimId, ExternalReference = claim?.ExternalReference ?? string.Empty, Order = order, LitigeState = "", DestinationEmail = "", CustomerId = customerId, ClaimNature = claimNature, CustomerCode = customerCode }, cancellationToken);
                        }
                    }
                }
            }
            return Result.Success();
        }
      
        public async Task<Result> UpdateClaimDestinataireAsync(UpdateClaimDestinataireCommand command, CancellationToken cancellationToken = default)
        {
            Claim? claim = await repository.GetQuery<Claim>().FirstOrDefaultAsync(c => c.ClaimId == command.ClaimId, cancellationToken);
            if (claim == null)
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ClaimNotFound, cancellationToken);
            }
            string customerCode = await returnService.GetCustomerCodeByIdAsync(claim!.CustomerId);
            claim.ClaimRecipientId = command.DestinataireId;

            await repository.UpdateAsync<Claim>(claim, cancellationToken: cancellationToken);

            Order? order = await repository.GetQuery<Order>()
                .FirstOrDefaultAsync(o =>
                    o.OrderNumber == claim.OrderNumber &&
                    o.CustomerId == claim.CustomerId,
                    cancellationToken);

            if (order == null)
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.OrderNotFound, cancellationToken);
            }

            ClaimRecipient? recipient = await repository.GetQuery<ClaimRecipient>()
                .FirstOrDefaultAsync(r => r.ClaimRecipientId == command.DestinataireId, cancellationToken);

            if (recipient == null)
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.NotFound, new Dictionary<string, string> { { "{name}", "claimRecipient" } }, cancellationToken);
            }

            await orderService.SendClaimPersonalizedMailAsync(new SendClaimMailRequest { MessageType = 8, TypeLitige = claim.NatureCode, AuthorLogin = claim.Login, AuthorEmail = string.Empty, Comment = claim.Comment ?? string.Empty, LitigeNumber = claim.ClaimId, ExternalReference = claim.ExternalReference ?? string.Empty, Order = order!, LitigeState = string.Empty, DestinationEmail = recipient!.Email, CustomerId = claim.CustomerId, CustomerCode = customerCode }, cancellationToken);
            return Result.Success();
        }

        public async Task<Result> CreateInvoiceRetailScheduledAsync(CreateInvoiceRetailScheduledCommand command, CancellationToken cancellationToken = default)
        {
            int customerId = userContext.CustomerId;
            string customerCode = await returnService.GetCustomerCodeByIdAsync(customerId);
            string username = userContext.UserName;
            string server = "Prod";

            Dictionary<string, List<string>> errorMap = new Dictionary<string, List<string>>();
            Result finalResult = Result.Success();

            foreach (CreateInvoiceRetailScheduledModal item in command.CreateInvoiceRetailScheduledModals)
            {
                if (string.IsNullOrWhiteSpace(item.Description))
                {
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.DescriptionObligatory, cancellationToken);
                }

                bool shipment = item.TypeHP?.ToUpper(CultureInfo.InvariantCulture).Contains("SHIPMENT", StringComparison.InvariantCultureIgnoreCase) == true;

                try
                {
                    Result result = await quickAccessService.WsBillingCreateInvoiceRetailScheduledAsync(
                        item.SurchargeCode,
                        shipment,
                        username,
                        item.Description ?? String.Empty,
                        item.OrderNumber,
                        item.Price,
                        server,
                        customerId,
                        customerCode,
                        cancellationToken
                    );

                    if (!result.IsSuccess)
                    {
                        if (!errorMap.ContainsKey(item.OrderNumber))
                            errorMap[item.OrderNumber] = new List<string>();

                        errorMap[item.OrderNumber].Add(result.Error.Description);
                    }
                }
                catch (Exception ex)
                {
                    if (!errorMap.ContainsKey(item.OrderNumber))
                        errorMap[item.OrderNumber] = new List<string>();

                    errorMap[item.OrderNumber].Add(ex.Message);
                }
            }

            if (errorMap.Count > 0)
            {
                List<string> formattedErrors = errorMap
                    .Select(kvp => $"Order {kvp.Key}: {string.Join(" , ", kvp.Value)}")
                    .ToList();

                string errorMessage = string.Join(" , ", formattedErrors);

                throw await customExceptionService.ThrowCustomExceptionAsync(
                    ClientErrors.InvoiceRetailScheduledError,
                    new Dictionary<string, string> { { "{error}", errorMessage } },
                    cancellationToken
                );
            }

            return finalResult;
        }

        public async Task<Result> UpdateLitigeStateAsync(UpdateLitigeStateCommand command, CancellationToken cancellationToken = default)
        {
            int customerId = userContext.CustomerId;
            string login = userContext.UserName;
            string customerCode = await returnService.GetCustomerCodeByIdAsync(customerId);
            string stateTreatmentCode = await GetTreatmentCodeAsync(command!.ClaimStateCode, cancellationToken);
            string treatmentLogin = string.Empty;

            if (command.Origine == 3)
            {
                treatmentLogin = userContext.UserName;
            }

            if (string.IsNullOrEmpty(stateTreatmentCode))
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.UnknownDisputeStatus, new Dictionary<string, string> { { "{name}", "claimRecipient" } }, cancellationToken);
            }
            int state = 0;
            string[] listClaimWaitingPayment = new string[] { "4", "5", "6", "7", "8", "9", "10", "18", "16", "17" };
            if (listClaimWaitingPayment.Contains(command.ClaimStateCode))
            {
                state = 3;
            }
            string[] listClaimRefused = new string[] { "13", "14" };
            if (listClaimRefused.Contains(command.ClaimStateCode))
            {
                state = 4;
            }
            string[] listClaimInvestigation = new string[] { "2", "12", "15" };
            if (listClaimInvestigation.Contains(command.ClaimStateCode))
            {
                state = 2;
            }
            if (command.OnHold == 1)
            {
                state = 1;
            }
            await UpdateClaimAsync(command.ClaimNumber, command.Comment, command.ClaimStateCode, command.Designation, command.Responsability, command.ChargesShipping, command.ChargesPacking, command.ChargesReturn, command.ChargesGiftPacking, command.ChargesProductsType, command.ChargesProductsAmount, command.HorsDelais, command.Origine, treatmentLogin, state, cancellationToken);
            if (stateTreatmentCode == "CLO")
            {
                await quickAccessService.UpdateOrderStateAsync(customerId, command.OrderNumber, "90", cancellationToken);
                await quickAccessService.CreateOrderEventAsync(new CreateOrderEventCommand { OrderNumber = command.OrderNumber, EventCode = "30", Comment = command.Comment, OrderState = "90", LockCode = "0" }, true, cancellationToken);
            }
            string orderState = await orderService.GetOrderStateAsync(customerId, command.OrderNumber, cancellationToken);
            await orderService.CreateLitigeEventAsync(customerId, int.Parse(command.ClaimNumber, CultureInfo.InvariantCulture), command.ClaimStateCode, login, command.Comment, orderState, "", cancellationToken);
            if (command.ClaimRetailResult != null && command.ClaimRetailResult.Count > 0 && command.Responsability == 2)
            {
                await UpdateCarrierClaimAsync(customerId, int.Parse(command.ClaimNumber, CultureInfo.InvariantCulture), command.OrderNumber, command.ClaimRetailResult, customerCode, cancellationToken);
            }
            if (command.Responsability == 2 && command.ClaimStateCode is "7" or "9")
            {
                command.ClaimStateCode = "16";
                await UpdateClaimAsync(command.ClaimNumber, command.Comment, command.ClaimStateCode, command.Designation, command.Responsability, command.ChargesShipping, command.ChargesPacking, command.ChargesReturn, command.ChargesGiftPacking, command.ChargesProductsType, command.ChargesProductsAmount, command.HorsDelais, command.Origine, treatmentLogin, state, cancellationToken);
                await orderService.CreateLitigeEventAsync(customerId, int.Parse(command.ClaimNumber, CultureInfo.InvariantCulture), command.ClaimStateCode, login, "Dossier transmis", orderState, "", cancellationToken);
            }
            if (command.ClaimStateCode == "17")
            {
                await CreateCompensationCarrierResponsabilityAsync(login, command.ClaimRetailResult, customerId, customerCode, cancellationToken);
            }
            if (command.ClaimRetailResult != null && command.ClaimRetailResult.Count > 0 && command.Responsability == 2)
            {
                await CreateInvoiceCarrierAndSendAsync(command.OrderNumber, customerId, command.ClaimNumber, login, cancellationToken);
            }
            string litigeLabel = await GetLitigeLabelAsync(command.ClaimStateCode, cancellationToken);
            ClaimResult? claim = await GetClaimByIdAsync(int.Parse(command.ClaimNumber, CultureInfo.InvariantCulture), cancellationToken);
            string loginMail = await toolsService.GetMailAddressAsync(claim?.Login!, cancellationToken);
            string mailLitigeCC = string.Empty;
            List<ClaimNature> claimNatures = await repository.GetQuery<ClaimNature>().ToListAsync(cancellationToken);
            ClaimNature? claimNature = claimNatures.Find(x => x.Code == command.TypeLitige);

            if (claimNature?.CustomerId != null)
            {
                Order? order = await repository.GetQuery<Order>()
                          .AsNoTracking()
                          .FirstOrDefaultAsync(x => x.CustomerId == customerId && x.OrderNumber == command.OrderNumber, cancellationToken);
                if (order == null)
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.OrderNotFound, cancellationToken);

                order!.Language ??= "";

                int typeMessage = stateTreatmentCode == "CLO" ? 2 : 1;
                var mailRequest = new SendClaimMailRequest
                {
                    MessageType = typeMessage,
                    TypeLitige = command.TypeLitige,
                    AuthorLogin = claim!.Login,
                    AuthorEmail = loginMail,
                    Comment = command.Comment,
                    LitigeNumber = int.Parse(command.ClaimNumber, CultureInfo.InvariantCulture),
                    ExternalReference = claim.ExternalReference,
                    Order = order,
                    LitigeState = litigeLabel,
                    DestinationEmail = string.Empty,
                    CustomerId = customerId,
                    ClaimNature = claimNature,
                    CustomerCode = customerCode
                };
                await orderService.SendClaimPersonalizedMailAsync(mailRequest, cancellationToken);
            }
            else
            {
                try
                {
                    string cc = await globalCustomerService.GetParameterValueAsync(customerId, "mail_reponse_copie_litige", cancellationToken);
                    if (!string.IsNullOrEmpty(cc.Trim()))
                    {
                        mailLitigeCC = cc.Trim();
                    }
                }
                catch
                {
                    mailLitigeCC = "service.client@crosslog.fr";
                }
                if (!string.IsNullOrEmpty(loginMail))
                {
                    List<Domain.Models.Pack> packs = await repository.GetQuery<Domain.Models.Pack>()
                        .AsNoTracking()
                        .Where(x => x.OrderNumber == command.OrderNumber && x.CustomerId == customerId)
                        .ToListAsync(cancellationToken);
                    var emailBodyBuilder = new StringBuilder();

                    emailBodyBuilder.Append("<div style='font-family:Calibri,Arial;font-size:13px;'>");
                    emailBodyBuilder.Append("Bonjour,<br><br>");
                    emailBodyBuilder.AppendFormat(CultureInfo.InvariantCulture,
                        "Le litige n°{0} sur la commande n°{1} pour le client {2} a évolué.<br><br>",
                        command.ClaimNumber,
                        command.OrderNumber,
                        login
                    );
                    emailBodyBuilder.Append("<b>Pour les colis : </b><br>");
                    foreach (var pack in packs)
                    {
                        emailBodyBuilder.Append(pack.TrackingNumber)
                                        .Append("<br>");
                    }
                    emailBodyBuilder.Append("<br>");
                    emailBodyBuilder.AppendFormat(CultureInfo.InvariantCulture,
                        "<b>Nouveau statut : </b> {0}<br><br><b>Commentaire : </b> {1}",
                        litigeLabel,
                        command.Comment
                    );
                    if (!string.IsNullOrEmpty(claim!.ExternalReference))
                    {
                        emailBodyBuilder.Append("<br><br>")
                                        .AppendFormat(CultureInfo.InvariantCulture, "<b>Ref:SFSC: </b>{0}", claim.ExternalReference);
                    }
                    emailBodyBuilder.Append("<br><br>Cordialement,<br>Le service client CrossLog")
                                    .Append("</div>");

                    var mailRequest = new MailRequest
                    {
                        SenderEmail = "service.client@crosslog.com",
                        ToEmails = new List<string> { loginMail },
                        CCEmails = new List<string> { mailLitigeCC },
                        Subject = $"[Litige {command.ClaimNumber}] Commande : {command.OrderNumber} - Changement de statut",
                        Body = emailBodyBuilder.ToString()
                    };
                    await mailService.SendEmailAsync(mailRequest);
                }
            }
            return Result.Success();
        }

        public async Task ChangeClaimCategoryAsync(int claimId, int? categoryId, CancellationToken cancellationToken = default)
        {
            Claim? claim = await repository
                .GetQuery<Claim>()
                .FirstOrDefaultAsync(c => c.ClaimId == claimId, cancellationToken);

            if (claim is not null)
            {
                claim.ClaimCategoryId = categoryId;
                await repository.UpdateAsync(claim, cancellationToken: cancellationToken);
            }
        }

        public async Task<byte[]> DownloadFactureAsync(int claimId, string orderNumber, CancellationToken ctx = default)
        {
            int customerId = userContext.CustomerId;
            string customerGuid = await quickAccessService.GetCustomerGuidAsync(customerId, ctx);
            string[] parameters = new string[] { orderNumber, userContext.UserId.ToString(CultureInfo.InvariantCulture), "0" };

            Result result = await quickAccessService.WsDocumentGenerateCustomerAsync(
                new Guid(customerGuid),
                customerId,
                "INVOICE",
                "GlobalCustomer",
                orderNumber,
                parameters,
                "PDF",
                ctx
            );

            if (result.IsSuccess && result.Data is not null)
            {
                Result res = await quickAccessService.WsDocumentGetByIdAsync((Guid)(result.Data), customerId, ctx);
                if (res.IsSuccess && res.Data is byte[] documentContent)
                {
                    return documentContent;
                }
            }

            throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.FailedGenerateDocument, ctx);
            return Array.Empty<byte>();
        }
        
        public async Task<List<ItemListResult>> GetClaimsReportForCustomerAsync(CancellationToken cancellationToken = default)
        {
            int customerId = userContext.UserId;
            int[] validStates = new[] { 0, 1, 2, 3, 12, 15, 20, 21 };

            IQueryable<ItemListResult> query = repository.GetQuery<Claim>()
                .Where(c => c.CustomerId == customerId && validStates.Contains(c.StateCode))
                .GroupBy(c => c.State)
                .Select(g => new ItemListResult
                {
                    Id = g.Key.ToString(CultureInfo.InvariantCulture),
                    Label = g.Count().ToString(CultureInfo.InvariantCulture)
                });

            List<ItemListResult> result = await query.ToListAsync(cancellationToken);
            return result;
        }
        
        public async Task UpdateSelectedClaimRetailAsync(int claimId, List<PackResult> selectedValues, List<PackResult> unselectedValues, CancellationToken cancellationToken)
        {
            List<int> packIdsToRemove = unselectedValues.Select(x => x.PackId).ToList();

            List<ClaimRetail> existingClaimRetails = await repository.GetQuery<ClaimRetail>()
                .Where(cr => cr.ClaimId == claimId)
                .ToListAsync(cancellationToken);

            // DELETE logic
            List<ClaimRetail> toDelete = existingClaimRetails.Where(cr => packIdsToRemove.Contains(cr.PackId)).ToList();

            if (toDelete.Count > 0)
            {
                await repository.RemoveRangeAsync(toDelete, cancellationToken: cancellationToken);
            }

            // ADD logic
            HashSet<int> existingPackIds = existingClaimRetails.Select(cr => cr.PackId).ToHashSet();
            List<ClaimRetail> newClaimRetailEntities = selectedValues
                .Where(item => !existingPackIds.Contains(item.PackId))
                .Select(x => new ClaimRetail
                {
                    PackId = x.PackId,
                    ClaimId = claimId,
                    DeclaredAmount = x.PackAmount ?? 0,
                })
               .ToList();

            if (newClaimRetailEntities.Count > 0)
            {
                await repository.AddRangeAsync(newClaimRetailEntities, cancellationToken: cancellationToken);
            }
        }


        //Private methods
        private async Task<string> GetLitigeLabelAsync(string claimStateCode, CancellationToken cancellationToken)
        {
            return await repository.GetQuery<ClaimState>()
                .Where(x => x.Code == int.Parse(claimStateCode, CultureInfo.InvariantCulture))
                .Select(x => x.Label)
                .FirstOrDefaultAsync(cancellationToken) ?? string.Empty;
        }

        private async Task CreateInvoiceCarrierAndSendAsync(string orderNumber, int customerId, string claimNumber, string login, CancellationToken cancellationToken)
        {
            int claimId;
            if (!int.TryParse(claimNumber, out claimId))
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.DisputeNumberError, cancellationToken);
            }
            if (await InvoiceRequiredForClaimAsync(claimId, cancellationToken))
            {
                int invoiceNumber = await toolsService.GetCounterAsync(null, null, "InvoiceNumber", true, cancellationToken);
                string[] parameters = new string[] { orderNumber, invoiceNumber.ToString(CultureInfo.InvariantCulture), claimId.ToString(CultureInfo.InvariantCulture) };
                string customerGuid = await quickAccessService.GetCustomerGuidAsync(customerId, cancellationToken);
                Result generateCustomerResult = await quickAccessService.WsDocumentGenerateCustomerAsync(Guid.Parse(customerGuid), customerId, "INVOICE_CARRIER", "GlobalCustomer", orderNumber, parameters, "PDF", cancellationToken);
                if (generateCustomerResult.IsSuccess && generateCustomerResult.Data != null)
                {
                    Guid invoiceCarrierId = (Guid)generateCustomerResult.Data;
                    await UpdateClaimCarrierInvoiceId(claimId, invoiceCarrierId, cancellationToken);
                }

                await SendMailCarrierAsync(claimId, orderNumber, customerId, login, invoiceNumber.ToString(CultureInfo.InvariantCulture), cancellationToken);
            }
        }

        private async Task UpdateClaimCarrierInvoiceId(int claimId, Guid documentId, CancellationToken cancellationToken)
        {
            Claim? claim = await repository.GetQuery<Claim>().FirstOrDefaultAsync(c => c.ClaimId == claimId, cancellationToken);

            if (claim == null)
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ClaimNotFound, cancellationToken);
            }
            claim.CarrierInvoiceId = documentId.ToString();

            await repository.UpdateAsync(claim, cancellationToken: cancellationToken);
        }

        private async Task SendMailCarrierAsync(int claimId, string orderNumber, int customerId, string customerName, string invoiceNumber, CancellationToken cancellationToken)
        {
            ClaimResult? claimResult;
            DocumentResult? customerInvoiceDocument = new DocumentResult();
            DocumentResult? carrierInvoiceDocument = new DocumentResult();
            string carrierRelationshipEmail = await GetCarrierRelationshipEmailAsync(customerId, orderNumber, cancellationToken);
            if (!string.IsNullOrEmpty(carrierRelationshipEmail))
            {
                claimResult = await GetClaimByIdAsync(claimId, cancellationToken);
                if (claimResult?.CustomerInvoiceId != null)
                {
                    Result documentResult = await quickAccessService.WsDocumentGetByIdAsync(claimResult.CustomerInvoiceId.Value, customerId, cancellationToken);
                    if (documentResult.IsSuccess && documentResult.Data != null)
                    {
                        customerInvoiceDocument = documentResult.Data as DocumentResult;
                    }
                }
                if (claimResult?.CarrieInvoiceId != null)
                {
                    Result documentResult = await quickAccessService.WsDocumentGetByIdAsync(claimResult.CarrieInvoiceId.Value, customerId, cancellationToken);
                    if (documentResult.IsSuccess && documentResult.Data != null)
                    {
                        carrierInvoiceDocument = documentResult.Data as DocumentResult;
                    }
                }
                List<ClaimRetailResult> claimRetails = await GetClaimRetailsAsync(claimId, cancellationToken);
                StringBuilder contentBuilder = new StringBuilder();
                contentBuilder.AppendLine("Bonjour,");
                contentBuilder.AppendLine();
                contentBuilder.Append("Veuillez trouver ci-joint les factures pour les trackings");

                foreach (ClaimRetailResult retail in claimRetails)
                {
                    contentBuilder.Append(CultureInfo.InvariantCulture, $" n°{retail.TrackingNumber}");
                }

                contentBuilder.AppendLine();
                contentBuilder.AppendLine();
                contentBuilder.AppendLine("Cordialement,");
                contentBuilder.AppendLine("Le service client CrossLog.");

                string mailBody = contentBuilder.ToString();

                List<IFormFile> attachments = new List<IFormFile>();
                if (carrierInvoiceDocument?.Content != null)
                {
                    MemoryStream stream = new MemoryStream(carrierInvoiceDocument.Content);
                    FormFile formFile = new FormFile(stream, 0, stream.Length, "Facture", $"Facture_{invoiceNumber}.pdf")
                    {
                        Headers = new HeaderDictionary(),
                        ContentType = "application/pdf"
                    };
                    attachments.Add(formFile);
                }

                if (customerInvoiceDocument?.Content != null)
                {
                    MemoryStream stream = new MemoryStream(customerInvoiceDocument.Content);
                    FormFile formFile = new FormFile(stream, 0, stream.Length, "FactureClient", $"FactureClient_{invoiceNumber}.pdf")
                    {
                        Headers = new HeaderDictionary(),
                        ContentType = "application/pdf"
                    };
                    attachments.Add(formFile);
                }

                MailRequest mailRequest = new MailRequest
                {
                    SenderEmail = "service.client@crosslog.com",
                    ToEmails = new List<string> { carrierRelationshipEmail },
                    Subject = $"Factures du litige {claimId} ({customerName})",
                    Body = mailBody,
                    Attachments = attachments
                };

                await mailService.SendEmailAsync(mailRequest);
            }
        }

        private async Task<string> GetCarrierRelationshipEmailAsync(int customerId, string orderNumber, CancellationToken cancellationToken)
        {
            return await repository.GetSqlQuery<string>(IncidentsQueries.SQL_CLAIMRELATIONSHIPEMAIL_GET,
                 new MySqlParameter("CustomerId", customerId),
                 new MySqlParameter("OrderNumber", orderNumber))
                 .AsNoTracking()
                 .FirstOrDefaultAsync(cancellationToken) ?? "";
        }

        private async Task<bool> InvoiceRequiredForClaimAsync(int claimId, CancellationToken cancellationToken)
        {
            int result = await repository
                .GetSqlQuery<int>(IncidentsQueries.SQL_CLAIM_INVOICEREQUIRED_GET, new MySqlParameter("ClaimId", claimId))
                .FirstOrDefaultAsync(cancellationToken);

            return result == 1;
        }

        private async Task CreateCompensationCarrierResponsabilityAsync(string login, List<ClaimRetailResult>? claimRetails, int customerId, string customerCode, CancellationToken cancellationToken = default)
        {
            foreach (ClaimRetailResult claimRetail in claimRetails!)
            {
                await UpdateClaimRetailCarrierAmountAsync(claimRetail, cancellationToken);

                if (claimRetail.CarrierAmount != null)
                {
                    string env = "Prod";
                    if (customerCode == "4CL")
                    {
                        env = "Clarosa";
                    }
                    await quickAccessService.WsBillingCarrierCompensationAsync(claimRetail.TrackingNumber, claimRetail.CarrierAmount.Value, login, env, customerId, cancellationToken);
                }
                else
                {
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.CarrierReimbursementMustDeclared, cancellationToken);
                }
            }
        }

        private async Task UpdateCarrierClaimAsync(int customerId, int claimId, string orderNumber, List<ClaimRetailResult> claimRetailResult, string customerCode, CancellationToken cancellationToken = default)
        {
            int? packId;
            foreach (ClaimRetailResult claimRetail in claimRetailResult)
            {
                if (claimRetail.PackId == 0)
                {
                    packId = await packService.GetPackIdByTrackingNumberAsync(claimRetail.TrackingNumber, customerId, cancellationToken);
                    if (packId == null)
                    {
                        packId = await packService.GetReturnPackIdByTrackingNumberAsync(claimRetail.TrackingNumber, customerId, cancellationToken);
                    }
                    if (packId == null)
                    {
                        throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.DisputeUpdate, new Dictionary<string, string> { { "{trackingNumber}", claimRetail.TrackingNumber } }, cancellationToken);
                    }
                    claimRetail.PackId = packId!.Value;
                }
                await UpdateClaimRetailAcceptedAmountAsync(claimRetail, cancellationToken);
            }
            List<PackClaimDeclarationResult>? packClaimDeclaration = claimRetailResult.Select(i => new PackClaimDeclarationResult { TrackingNumber = i.TrackingNumber, DeclaredAmount = i.DeclaredAmount }).ToList();
            string env = "Prod";
            if (customerCode == "4CL")
            {
                env = "Clarosa";
            }
            Result packClaimCarrierResult = await quickAccessService.WsBillingCalculatePackClaimCarrierAsync(packClaimDeclaration, orderNumber, customerId, env, cancellationToken);
            if (packClaimCarrierResult.IsSuccess && packClaimCarrierResult.Data != null)
            {
                packClaimDeclaration = packClaimCarrierResult.Data as List<PackClaimDeclarationResult>;
            }
            foreach (PackClaimDeclarationResult packClaim in packClaimDeclaration!)
            {
                if (claimRetailResult.Exists(i => i.TrackingNumber == packClaim.TrackingNumber))
                {
                    claimRetailResult.First(i => i.TrackingNumber == packClaim.TrackingNumber).CarrierAmount = packClaim.CarrierAmount;
                }
                else
                {
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.TrackingOrderNumberNotFound, new Dictionary<string, string> { { "{trackingNumber}", packClaim.TrackingNumber }, { "{orderNumber}", orderNumber } }, cancellationToken);
                }
            }

            foreach (ClaimRetailResult claimRetail in claimRetailResult)
            {
                await UpdateClaimRetailCarrierAmountAsync(claimRetail, cancellationToken);
            }
        }

        private async Task UpdateClaimRetailCarrierAmountAsync(ClaimRetailResult claimRetail, CancellationToken cancellationToken = default)
        {
            ClaimRetailResult? claimRetailResult = await repository.GetQuery<ClaimRetailResult>()
                .Where(cr => cr.ClaimId == claimRetail.ClaimId && cr.PackId == claimRetail.PackId)
                .FirstOrDefaultAsync(cancellationToken);

            if (claimRetailResult == null)
                throw await customExceptionService.ThrowCustomExceptionAsync(
                ClientErrors.ClaimRetailNotFound,
                new Dictionary<string, string>
                {
                    { "{claimId}", claimRetail.ClaimId.ToString(CultureInfo.InvariantCulture) },
                    { "{packId}", claimRetail.PackId.ToString(CultureInfo.InvariantCulture) }
                },
                cancellationToken
            );


            claimRetailResult!.CarrierAmount = claimRetail.CarrierAmount;

            await repository.UpdateAsync(claimRetailResult, cancellationToken: cancellationToken);
        }

        private async Task UpdateClaimRetailAcceptedAmountAsync(ClaimRetailResult claimRetail, CancellationToken cancellationToken = default)
        {
            ClaimRetail? claimRetailResult = await repository.GetQuery<ClaimRetail>()
             .FirstOrDefaultAsync(r => r.ClaimId == claimRetail.ClaimId && r.PackId == claimRetail.PackId, cancellationToken);

            if (claimRetailResult == null)
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(
                ClientErrors.ClaimRetailNotFound,
                new Dictionary<string, string>
                {
                    { "{claimId}", claimRetail.ClaimId.ToString(CultureInfo.InvariantCulture) },
                    { "{packId}", claimRetail.PackId.ToString(CultureInfo.InvariantCulture) }
                },
                cancellationToken
            );

            }

            claimRetailResult!.AcceptedAmount = claimRetail.AcceptedAmount;

            await repository.UpdateAsync(claimRetailResult, cancellationToken: cancellationToken);
        }

        private async Task<string> GetTreatmentCodeAsync(string claimStateCode, CancellationToken cancellationToken = default)
        {
            string? treatmentCode = await repository.GetQuery<ClaimState>().Where(x => x.Code == Convert.ToInt32(claimStateCode, CultureInfo.InvariantCulture)).Select(x => x.TreatmentCode).FirstOrDefaultAsync(cancellationToken);
            return treatmentCode ?? string.Empty;
        }

        private async Task UpdateClaimAsync(string claimNumber, string comment, string litigeState, string designation, int responsability, int chargesShipping, int chargesPacking, int chargesReturn, int chargesGiftPacking, int chargesProductsType, string chargesProductsAmount, int horsDelais, int origine, string treatmentLogin, int onHold, CancellationToken cancellationToken = default)
        {
            int claimId;
            bool isValidId = int.TryParse(claimNumber, out claimId);

            Claim? claim = null;
            if (isValidId)
            {
                claim = await repository.GetQuery<Claim>()
                    .FirstOrDefaultAsync(c => c.ClaimId == claimId, cancellationToken);
            }

            if (claim == null)
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ClaimNotFound, cancellationToken);

            decimal.TryParse(chargesProductsAmount?.Replace(".", ",", StringComparison.OrdinalIgnoreCase), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal productsAmount);

            claim!.UpdatedDate = DateTime.Now;
            claim.Comment = comment;
            claim.StateCode = int.Parse(litigeState, CultureInfo.InvariantCulture);
            claim.PastDelay = horsDelais;
            claim.Designation = designation;
            claim.Responsability = responsability;
            claim.ChargesShipping = chargesShipping;
            claim.ChargesPacking = chargesPacking;
            claim.ChargesReturn = chargesReturn;
            claim.ChargesGiftPacking = chargesGiftPacking;
            claim.ChargesProductsAmount = productsAmount;
            claim.UpdatedOrigin = origine;
            claim.State = onHold;

            if (origine == 3)
            {
                claim.TreatmentLogin = treatmentLogin;
            }

            await repository.UpdateAsync(claim, cancellationToken: cancellationToken);
        }

        private async Task<List<StandardListResult>> GetClaimTrackingReturnAsync(int claimId)
        {
            IQueryable<StandardListResult> query = repository.GetSqlQuery<StandardListResult>(IncidentsQueries.SQL_CLAIM_TRACKING_RETURN_GET, new MySqlParameter("ClaimId", claimId));
            return await query.ToListAsync();
        }

        private async Task<List<StandardListResult>> GetClaimTrackingAsync(int claimId)
        {
            IQueryable<ClaimTrackingInfo> query = repository.GetSqlQuery<ClaimTrackingInfo>(
                IncidentsQueries.SQL_CLAIM_TRACKING_GET,
                new MySqlParameter("ClaimId", claimId)
            );
            List<StandardListResult> result = await query
                .Select(obj => new StandardListResult
                {
                    Id = obj.TrackingUrl,
                    Label = obj.TrackingNumber,
                    Information = obj.Name,
                    ShippingDate = obj.CreatedDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
                })
                .ToListAsync();

            return result;
        }
        
        private async Task<List<ClaimResult.EventResult>> GetClaimEventsAsync(int claimId, CancellationToken ctx)
        {
            List<ClaimResult.EventResult> eventEntities = await (
                from e in repository.GetQuery<ClaimEvent>()
                join s in repository.GetQuery<ClaimState>()
                    on e.StateCode equals s.Code
                where e.ClaimId == claimId
                orderby e.ClaimEventId descending
                select new ClaimResult.EventResult
                {
                    Comment = e.Comment ?? string.Empty,
                    Date = e.EventDate,
                    Login = e.Login,
                    State = e.StateCode.ToString(CultureInfo.InvariantCulture),
                    LabelState = s.Label,
                    TreatmentCode = s.TreatmentCode
                }
            ).ToListAsync(ctx);

            return eventEntities;
        }

        private async Task<List<ClaimResult.ReminderResult>> GetClaimRemindersAsync(int claimId, CancellationToken ctx)
        {
            List<ClaimResult.ReminderResult> reminderResults = await (
                from cr in repository.GetQuery<ClaimReminder>()
                join au in repository.GetQuery<AuthenticationUser>()
                    on cr.AuthenticationUserId equals au.AuthenticationUserId
                where cr.ClaimId == claimId
                orderby cr.ReminderDate
                select new ClaimResult.ReminderResult
                {
                    ReminderDate = cr.ReminderDate,
                    Comment = cr.Comment,
                    Login = au.Login
                }
            ).ToListAsync(ctx);

            return reminderResults;
        }

        private async Task<FinishParcelingResult> GetPackFromClaimAsync(int claimId, string trackingNumber, CancellationToken ctx)
        {
            List<ClaimRetail> claimRetails = await repository.GetQuery<ClaimRetail>().Where(cr => cr.ClaimId == claimId).ToListAsync(ctx);

            foreach (ClaimRetail claimretail in claimRetails)
            {
                Pack? pack = await repository.GetQuery<Domain.Models.Pack>()
                    .Where(p => p.PackId.ToString(CultureInfo.InvariantCulture) == claimretail.PackId.ToString(CultureInfo.InvariantCulture) && p.TrackingNumber == trackingNumber)
                    .FirstOrDefaultAsync(ctx);

                if (pack != null)
                {
                    return new FinishParcelingResult
                    {
                        PackId = Guid.Parse(pack.PackId.ToString(CultureInfo.InvariantCulture)),
                        PackNumber = pack.PackNumber,
                        TrackingNumber = pack.PackNumber
                    };
                }

                PackReturn? packReturn = await repository.GetQuery<PackReturn>()
                    .Where(pr => pr.PackReturnId == claimretail.PackId && pr.TrackingNumber == trackingNumber)
                    .FirstOrDefaultAsync(ctx);

                if (packReturn != null)
                {
                    return new FinishParcelingResult
                    {
                        PackId = Guid.Parse(packReturn.PackReturnId.ToString(CultureInfo.InvariantCulture)),
                        PackNumber = packReturn.PackNumber ?? string.Empty,
                        TrackingNumber = packReturn.PackNumber ?? string.Empty
                    };
                }
            }

            return new FinishParcelingResult();
        }

        private async Task<string> GetSecondaryTrackingNumberAsync(string packNumber, CancellationToken ctx)
        {
            string? secondaryTrackingNumber = await repository.GetQuery<Crosslog.Crossdesk360.Domain.Models.CarrierPlateform.Pack>()
                .Where(p => p.PackNumber == packNumber)
                .Select(p => p.SecondaryTrackingNumber)
                .FirstOrDefaultAsync(ctx);

            return secondaryTrackingNumber ?? string.Empty;
        }

        private async Task<ClaimResult?> GetClaimAsync(int claimId, CancellationToken ctx)
        {
            ClaimResult? claimResult = await GetClaimByIdAsync(claimId, ctx);
            if (claimResult == null)
                return null;

            List<StandardListResult> trackings = await GetClaimTrackingReturnAsync(claimId);
            if (trackings == null || trackings.Count == 0)
                trackings = await GetClaimTrackingAsync(claimId);

            if (trackings != null && trackings.Count > 0)
            {
                claimResult.TrackingNumber = trackings.Select(x => x.Label).ToArray();
                List<string> urls = new List<string>();

                foreach (StandardListResult tracking in trackings)
                {
                    if (tracking.Id.ToLower(CultureInfo.InvariantCulture).Contains("paack", StringComparison.OrdinalIgnoreCase))
                    {
                        urls.Add($"<a href=\"{string.Format(CultureInfo.InvariantCulture, tracking.Id, claimResult.OrderNumber, claimResult.ZipCode)}\" target=\"_blank\"><u>{tracking.Label}</u></a>");
                    }
                    else if (tracking.Id.Contains("REF={0}{1}", StringComparison.OrdinalIgnoreCase))
                    {
                        string? accountCode = await repository.GetQuery<Crosslog.Crossdesk360.Domain.Models.CarrierPlateform.Pack>()
                            .Where(p => p.PackNumber == claimResult.PackNumber)
                            .Select(p => p.AccountCode)
                            .FirstOrDefaultAsync(ctx);

                        if (!string.IsNullOrEmpty(accountCode))
                        {
                            urls.Add($"<a href=\"{string.Format(CultureInfo.InvariantCulture, tracking.Id, accountCode, tracking.Label)}\" target=\"_blank\"><u>{tracking.Label}</u></a>");
                        }
                        urls.Add("Tracking URL logic for REF={0}{1} - Implement carrier platform logic");
                    }
                    else if (tracking.Id.Contains("www.seur.com", StringComparison.OrdinalIgnoreCase))
                    {
                        string shortDate = tracking.ShippingDate;
                        if (!string.IsNullOrEmpty(shortDate))
                        {
                            if (DateTime.TryParse(shortDate, CultureInfo.InvariantCulture, out DateTime parsedDate))
                                shortDate = parsedDate.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture);
                            else
                                shortDate = DateTime.Now.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture);
                        }
                        else
                        {
                            shortDate = DateTime.Now.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture);
                        }
                        urls.Add($"<a href=\"{string.Format(CultureInfo.InvariantCulture, tracking.Id, tracking.Label, shortDate)}\" target=\"_blank\"><u>{tracking.Label}</u></a>");
                    }
                    else if (tracking.Id.Contains("{4}", StringComparison.OrdinalIgnoreCase))
                    {
                        string secondaryTrackingNumber = String.Empty;
                        FinishParcelingResult packEntity = await GetPackFromClaimAsync(claimId, tracking.Label, ctx);
                        if (!string.IsNullOrEmpty(packEntity.PackNumber))
                        {
                            secondaryTrackingNumber = await GetSecondaryTrackingNumberAsync(packEntity.PackNumber, ctx);
                        }
                        urls.Add($"<a href=\"{tracking.Id.Replace("{4}", secondaryTrackingNumber, StringComparison.OrdinalIgnoreCase)}\" target=\"_blank\"><u>{tracking.Label}</u></a>");
                    }
                    else if (tracking.Id.Contains("{2}", StringComparison.OrdinalIgnoreCase))
                        urls.Add($"<a href='{string.Format(CultureInfo.InvariantCulture, tracking.Id, "130", "LA74SE91C1", claimResult.OrderNumber)}' target='_blank'>{tracking.Label}</a>");

                    else if (tracking.Id.Contains("{1}", StringComparison.OrdinalIgnoreCase))
                        urls.Add($"<a href='{string.Format(CultureInfo.InvariantCulture, tracking.Id, tracking.Label, claimResult.ZipCode)}' target='_blank'>{tracking.Label}</a>");

                    else
                        urls.Add($"<a href='{string.Format(CultureInfo.InvariantCulture, tracking.Id, tracking.Label)}' target='_blank'>{tracking.Label}</a>");

                }

                claimResult.TrackingUrls = urls.ToArray();
                claimResult.CarrierServiceName = trackings.Select(x => x.Information).FirstOrDefault() ?? string.Empty;
            }
            else
            {
                claimResult.TrackingUrls = Array.Empty<string>();
                claimResult.TrackingNumber = Array.Empty<string>();
            }

            claimResult.Events = await GetClaimEventsAsync(claimId, ctx);
            claimResult.Reminders = await GetClaimRemindersAsync(claimId, ctx);

            return claimResult ?? new ClaimResult();
        }

        private List<DocumentGridResult> GetOrderDocumentsQuery(int customerId, string orderNumber)
        {
            List<DocumentGridResult> orderDocuments = repository.GetQuery<OrderDocument>()
                                 .Where(d => d.CustomerId == customerId
                                             && d.OrderNumber == orderNumber
                                             && !d.DocumentType.Equals("CARRIER LABEL", StringComparison.OrdinalIgnoreCase))
                                 .Select(d => new DocumentGridResult
                                 {
                                     DocumentId = Guid.Parse(d.DocumentId),
                                     Type = d.DocumentType.ToUpper(CultureInfo.InvariantCulture),
                                     Copies = d.Copies,
                                     TemporaryPackId = d.TemporaryPackId.HasValue
                                ? d.TemporaryPackId.Value.ToString(CultureInfo.InvariantCulture)
                                : string.Empty
                                 })
                                .ToList();

            return orderDocuments;
        }

        private async Task<List<ClaimRetailResult>> GetClaimReturnRetailsAsync(int claimId, CancellationToken cancellationToken = default)
        {
            List<ClaimRetailResult> result = await (
                from claimRetail in repository.GetQuery<ClaimRetail>()
                join packReturn in repository.GetQuery<PackReturn>()
                    on claimRetail.PackId equals packReturn.PackReturnId
                where claimRetail.ClaimId == claimId
                orderby claimRetail.PackId
                select new ClaimRetailResult
                {
                    ClaimId = claimRetail.ClaimId,
                    ClaimRetailId = claimRetail.ClaimRetailId,
                    PackId = claimRetail.PackId,
                    DeclaredAmount = claimRetail.DeclaredAmount,
                    AcceptedAmount = claimRetail.AcceptedAmount,
                    TrackingNumber = packReturn.TrackingNumber ?? string.Empty,
                    PackNumber = packReturn.PackNumber ?? string.Empty
                }).ToListAsync(cancellationToken);

            return result;
        }

        private async Task RecClaimCustomerUpdateAsync(int claimId, int origine, string comment, int globalState, string stateCode, CancellationToken cancellationToken = default)
        {
            Claim? claim = await repository.GetQuery<Claim>().Where(x => x.ClaimId == claimId).FirstOrDefaultAsync(cancellationToken);

            if (claim == null)
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ClaimNotFound, cancellationToken);
            }

            claim!.State = globalState;
            claim.UpdatedDate = DateTime.UtcNow;
            claim.UpdatedOrigin = origine;
            claim.Comment = comment;
            claim.StateCode = int.Parse(stateCode, CultureInfo.InvariantCulture);

            await repository.UpdateAsync(claim, saveChanges: true, cancellationToken);
        }


    }
}
