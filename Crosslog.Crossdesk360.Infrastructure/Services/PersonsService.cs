#region Using Directives
using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Person.Get;
using Crosslog.Crossdesk360.Domain.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
#endregion
namespace Crosslog.Crossdesk360.Infrastructure.Services
{
    public class PersonsService(ICrossAccessRepository repository) : IPersonsService
    {
        public async Task<List<GetPersonsResult>> GetPersonsAsync(GetPersonsQuery query, CancellationToken cancellationToken = default)
        {
            IQueryable<IdentityUserRole<int>> userRolesQuery = repository
                                .GetQuery<IdentityUserRole<int>>();

            if (query.Roles != null && query.Roles.Count > 0)
            {
                userRolesQuery = userRolesQuery.Where(ur => query.Roles.Contains(ur.RoleId));
            }

            List<int> userIds = await userRolesQuery
                                .Select(ur => ur.UserId)
                                .Distinct()
                                .ToListAsync(cancellationToken);

            IQueryable<ApplicationUser> usersQuery = repository
                            .GetQuery<ApplicationUser>()
                            .Where(user => userIds.Contains(user.Id));

            List<GetPersonsResult> persons = await usersQuery
                        .Select(user => new GetPersonsResult
                        {
                            Id = user.Id,
                            Login = user.UserName ?? string.Empty,
                            Email = user.Email ?? string.Empty,
                            Active = user.LockoutEnabled,
                            LanguageId = 1,
                            Password = user.PasswordHash ?? string.Empty,
                            CreatedDate = user.CreatedAt,
                            Token = user.SecurityStamp ?? string.Empty
                        })
                        .ToListAsync(cancellationToken);
            return persons;
        }
    }
}
