using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Order.RePrint;
using Crosslog.Crossdesk360.Application.Features.SupplierArrival.AddProblem;
using Crosslog.Crossdesk360.Application.Features.SupplierArrival.AddSupplierArrivalCommunication;
using Crosslog.Crossdesk360.Application.Features.SupplierArrival.AddUpdateContact;
using Crosslog.Crossdesk360.Application.Features.SupplierArrival.AddUpdateSupplierArrival;
using Crosslog.Crossdesk360.Application.Features.SupplierArrival.CancelAppointments;
using Crosslog.Crossdesk360.Application.Features.SupplierArrival.CreateSupplierArrivalReception;
using Crosslog.Crossdesk360.Application.Features.SupplierArrival.GetCommunicationForArrivalId;
using Crosslog.Crossdesk360.Application.Features.SupplierArrival.GetCustomerGroups;
using Crosslog.Crossdesk360.Application.Features.SupplierArrival.GetCustomersOfWarehouse;
using Crosslog.Crossdesk360.Application.Features.SupplierArrival.GetSupplierArrivalById;
using Crosslog.Crossdesk360.Application.Features.SupplierArrival.GetSupplierArrivalContact;
using Crosslog.Crossdesk360.Application.Features.SupplierArrival.GetSupplierArrivalForDay;
using Crosslog.Crossdesk360.Application.Features.SupplierArrival.GetSupplierArrivalForWeek;
using Crosslog.Crossdesk360.Application.Features.SupplierArrival.GetSupplierArrivalInProblem;
using Crosslog.Crossdesk360.Application.Features.SupplierArrival.GetSupplierArrivalInProblemByCustomerGroup;
using Crosslog.Crossdesk360.Application.Features.SupplierArrival.GetSupplierArrivalsToHandle;
using Crosslog.Crossdesk360.Application.Features.SupplierArrival.GetSupplierArrivalToHandleById;
using Crosslog.Crossdesk360.Application.Features.SupplierArrival.LoadCalendarData;
using Crosslog.Crossdesk360.Application.Features.SupplierArrival.UpdateArrivalRetailStatus;
using Crosslog.Crossdesk360.Application.Features.SupplierArrival.UpdateSupplierArrivalStatus;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Models;
using Crosslog.Crossdesk360.Domain.Shared;
using Crosslog.Crossdesk360.Domain.SqlQueries;
using Crosslog.Crossdesk360.Infrastructure.Utilities;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;
using System.Globalization;
using System.Text;

namespace Crosslog.Crossdesk360.Infrastructure.Services
{
    public class SupplierArrivalService(
        IGlobalCustomerRepository repository,
        IUserContext userContext,
        IGlobalCustomerService globalCustomerService,
        IReturnService returnService,
        IMailService mailService,
        ICustomExceptionService customExceptionService,
        IMessageService messageService) : ISupplierArrivalService
    {
        public async Task<List<GetSupplierArrivalInProblemResult>> GetSupplierArrivalInProblemAsync(int state, int? customerGroupId, bool IsByCustomerGroup, CancellationToken cancellationToken)
        {
            int customerId = userContext.CustomerId;
            int warehouseId = await repository.GetQuery<Customer>().Where(x => x.CustomerId == customerId).Select(x => x.WarehouseId).FirstOrDefaultAsync(cancellationToken);
            List<Customer> customers;
            if (IsByCustomerGroup)
            {
                customers = await GetCustomersOfWarehouseAsync(new GetCustomersOfWarehouseQuery
                {
                    WarehouseId = warehouseId,
                    InternalCustomers = true,
                    ConsiderTestCustomersIfNoCustomerGroupIsSelected = true,
                    CustomerGroupId = customerGroupId ?? 0
                }, cancellationToken);
            }
            else
            {
                customers = await repository.GetQuery<Customer>().Where(x => x.CustomerId == customerId).ToListAsync(cancellationToken);
            }
           List<GetSupplierArrivalInProblemResult> arrivals = await ConstructQueryAndGetSupplierArrivalInProblemAsync(customers, warehouseId, state, customerGroupId, cancellationToken);

            return arrivals;
        }

        public async Task<List<Customer>> GetCustomersOfWarehouseAsync(GetCustomersOfWarehouseQuery query,
            CancellationToken cancellationToken = default)
        {
            StringBuilder where = new StringBuilder();
            if (query.InternalCustomers)
            {
                where.Append(" and Type <> 1 ");
            }

            if (query.CustomerGroupId.HasValue)
            {
                string ids = string.Join(",", query.CustomerGroupId);
                where.Append(CultureInfo.InvariantCulture,$" and customergroup.CustomerGroupId in ({ids}) ");
            }
            else if (!query.ConsiderTestCustomersIfNoCustomerGroupIsSelected)
            {
                where.Append(" and customer.Test = 0 ");
            }

            string sql = string.Format(CultureInfo.InvariantCulture,SupplierArrivalQueries.SQL_CUSTOMERS_WAREHOUSE_GET, where.ToString());
            List<Customer> customers = await repository
                .GetSqlQuery<WarehouseCustomerResult>(sql,
                    new MySqlParameter("WarehouseId", query.WarehouseId))
                .Select(x => new Customer
                {
                    CustomerId = x.CustomerId,
                    Code = x.Code,
                    Name = x.Name
                })
                .ToListAsync(cancellationToken);

            return customers ?? new List<Customer>();
        }

        public async Task<List<GetCommunicationForArrivalIdResult>?> GetCommunicationForArrivalIdAsync(int arrivalId, CancellationToken cancellationToken)
        {
            return await repository.GetSqlQuery<GetCommunicationForArrivalIdResult>(SupplierArrivalQueries.SQL_SUPPLIER_ARRIVAL_COMMUNICATION_GET, new MySqlParameter("@ArrivalId", arrivalId))
                .ToListAsync(cancellationToken);
        }

        public async Task<LoadCalendarDataResult> LoadCalendarDataAsync(int week, int month, int year, CancellationToken cancellationToken)
        {
            int customerId = userContext.CustomerId;
            int warehouseId = await repository.GetQuery<Customer>()
                .Where(x => x.CustomerId == customerId)
                .AsNoTracking()
                .Select(x => x.WarehouseId)
                .FirstOrDefaultAsync(cancellationToken);
            LoadCalendarDataResult loadCalendarDataResult = new LoadCalendarDataResult();
            if (warehouseId != 0)
            {
                if (week != 0)
                {
                    List<SupplierArrivalGridResult> supplierArrivals = await GetSupplierArrivalForWeekAsync(new GetSupplierArrivalForWeekQuery
                    {
                        Week = week,
                        WarehouseId = warehouseId,
                        Year = year
                    }, cancellationToken);
                    FirstDayOfWeekResult? firstDayToDisplay = await GetFirstDayOfWeekAsync(year, week, cancellationToken);

                    loadCalendarDataResult.SupplierArrivalList = supplierArrivals;
                    loadCalendarDataResult.FirstDayToDisplay = firstDayToDisplay?.StartDay;
                }
                else
                {
                    List<SupplierArrivalGridResult> supplierArrivalsForDdl = await GetSupplierArrivalForDdlAsync(month, year, warehouseId, cancellationToken);
                    loadCalendarDataResult.SupplierArrivalList = supplierArrivalsForDdl;
                }
            }
            else
            {
                Dictionary<string, string> errorParams = new Dictionary<string, string> {{ "{username}", userContext.UserName }};

                throw await customExceptionService.ThrowCustomExceptionAsync(
                    ClientErrors.WarehouseConfigurationProblemForUser,
                    errorParams,
                    cancellationToken);
            }
            return loadCalendarDataResult;
        }

        public async Task<List<SupplierArrivalGridResult>> GetSupplierArrivalForWeekAsync(GetSupplierArrivalForWeekQuery query, CancellationToken cancellationToken)
        {
            return await repository.GetSqlQuery<SupplierArrivalGridResult>(SupplierArrivalQueries.SQL_SUPPLIER_ARRIVAL_WEEK_GET,
                new MySqlParameter("@Week", query.Week),
                new MySqlParameter("@Year", query.Year),
                new MySqlParameter("@WarehouseId", query.WarehouseId))
                .ToListAsync(cancellationToken);
        }

        public async Task<List<GetSupplierArrivalsToHandleResult>> GetSupplierArrivalsToHandleAsync(int? customerGroupId, CancellationToken cancellationToken)
        {
            int customerId = userContext.CustomerId;
            var customerDetail = await repository.GetQuery<Customer>()
                .Where(x => x.CustomerId == customerId)
                .Select(x => new
                {
                    WarehouseId = x.WarehouseId,
                    Name = x.Name
                })
                .FirstOrDefaultAsync(cancellationToken);

            int delay = -2;
            DayOfWeek today = DateTime.Today.DayOfWeek;
            if (today == DayOfWeek.Monday)
            {
                delay = -4;
            }
            else if (today == DayOfWeek.Tuesday)
            {
                delay = -3;
            }
            List<Customer> customers = new List<Customer>();
            if (customerGroupId.HasValue)
            {
                customers = await GetCustomersOfWarehouseAsync(new GetCustomersOfWarehouseQuery
                {
                    WarehouseId = customerDetail!.WarehouseId,
                    InternalCustomers = true,
                    CustomerGroupId = customerGroupId ?? 0,
                    ConsiderTestCustomersIfNoCustomerGroupIsSelected = true
                }, cancellationToken);
            }
            string where = string.Empty;
            if (customerGroupId.HasValue)
            {
                if (customers.Count != 0)
                {
                    where = SupplierArrivalHelper.ConstructWhereClauseForCustomers(customers, "supplierarrival");
                }
                else
                {
                    where = " and supplierarrival.CustomerId = -1 ";
                }
            }
            List<GetSupplierArrivalsToHandleResult> supplierArrivals = await repository.GetSqlQuery<GetSupplierArrivalsToHandleResult>(string.Format(SupplierArrivalQueries.SQL_ARRIVALS_TO_HANDLE_GET, where),
                new MySqlParameter("@Delay", delay),
                new MySqlParameter("@WarehouseId", customerDetail!.WarehouseId))
                .ToListAsync(cancellationToken);

            if (userContext.SelectedApplication == AppConsts.SelectedApplication.Extranet)
            {
                string? customerName = customerDetail!.Name?.Replace(" (C)", "", StringComparison.OrdinalIgnoreCase).Replace(" (ES)", "", StringComparison.OrdinalIgnoreCase).Replace(" (EC)", "", StringComparison.OrdinalIgnoreCase);
                supplierArrivals = supplierArrivals.Where(c => c.CustomerName == customerName).ToList();
            }
            return supplierArrivals;
        }

        public async Task<List<GetSupplierArrivalToHandleByIdResult>> GetSupplierArrivalToHandleByIdAsync(int arrivalId, CancellationToken cancellationToken)
        {
            return await repository.GetSqlQuery<GetSupplierArrivalToHandleByIdResult>(SupplierArrivalQueries.SQL_ARRIVAL_TO_HANDLE_ID_GET,
                new MySqlParameter("@SupplierArrivalId", arrivalId))
                .AsNoTracking()
                .ToListAsync(cancellationToken);
        }

        public async Task<List<GetCustomerGroupsResult>> GetCustomerGroupsAsync(string customerGroupName, int? customerGroupTypeId, int? customerGroupId, CancellationToken cancellationToken)
        {
            string conditions = SupplierArrivalHelper.CreateCustomerGroupsConditions(string.Empty, customerGroupName, customerGroupTypeId, customerGroupId);
            return await repository.GetSqlQuery<GetCustomerGroupsResult>(string.Format(CultureInfo.InvariantCulture,SupplierArrivalQueries.SQL_CUSTOMER_GROUPS_GET, conditions)).ToListAsync(cancellationToken);
        }

        public async Task<GetSupplierArrivalByIdResult?> GetSupplierArrivalByIdAsync(int arrivalRetailId, CancellationToken cancellationToken = default)
        {
            IQueryable<GetSupplierArrivalByIdResult> query =
                from retail in repository.GetQuery<SupplierArrivalRetail>()
                join arrival in repository.GetQuery<SupplierArrival>()
                    on retail.SupplierArrivalId equals arrival.SupplierArrivalId
                where retail.SupplierArrivalRetailId == arrivalRetailId
                select new GetSupplierArrivalByIdResult
                {
                    SupplierArrivalId = arrival.SupplierArrivalId,
                    Comment = arrival.Comment,
                    SupplierName = arrival.SupplierName,
                    CreatedDate = arrival.CreatedDate,
                    AppointmentDate = arrival.AppointmentDate,
                    ActionDate = retail.ActionDate,
                    PaletteCount = arrival.PaletteCount,
                    PackCount = arrival.PackCount,
                    State = arrival.State,
                    SupplierOrderReference = arrival.SupplierOrderReference
                };

            return await query.FirstOrDefaultAsync(cancellationToken);
        }

        public async Task AddSupplierArrivalCommunicationAsync(AddSupplierArrivalCommunicationCommand command, CancellationToken cancellationToken = default)
        {
            int newState = 2;
            if (userContext.SelectedApplication == AppConsts.SelectedApplication.Warehouse || userContext.SelectedApplication == AppConsts.SelectedApplication.ServiceClient)
            {
                newState = 1;
            }

            await UpdateArrivalRetailStatusAsync(command.ArrivalId, newState, cancellationToken);
            string userName = await globalCustomerService.GetCurrentUserLoginAsync(cancellationToken);
            await SaveArrivalProblemCommunicationAsync(command.ArrivalId, userName, command.Comment, command.IsCrossLog, true, cancellationToken);
            await repository.SaveChangesAsync(cancellationToken);
        }

        public async Task<Result> AddUpdateContactAsync(AddUpdateContactCommand command, CancellationToken cancellationToken , bool saveChanges = true)
        {

            if (command!.Id > 0)
            {
                SupplierArrivalContact? contact = await repository.GetQuery<SupplierArrivalContact>()
                                        .FirstOrDefaultAsync(x => x.SupplierArrivalContactId == command.Id
                                        && x.CustomerId == command.CustomerId, cancellationToken);

                if (contact == null)
                {
                    Error errorMessage = await messageService.GetErrorMessage(ClientErrors.NotFound, cancellationToken);
                    errorMessage = errorMessage with
                    {
                        Description = errorMessage.Description.Replace("{name}", "Contact", StringComparison.InvariantCulture)
                    };
                    return Result.Failure(errorMessage);
                }

                contact.PhoneNumber = command.PhoneNumber;
                contact.Name = command.Name!;
                contact.Email = command.Email;
                contact.Comment = command.Comment;

                await repository.UpdateAsync(contact, saveChanges, cancellationToken: cancellationToken);

                return Result.Success(contact);
            }
            else
            {
                SupplierArrivalContact contact = new SupplierArrivalContact
                {
                    Name = command.Name ?? string.Empty,
                    Email = command.Email,
                    PhoneNumber = command.PhoneNumber,
                    Comment = command.Comment,
                    CustomerId = command.CustomerId,
                };

                await repository.AddAsync(contact, saveChanges, cancellationToken: cancellationToken);

                return Result.Success(contact);
            }
        }
        
        public async Task<Result> AddUpdateContactAsync(int customerId, AddUpdateContactCommand command, CancellationToken cancellationToken)
        {

            if (command.Id > 0)
            {
                SupplierArrivalContact? contact = await repository.GetQuery<SupplierArrivalContact>()
                                        .FirstOrDefaultAsync(x => x.SupplierArrivalContactId == command.Id
                                        && x.CustomerId == customerId, cancellationToken);
                if (contact == null)
                {
                    Error errorMessage = await messageService.GetErrorMessage(ClientErrors.NotFound, cancellationToken);
                    errorMessage = errorMessage with
                    {
                        Description = errorMessage.Description.Replace("{name}", "Contact", StringComparison.InvariantCulture)
                    };
                    return Result.Failure(errorMessage);
                }

                contact.PhoneNumber = command.PhoneNumber;
                contact.Name = command.Name ?? string.Empty;
                contact.Email = command.Email;
                contact.Comment = command.Comment;

                await repository.UpdateAsync(contact, cancellationToken: cancellationToken);

                return Result.Success(contact);
            }
            else
            {
                SupplierArrivalContact contact = new SupplierArrivalContact
                {
                    Name = command.Name ?? string.Empty,
                    Email = command.Email,
                    PhoneNumber = command.PhoneNumber,
                    Comment = command.Comment,
                    CustomerId = customerId
                };

                await repository.AddAsync(contact, cancellationToken: cancellationToken);

                return Result.Success(contact);
            }
        }

        public async Task<List<SupplierArrivalResult>> GetSupplierArrivalForDayAsync(GetSupplierArrivalForDayQuery query, CancellationToken cancellationToken)
        {
            List<Customer> customers = new();
            if (query.CustomerGroupId.HasValue)
            {
                customers = await GetCustomersOfWarehouseAsync(new GetCustomersOfWarehouseQuery
                {
                    WarehouseId = query.WarehouseId,
                    InternalCustomers = true,
                    CustomerGroupId = query.CustomerGroupId ?? 0,
                    ConsiderTestCustomersIfNoCustomerGroupIsSelected = true
                }, cancellationToken);
            }

            string whereClause = "";
            if (query.CustomerGroupId.HasValue)
            {
                if (customers?.Count > 0 )
                {
                    whereClause = $" and customer.customerId in ({string.Join(",", customers.Select(x => x.CustomerId))})";
                }
                else
                {
                    whereClause = " AND supplierarrival.CustomerId = -1";
                }
            }
            string sql = string.Format(CultureInfo.InvariantCulture, SupplierArrivalQueries.SQL_SUPPLIER_ARRIVAL_FOR_DAY_GET, whereClause);

            List<SupplierArrivalResult> results = await repository.GetSqlQuery<SupplierArrivalResult>(sql,
                    new MySqlParameter("Day", query.AppointmentDate),
                    new MySqlParameter("WarehouseId", query.WarehouseId))
                    .OrderBy(x => x.State).ThenBy(x => x.CustomerName)
                    .ToListAsync(cancellationToken);

            return results;
        }

        public async Task<List<SupplierArrivalContactResult>> GetSupplierArrivalContactAsync(GetSupplierArrivalContactQuery query, CancellationToken cancellationToken)
        {

            List<SupplierArrivalContactResult> results = await repository
                .GetQuery<SupplierArrivalContact>()
                .Where(c => c.CustomerId == query.customerId)
                .OrderBy(c => c.Name)
                .Select(c => new SupplierArrivalContactResult
                {
                    Id = c.SupplierArrivalContactId,
                    CustomerId = c.CustomerId,
                    Name = c.Name.Replace("'", " "),
                    PhoneNumber = c.PhoneNumber ?? string.Empty,
                    Email = c.Email ?? string.Empty,
                    Comment = c.Comment ?? string.Empty
                })
                .ToListAsync(cancellationToken);

            return results;
        }

        public async Task UpdateSupplierArrivalStatusAsync(UpdateSupplierArrivalStatusCommand request, CancellationToken cancellationToken, bool saveChanges = true)
        {
            List<SupplierArrival> arrivals = await repository
               .GetQuery<SupplierArrival>()
               .Where(sa => request.SupplierArrivalIds.Contains(sa.SupplierArrivalId))
               .ToListAsync(cancellationToken);

            if (arrivals.Count > 0)
            {
                Dictionary<string, string> errorParams = new Dictionary<string, string>
                {
                    { "[supplierArrivalId]", string.Join(", ", request.SupplierArrivalIds) }
                };

                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.SupplierArrivalNotFound, errorParams, cancellationToken);
            }
            foreach (SupplierArrival? arrival in arrivals)
            {
                arrival.State = request.StatusId;
                arrival.Comment = request.Comment;

                await repository.UpdateAsync(arrival,false, cancellationToken: cancellationToken);
            }

            if(saveChanges) await repository.SaveChangesAsync(cancellationToken);
        }

        public async Task<string> CreateSupplierArrivalReceptionAsync(CreateSupplierArrivalReceptionCommand command, CancellationToken cancellationToken)
        {
            string login = userContext.UserName;
            await UpdateSupplierArrivalReceptionAsync(command.SupplierArrivalId, command.StatusId, command.Comment ?? string.Empty, command.NbPalette, command.NbColis, cancellationToken);
            if (command.Print)
            {
                List<SupplierArrivalRetail> retails = await repository
                    .GetQuery<SupplierArrivalRetail>()
                    .Where(r => r.SupplierArrivalId == command.SupplierArrivalId)
                    .ToListAsync(cancellationToken);

                if (retails.Count > 0)
                {
                    await repository.RemoveRangeAsync(retails, cancellationToken: cancellationToken);
                }
                List<int> createdRetailIds = new List<int>();
                for (int i = 0; i < command.NbEnsemble; i++)
                {
                    int retailId = await AddSupplierArrivalRetailAsync(command.SupplierArrivalId, login, cancellationToken);
                    createdRetailIds.Add(retailId);
                }
                string etiquettes = SupplierArrivalHelper.PrintEtiquette(command.SupplierArrivalId, createdRetailIds, command.SupplierName ?? string.Empty, command.CustomerCode ?? string.Empty);
                await SendMailToClient(command.SupplierArrivalId, command.Recipient!, command.SupplierName ?? string.Empty, command.NbPalette, command.NbColis);
                return etiquettes;
            }

            return string.Empty;
        }

        public async Task<Result> AddUpdateSupplierArrivalAsync(AddUpdateSupplierArrivalCommand cmd, CancellationToken cancellationToken)
        {
                string currentUser = await globalCustomerService.GetCurrentUserLoginAsync(cancellationToken);
                AddUpdateContactCommand contactCmd = new AddUpdateContactCommand
                {
                    Id = cmd.SupplierArrival.SupplierArrivalContactId ?? 0,
                    CustomerId = cmd?.SupplierArrivalContact.CustomerId ?? 0,
                    Name = cmd?.SupplierArrivalContact.Name,
                    Email = cmd?.SupplierArrivalContact.Email ?? string.Empty,
                    PhoneNumber = cmd?.SupplierArrivalContact.PhoneNumber ?? string.Empty,
                    Comment = cmd?.SupplierArrivalContact.Comment ?? string.Empty
                };

                if (cmd?.SupplierArrival.SupplierArrivalContactId != 1)
                {
                    Result contactResult = await AddUpdateContactAsync(contactCmd, cancellationToken , false);
                    if (!contactResult.IsSuccess)
                        return contactResult;
                }
                int contactId = contactCmd.Id > 0 ? contactCmd.Id : 0;

                SupplierArrival? entity;
                if (cmd?.SupplierArrival.SupplierArrivalId != 0)
                {
                    entity = await repository
                        .GetQuery<SupplierArrival>()
                        .FirstOrDefaultAsync(
                            sa => sa.SupplierArrivalId == cmd!.SupplierArrival.SupplierArrivalId,
                            cancellationToken);
                    if (entity == null)
                    {
                        Dictionary<string, string> errorParams = new Dictionary<string, string>
                        {
                            { "[supplierArrivalId]", cmd!.SupplierArrival.SupplierArrivalId.ToString(CultureInfo.InvariantCulture)}
                        };
                        throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.SupplierArrivalNotFound, errorParams, cancellationToken);
                    }

                    // update fields
                    entity.SupplierArrivalContactId = contactId;
                    entity.AppointmentDate = cmd!.SupplierArrival.AppointmentDate;
                    entity.SupplierName = cmd.SupplierArrival.SupplierName;
                    entity.CustomerId = cmd.SupplierArrival.CustomerId;
                    entity.PaletteCount = cmd.SupplierArrival.PaletteCount;
                    entity.PackCount = cmd.SupplierArrival.PackCount;
                    entity.Comment = cmd.SupplierArrival.Comment;
                    entity.WarehouseId = cmd.SupplierArrival.WarehouseId;
                    entity.SupplierOrderReference = cmd.SupplierArrival.SupplierOrderReference;
                    await repository.UpdateAsync<SupplierArrival>(entity,false, cancellationToken: cancellationToken);
                }
                else
                {
                    entity = new SupplierArrival
                    {
                        SupplierArrivalContactId = contactId,
                        AppointmentDate = cmd.SupplierArrival.AppointmentDate,
                        SupplierName = cmd.SupplierArrival.SupplierName,
                        CustomerId = cmd.SupplierArrival.CustomerId,
                        PaletteCount = cmd.SupplierArrival.PaletteCount,
                        PackCount = cmd.SupplierArrival.PackCount,
                        Comment = cmd.SupplierArrival.Comment,
                        WarehouseId = cmd.SupplierArrival.WarehouseId,
                        SupplierOrderReference = cmd.SupplierArrival.SupplierOrderReference,
                        CreatedDate = DateTime.Now,
                        CreatedLogin = currentUser,
                    };
                    await repository.AddAsync<SupplierArrival>(entity, false ,cancellationToken: cancellationToken);
                }

                await repository.SaveChangesAsync(cancellationToken);

                if (cmd.SendMail && !string.IsNullOrWhiteSpace(contactCmd.Email))
                {
                    Result mailsent = await mailService.SendEmailAsync(new MailRequest
                    {
                        FromEmail = "service.client@crosslog.com",
                        ToEmails = new List<string> { cmd.SupplierArrivalContact.Email ?? "" },
                        Subject = "Confirmation de votre Rendez vous",
                    });

                    if (!mailsent.IsSuccess)
                    {
                        throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.MailSendingError, cancellationToken);
                    }
                }

                return Result.Success(entity.SupplierArrivalId);
        }

        public async Task CancelAppointmentsAsync(CancelAppointmentsCommand command, CancellationToken cancellationToken=default)
        {
            List<SupplierArrivalResult> supplierArrivalResults = await GetSupplierArrivalForDayAsync(new GetSupplierArrivalForDayQuery
            {
                AppointmentDate = command!.Date,
                WarehouseId = command.WarehouseId,
                CustomerGroupId = command.CustomerGroupId
            }, cancellationToken);

            string mailTitle = "Arrivée fournisseur annulée/refusée du " + DateTime.Parse(command.Date, CultureInfo.InvariantCulture).ToString("D", CultureInfo.InvariantCulture);

            string bodyStart = new StringBuilder().AppendLine("Bonjour,<br><br>").AppendLine("Pour information/traitement, la/les arrivée(s) suivante(s) a/ont été annulée(s)/refusée(s)")
                .AppendLine("<br><br>").ToString();

            string bodyEnd = new StringBuilder().AppendLine("<br><br>").AppendLine("Cordialement,").AppendLine("<br>").Append("L'équipe CrossLog").ToString();

            foreach (SupplierArrivalResult result in supplierArrivalResults)
            {
                StringBuilder detailBuilder = new StringBuilder();

                if (result.State == (int)SupplierArrivalState.Attente)
                {
                    await UpdateSupplierArrivalStatusAsync(new UpdateSupplierArrivalStatusCommand
                    {
                        SupplierArrivalIds = new List<int>(result.SupplierArrivalId),
                        Comment = "Ne s'est pas présentée",
                        StatusId = (int)SupplierArrivalState.Attente,
                    }, cancellationToken , false);

                    detailBuilder
                        .Append("L'arrivée fournisseur ").Append(result.SupplierName).Append(" pour le client ").Append(result.CustomerName)
                        .Append(" ne s'est pas présentée.").Append("<br>");
                }
                else if (result.State == (int)SupplierArrivalState.Refusee)
                {
                    detailBuilder
                        .Append("L'arrivée fournisseur ").Append(result.SupplierName).Append(" pour le client ").Append(result.CustomerName)
                        .Append(" a été refusée. Commentaire: ").Append(result.Comment).Append("<br>");
                }
                else if (result.State == (int)SupplierArrivalState.Annulee)
                {
                    detailBuilder
                        .Append("L'arrivée fournisseur ").Append(result.SupplierName).Append(" pour le client ").Append(result.CustomerName)
                        .Append(" a été annulée. Commentaire: ").Append(result.Comment).Append("<br>");
                }
                string? customerEmail = (await globalCustomerService.GetCustomerByIdAsync(result.CustomerId , cancellationToken))?.CustomerEmail ?? string.Empty;
                List<string> emailList = customerEmail.Split(';', StringSplitOptions.RemoveEmptyEntries).Select(e => e.Trim()).ToList() ?? [];
                StringBuilder mailBodyBuilder = new StringBuilder().Append(bodyStart).Append(detailBuilder.ToString()).Append(bodyEnd);

                Result mailsent = await mailService.SendEmailAsync(new MailRequest
                {
                    ToEmails = emailList,
                    Subject = mailTitle,
                    Body = mailBodyBuilder.ToString()
                });
                if (!mailsent.IsSuccess)
                {
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.MailSendingError, cancellationToken);
                }
            }

            await repository.SaveChangesAsync(cancellationToken);
        }

        public async Task<List<SupplierArrivalContactResult>> GetContactsForCustomerAsync(int customerId, CancellationToken cancellationToken)
        => await repository.GetQuery<SupplierArrivalContact>()
                                       .Where(x => x.CustomerId == customerId)
                                       .Select(x => new SupplierArrivalContactResult
                                       {
                                           Id = x.SupplierArrivalContactId,
                                           Name = x.Name,
                                           Email = x.Email,
                                           PhoneNumber = x.PhoneNumber,
                                           Comment = x.Comment,
                                       }).OrderBy(x => x.Name)
                                       .ToListAsync(cancellationToken);

        public async Task AddProblemAsync(AddProblemCommand command, CancellationToken cancellationToken)
        {
            List<int> supplierIds = command.ArrivalRetailIds;
            string userName = await globalCustomerService.GetCurrentUserLoginAsync(cancellationToken);
            if (supplierIds.Count > 0)
            {
                foreach (int id in supplierIds)
                {
                    await UpdateArrivalRetailStatusAsync(id, 1, cancellationToken);
                    await SaveArrivalProblemCommunicationAsync(id, userName, command.Comment, 1, false, cancellationToken);
                }
                await repository.SaveChangesAsync(cancellationToken);
            }
            else throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.SelectItemsToProcess, cancellationToken);
        }
        
        public async Task<List<GetSupplierArrivalInProblemResult>> GetSupplierArrivalInProblemByCustomerGroupAsync(GetSupplierArrivalInProblemByCustomerGroupQuery query, CancellationToken cancellationToken)
        {
            List<Customer> customers = new();
            if (query.CustomerGroupId.HasValue)
            {
                customers = await GetCustomersOfWarehouseAsync(new GetCustomersOfWarehouseQuery
                {
                    WarehouseId = query.WarehouseId,
                    InternalCustomers = true,
                    ConsiderTestCustomersIfNoCustomerGroupIsSelected = true,
                    CustomerGroupId = (int)query.CustomerGroupId
                }, cancellationToken);
            }

            return await ConstructQueryAndGetSupplierArrivalInProblemAsync(customers, query.WarehouseId, query.State, query.CustomerGroupId, cancellationToken);
        }

        public async Task UpdateArrivalRetailStatusAsync(UpdateArrivalRetailStatusCommand command, CancellationToken cancellationToken)
        {
            foreach (int id in command!.ArrivalRetailIds)
            {
                await UpdateArrivalRetailStatusAsync(id, command.StatusId, cancellationToken);
            }
            await repository.SaveChangesAsync(cancellationToken);
        }
        
        public async Task<DateTime?> GetSupplierArrivalRetailDateAsync(int supplierArrivalRetailId, CancellationToken cancellationToken)
        => await repository.GetQuery<SupplierArrivalRetail>()
                .Where(x => x.SupplierArrivalRetailId == supplierArrivalRetailId)
                .Select(x => x.ActionDate)
                .FirstOrDefaultAsync(cancellationToken);

        public async Task<int> GetArrivalStateAsync(int arrivalId, CancellationToken cancellationToken = default)
        {
            var query =
                from retail in repository.GetQuery<SupplierArrivalRetail>()
                join arrival in repository.GetQuery<SupplierArrival>()
                    on retail.SupplierArrivalId equals arrival.SupplierArrivalId
                where retail.SupplierArrivalRetailId == arrivalId
                select new
                {
                    retail.State
                };

            var result = await query.FirstOrDefaultAsync(cancellationToken);

            return result?.State ?? 5;
        }
        private async Task UpdateArrivalRetailStatusAsync(int arrivalId, int newState, CancellationToken cancellationToken)
        {
            SupplierArrivalRetail? retail = await repository.GetQuery<SupplierArrivalRetail>()
                .FirstOrDefaultAsync(x => x.SupplierArrivalRetailId == arrivalId, cancellationToken);

            if (retail != null)
            {
                retail.State = newState;
                retail.ActionDate = DateTime.Now;
                await repository.UpdateAsync(retail, saveChanges: false, cancellationToken);
            }
        }
        
        private async Task<List<SupplierArrivalGridResult>> GetSupplierArrivalForDdlAsync(int month, int year, int warehouseId, CancellationToken cancellationToken)
         => await repository.GetSqlQuery<SupplierArrivalGridResult>(SupplierArrivalQueries.SQL_SUPPLIER_ARRIVAL_GET,
                new MySqlParameter("@Month", month),
                new MySqlParameter("@Year", year),
                new MySqlParameter("@WarehouseId", warehouseId))
                .ToListAsync(cancellationToken);
        
        private async Task<FirstDayOfWeekResult?> GetFirstDayOfWeekAsync(int year, int week, CancellationToken cancellationToken)
        => await repository.GetSqlQuery<FirstDayOfWeekResult>(SupplierArrivalQueries.SQL_FIRST_DAY_OF_WEEK_GET,
                new MySqlParameter("@Week", week),
                new MySqlParameter("@Year", year),
                new MySqlParameter("@FirstDayOfYear", year.ToString(CultureInfo.InvariantCulture) + "-01-01"))
                .FirstOrDefaultAsync(cancellationToken);

        
        private async Task<List<GetSupplierArrivalInProblemResult>> ConstructQueryAndGetSupplierArrivalInProblemAsync(List<Customer> customers, int warehouseId, int state, int? customerGroupId, CancellationToken cancellationToken)
        {
            string where = string.Empty;
            if (customers.Count != 0)
            {
                where = SupplierArrivalHelper.ConstructWhereClauseForCustomers(customers, "supplierarrival");
            }
            else if (customerGroupId.HasValue)
            {
                where = " and supplierarrival.customerId = -1 ";
            }

            return await repository.GetSqlQuery<GetSupplierArrivalInProblemResult>(
                string.Format(CultureInfo.InvariantCulture, SupplierArrivalQueries.SQL_CHECK_ARRIVAL_IN_PROBLEM_GET, where),
                new MySqlParameter("@State", state),
                new MySqlParameter("@WarehouseId", warehouseId))
                .ToListAsync(cancellationToken);
        }
        private async Task SaveArrivalProblemCommunicationAsync(int supplierArrivalRetailId, string userName, string communicationText, int isCrosslog, bool isReply, CancellationToken cancellationToken)
        {
            await SaveArrivalProblemCommunicationAsync(supplierArrivalRetailId, userName, communicationText, isCrosslog, cancellationToken);
            int? supplierArrivalId = await GetSupplierArrivalIdAsync(supplierArrivalRetailId, cancellationToken);
            string mailRecipient = await globalCustomerService.GetParameterValueAsync(userContext.CustomerId, AppConsts.ArrivalConsts.MAIL_ARRIVAGE, cancellationToken);
            string customerCode = await returnService.GetCustomerCodeByIdAsync(userContext.CustomerId);

            if (!string.IsNullOrEmpty(mailRecipient) && isCrosslog == 1)
            {
                string supplierName = await GetArrivalSupplierNameAsync(supplierArrivalId, cancellationToken);
                string mailTitle = "[" + customerCode + " - Probleme sur l'arrivée: " + supplierArrivalId + "] Traitement Arrivage fournisseur " + supplierName + " n° de l'ensemble: " + supplierArrivalRetailId;
                string mailBody = "Bonjour,<br><br>";
                if (isReply)
                {
                    mailBody += "L’entrepôt a apporté une réponse au traitement de l’arrivage n°" + supplierArrivalId + " du fournisseur " + supplierName + ". Vous pouvez retrouver l’ensemble des éléments relatif au problème sur notre Extranet.";
                }
                else
                {
                    mailBody += "L’entrepôt rencontre une difficulté dans le traitement de l’arrivage n°" + supplierArrivalId + " du fournisseur " + supplierName + ". Vous pouvez retrouver l’ensemble des éléments relatif au problème sur notre Extranet.";
                }
                mailBody += "<br><br>Cordialement<br>support@crosslog.com<br><br><br><br>Avertissement : ce mail est généré automatiquement. Merci de ne pas y répondre. Pour tout renseignement veuillez contacter votre responsable de compte";
                await mailService.SendEmailAsync(new MailRequest
                {
                    FromEmail = AppConsts.ArrivalConsts.SENDER_EMAIL,
                    ToEmails = new List<string> { mailRecipient },
                    Subject = mailTitle,
                    Body = mailBody
                });
            }
        }

        private async Task SaveArrivalProblemCommunicationAsync(int supplierArrivalRetailId, string userName, string communicationText, int isCrosslog, CancellationToken cancellationToken)
        => await repository.AddAsync(new SupplierArrivalCommunication
            {
                SupplierArrivalRetailId = supplierArrivalRetailId,
                Login = userName,
                CreatedDate = DateTime.Now,
                Message = communicationText,
                Type = isCrosslog
            }, saveChanges: false, cancellationToken);

        private async Task<string> GetArrivalSupplierNameAsync(int? supplierArrivalId, CancellationToken cancellationToken)
        => await repository.GetQuery<SupplierArrival>()
                .Where(x => x.SupplierArrivalId == supplierArrivalId)
                .AsNoTracking()
                .Select(x => x.SupplierName)
                .FirstOrDefaultAsync(cancellationToken) ?? string.Empty;

        private async Task<int?> GetSupplierArrivalIdAsync(int supplierArrivalRetailId, CancellationToken cancellationToken)
        => await repository.GetQuery<SupplierArrivalRetail>()
               .Where(x => x.SupplierArrivalRetailId == supplierArrivalRetailId)
               .AsNoTracking()
               .Select(x => (int?)x.SupplierArrivalId)
               .FirstOrDefaultAsync(cancellationToken);

        private async Task UpdateSupplierArrivalReceptionAsync(int supplierArrivalId, int state, string comment, int paletteCount, int packCount,
          CancellationToken cancellationToken = default)
        {
            SupplierArrival? arrival = await repository
                .GetQuery<SupplierArrival>()
                .FirstOrDefaultAsync(sa => sa.SupplierArrivalId == supplierArrivalId, cancellationToken);

            if (arrival == null)
            {
                Dictionary<string, string> errorParams = new Dictionary<string, string>
                {
                    { "[supplierArrivalId]", supplierArrivalId.ToString(CultureInfo.InvariantCulture) }
                };
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.SupplierArrivalNotFound, errorParams, cancellationToken);
            }

            arrival!.State = state;
            arrival.Comment = comment;
            arrival.PaletteCount = paletteCount;
            arrival.PackCount = packCount;
            await repository.UpdateAsync(arrival, cancellationToken: cancellationToken);
        }

        private async Task<int> AddSupplierArrivalRetailAsync(int supplierArrivalId, string login, CancellationToken cancellationToken)
        {
            DateTime now = DateTime.Now;
            SupplierArrivalRetail entity = new SupplierArrivalRetail
            {
                SupplierArrivalId = supplierArrivalId,
                CreatedDate = now,
                CreatedLogin = login,
                State = 0,
                ReceiptDate = now,
                ReceiptLogin = login,
                ActionDate = now,
                Type = 0
            };

            await repository.AddAsync(entity, cancellationToken: cancellationToken);

            return entity.SupplierArrivalRetailId;
        }

        private async Task SendMailToClient(int supplierArrivalId, string recipient, string supplierName, int nbPalette, int nbColis)
        {
            string mailBody = "Bonjour,<br><br>";
            mailBody += "Nous vous informons de la bonne livraison de " + nbPalette.ToString(CultureInfo.InvariantCulture) + " palette(s) et " + nbColis.ToString(CultureInfo.InvariantCulture) + " colis par le fournisseur " + supplierName + " ce jour.<br>Son n° n’arrivage est le " + supplierArrivalId.ToString();
            mailBody += "<br><br>Cordialement<br>support@crosslog.com<br><br><br><br>Avertissement : ce mail est généré automatiquement. Merci de ne pas y répondre. Pour tout renseignement veuillez contacter votre responsable de compte";

            Result mailsent = await mailService.SendEmailAsync(new MailRequest
            {
                FromEmail = "noreply@crosslog.fr",
                ToEmails = new List<string> { recipient ?? string.Empty },
                Subject = "[Réception Arrivage fournisseur] " + supplierName,
                Body = mailBody
            });
            if (!mailsent.IsSuccess)
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.MailSendingError);
            }
        }
    }
}