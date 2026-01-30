using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Support.Ticket.History;
using Crosslog.Crossdesk360.Application.Features.Support.Ticket.Note.Get;
using Crosslog.Crossdesk360.Application.Features.Support.Ticket.View;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Results;
using Crosslog.Crossdesk360.Domain.Shared;
using System.Net;
using System.Text.Json;

namespace Crosslog.Crossdesk360.Infrastructure.Services
{
    public class TicketService(ISupportService supportService,
        ICacheService cacheService,
        ICustomExceptionService customExceptionService,
        IUserExternalAPIService userExternalAPIService) : ITicketService
    {
        public async Task<List<TicketAssignmentHistoryResult>> TicketAssignmentHistoryAsync(TicketHistoryQuery command, CancellationToken cancellationToken)
        {
            Refit.ApiResponse<string> response = await supportService.TicketAssignmentHistory(command!.TicketId);
            using JsonDocument doc = JsonDocument.Parse(response.Content!);
            if (!doc.RootElement.TryGetProperty("data", out JsonElement dataElement))
            {
                return new List<TicketAssignmentHistoryResult>();
            }

            List<TicketHistoryResult> ticketAssignments = JsonSerializer.Deserialize<List<TicketHistoryResult>>(dataElement,new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<TicketHistoryResult>();

            GetUsersResponse? supportUsers = await cacheService.GetOrSetAsync(AppConsts.CacheKeys.SupportUsers,async token => await GetSupportUsers(),token: cancellationToken);

            Dictionary<int, string> usersDictionary = supportUsers!.Users?.ToDictionary(u => u.Id, u => $"{u.FirstName} {u.LastName}".Trim()) ?? new Dictionary<int, string>();

            return ticketAssignments.Select(a => new TicketAssignmentHistoryResult
            {
                Id = a.Id,
                TicketId = a.TicketId,
                UserId = a.UserId,
                UserName = usersDictionary.TryGetValue(a.UserId, out string? userName) ? userName : "Unknown",
                AssignedBy = a.AssignedBy,
                AssignedUserName = usersDictionary.TryGetValue(a.AssignedBy, out string? assignedByName) ? assignedByName : "Unknown",
                AssignedAt = a.AssignedAt,
                CreatedAt = a.CreatedAt,
                UpdatedAt = a.UpdatedAt,
                DeletedAt = a.DeletedAt,
                Ticket = a.Ticket
            }).ToList();
        }

        public async Task<Result> GetTicketInfoAsync(int id, CancellationToken ctx)
        {
            Refit.ApiResponse<string> response = await supportService.GetTicketInfo(id);

            if (!response.IsSuccessStatusCode)
            {
                ApiErrorResponse? error = JsonSerializer.Deserialize<ApiErrorResponse>(response?.Error?.Content!);
                throw await customExceptionService.ThrowCustomExceptionAsync(new Error("500", error?.ExceptionMessage!, (int)HttpStatusCode.InternalServerError) ,ctx); 
            }

            using JsonDocument doc = JsonDocument.Parse(response!.Content!);
            if (!doc.RootElement.TryGetProperty("data", out JsonElement dataElement))
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.TicketNotFound, ctx);
            }

            ViewTicketResult? ticketInfo = JsonSerializer.Deserialize<ViewTicketResult>(dataElement,new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? null;

            GetUsersResponse? supportUsers = await cacheService.GetOrSetAsync(
              AppConsts.CacheKeys.SupportUsers,
              async token => await GetSupportUsers(),
              token: ctx);

            if (supportUsers != null && ticketInfo != null)
            {
                ticketInfo.TicketComments = (ticketInfo!.TicketComments ?? [])
                                            .OrderByDescending(x => x.CreatedAt)
                                            .ToList();

                Dictionary<int, string> usersDictionary = supportUsers.Users?
                   .ToDictionary(u => u.Id, u => $"{u.FirstName} {u.LastName}".Trim()) ?? new Dictionary<int, string>();

                UsersListResponse? user = supportUsers!.Users?.FirstOrDefault(x => x.Id == ticketInfo!.UserId);
                if (user != null)
                {
                    ticketInfo!.User = new TicketCustomerDetailResult
                    {
                        Id = user.Id,
                        UserName = $"{user.FirstName} {user.LastName}",
                        Email = user.Email,
                        Mobile = user.PhoneNumber
                    };
                }

                ticketInfo!.TicketComments.ForEach(x => x.UserName = usersDictionary.TryGetValue(x.UserId, out string? userName) ? userName : "Unknown");
            }

            return ticketInfo != null ? Result.Success(ticketInfo) : Result.Failure(ClientErrors.TicketNotFound);
        }

        public async Task<Result> GetTicketNoteAsync(int ticketId, CancellationToken ctx)
        {
            Refit.ApiResponse<string> response = await supportService.GetTicketNote(ticketId);

            if (!response.IsSuccessStatusCode)
            {
                ApiErrorResponse? error = JsonSerializer.Deserialize<ApiErrorResponse>(response?.Error?.Content!);
                throw await customExceptionService.ThrowCustomExceptionAsync(new Error("500", error?.ExceptionMessage!, (int)HttpStatusCode.InternalServerError), ctx);
            }

            using JsonDocument doc = JsonDocument.Parse(response!.Content!);
            if (!doc.RootElement.TryGetProperty("data", out JsonElement dataElement))
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.TicketNotFound, ctx);
            }

            List<TicketNoteResult>? ticketNotes = JsonSerializer.Deserialize<List<TicketNoteResult>>(dataElement,new JsonSerializerOptions { PropertyNameCaseInsensitive = false }) ?? null;

            GetUsersResponse? supportUsers = await cacheService.GetOrSetAsync(AppConsts.CacheKeys.SupportUsers,async token => await GetSupportUsers(), token: ctx);

            if (supportUsers != null && ticketNotes?.Count > 0)
            {
                Dictionary<int, string> usersDictionary = supportUsers.Users?.ToDictionary(u => u.Id, u => $"{u.FirstName} {u.LastName}".Trim()) ?? new Dictionary<int, string>();
                ticketNotes.ForEach(x => x.UserName = usersDictionary.TryGetValue(x.UserId, out string? userName) ? userName : "Unknown");
            }

            return Result.Success(ticketNotes);
        }

        private async Task<GetUsersResponse?> GetSupportUsers()
        {
            Refit.ApiResponse<ApiResult<GetUsersResponse>> response = await userExternalAPIService.GetSupportUsers();
            if (response.IsSuccessStatusCode && response.Content is not null && response.Content.IsSuccess)
            {
                ApiResult<GetUsersResponse> result = response.Content!;
                return result.Data!;
            }
            return null;
        }
    }
}
