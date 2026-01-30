using Crosslog.Crossdesk360.Application.Features.Reception.CheckArrivalState;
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
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Models;

namespace Crosslog.Crossdesk360.Application.Abstractions
{
    public interface ISupplierArrivalService
    {
        Task<List<GetSupplierArrivalInProblemResult>> GetSupplierArrivalInProblemAsync(int state, int? customerGroupId, bool IsByCustomerGroup, CancellationToken cancellationToken);
        Task<List<GetCommunicationForArrivalIdResult>?> GetCommunicationForArrivalIdAsync(int arrivalId, CancellationToken cancellationToken);
        Task<LoadCalendarDataResult> LoadCalendarDataAsync(int week, int month, int year, CancellationToken cancellationToken);
        Task<List<GetSupplierArrivalsToHandleResult>> GetSupplierArrivalsToHandleAsync(int? customerGroupId, CancellationToken cancellationToken);
        Task<List<GetSupplierArrivalToHandleByIdResult>> GetSupplierArrivalToHandleByIdAsync(int arrivalId,CancellationToken cancellationToken);
        Task<List<GetCustomerGroupsResult>> GetCustomerGroupsAsync(string customerGroupName, int? customerGroupTypeId, int? customerGroupId, CancellationToken cancellationToken);
        Task<GetSupplierArrivalByIdResult?> GetSupplierArrivalByIdAsync(int arrivalRetailId, CancellationToken cancellationToken = default);
        Task AddSupplierArrivalCommunicationAsync(AddSupplierArrivalCommunicationCommand command, CancellationToken cancellationToken = default);
        Task<Result> AddUpdateContactAsync(AddUpdateContactCommand command, CancellationToken cancellationToken , bool saveChanges = true);
        Task<Result> AddUpdateContactAsync(int customerId, AddUpdateContactCommand command, CancellationToken cancellationToken);
        Task<List<Customer>> GetCustomersOfWarehouseAsync(GetCustomersOfWarehouseQuery query, CancellationToken cancellationToken = default);
        Task<List<SupplierArrivalGridResult>> GetSupplierArrivalForWeekAsync(GetSupplierArrivalForWeekQuery query, CancellationToken cancellationToken);
        Task<List<SupplierArrivalResult>> GetSupplierArrivalForDayAsync(GetSupplierArrivalForDayQuery query, CancellationToken cancellationToken);
        Task<List<SupplierArrivalContactResult>> GetSupplierArrivalContactAsync(GetSupplierArrivalContactQuery query, CancellationToken cancellationToken);
        Task<string> CreateSupplierArrivalReceptionAsync(CreateSupplierArrivalReceptionCommand command, CancellationToken cancellationToken);
        Task UpdateSupplierArrivalStatusAsync(UpdateSupplierArrivalStatusCommand request, CancellationToken cancellationToken , bool saveChanges = true);
        Task<Result> AddUpdateSupplierArrivalAsync(AddUpdateSupplierArrivalCommand cmd, CancellationToken cancellationToken);
        Task CancelAppointmentsAsync(CancelAppointmentsCommand command, CancellationToken cancellationToken = default);
        Task<List<SupplierArrivalContactResult>> GetContactsForCustomerAsync(int customerId, CancellationToken cancellationToken);
        Task AddProblemAsync(AddProblemCommand command, CancellationToken cancellationToken);
        Task UpdateArrivalRetailStatusAsync(UpdateArrivalRetailStatusCommand command, CancellationToken cancellationToken);
        Task<List<GetSupplierArrivalInProblemResult>> GetSupplierArrivalInProblemByCustomerGroupAsync(GetSupplierArrivalInProblemByCustomerGroupQuery query, CancellationToken cancellationToken);
        Task<DateTime?> GetSupplierArrivalRetailDateAsync(int supplierArrivalRetailId, CancellationToken cancellationToken);
        Task<int> GetArrivalStateAsync(int arrivalId, CancellationToken cancellationToken = default);
    }
}