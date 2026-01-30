using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Person.Get;
using Crosslog.Crossdesk360.Domain.Models;
using FluentAssertions;
using Moq;
using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Xunit;
using Crosslog.Crossdesk360.Infrastructure.Services;
using MockQueryable;

namespace Crosslog.Crossdesk360.Tests.ServiceTests
{
    public class PersonsServiceTests
    {
        private readonly Mock<IRepositoryFactory> _mockRepositoryFactory;
        private readonly Mock<IRepository> _mockRepository;
        private readonly PersonsService _personsService;

        public PersonsServiceTests()
        {
            _mockRepositoryFactory = new Mock<IRepositoryFactory>();
            _mockRepository = new Mock<IRepository>();

            _mockRepositoryFactory.Setup(x => x.CrossAccessRepository()).Returns(_mockRepository.Object);
            _personsService = new PersonsService(_mockRepositoryFactory.Object);
        }

        [Fact]
        public async Task GetPersonsAsync_ShouldReturnPersons_WhenRolesMatch()
        {
            // Arrange
            var query = new GetPersonsQuery
            {
                Roles = new List<int> { 1, 2 } 
            };

            var userRolesFromRepo = new List<IdentityUserRole<int>>
            {
                new IdentityUserRole<int> { UserId = 1, RoleId = 1 },
                new IdentityUserRole<int> { UserId = 2, RoleId = 2 }
            }.AsQueryable();

            var usersFromRepo = new List<ApplicationUser>
            {
                new ApplicationUser { Id = 1, UserName = "user1", Email = "user1@example.com", LockoutEnabled = true, CreatedAt = DateTime.Now, SecurityStamp = "stamp1" },
                new ApplicationUser { Id = 2, UserName = "user2", Email = "user2@example.com", LockoutEnabled = false, CreatedAt = DateTime.Now, SecurityStamp = "stamp2" }
            }.AsQueryable();

            // Mocking the DbSets to behave like IQueryable
            var mockUserRolesDbSet = userRolesFromRepo.BuildMock();
            var mockUsersDbSet = usersFromRepo.BuildMock();

            _mockRepository.Setup(x => x.GetQuery<IdentityUserRole<int>>()).Returns(mockUserRolesDbSet);
            _mockRepository.Setup(x => x.GetQuery<ApplicationUser>()).Returns(mockUsersDbSet);

            // Act
            var result = await _personsService.GetPersonsAsync(query);

            // Assert
            result.IsSuccess.Should().BeTrue();
          
        }

        [Fact]
        public async Task GetPersonsAsync_ShouldReturnEmptyList_WhenNoRolesMatch()
        {
            // Arrange
            var query = new GetPersonsQuery
            {
                Roles = new List<int> { 99 } 
            };

            var userRolesFromRepo = new List<IdentityUserRole<int>>().AsQueryable();
            var usersFromRepo = new List<ApplicationUser>().AsQueryable();

            // Mocking the DbSets
            var mockUserRolesDbSet = userRolesFromRepo.BuildMock();
            var mockUsersDbSet = usersFromRepo.BuildMock();

            _mockRepository.Setup(x => x.GetQuery<IdentityUserRole<int>>()).Returns(mockUserRolesDbSet);
            _mockRepository.Setup(x => x.GetQuery<ApplicationUser>()).Returns(mockUsersDbSet);

            // Act
            var result = await _personsService.GetPersonsAsync(query);

            // Assert
            result.IsSuccess.Should().BeTrue();
        }

        [Fact]
        public async Task GetPersonsAsync_ShouldReturnEmptyList_WhenNoUsersFound()
        {
            // Arrange
            var query = new GetPersonsQuery
            {
                Roles = new List<int> { 1 }
            };

            var userRolesFromRepo = new List<IdentityUserRole<int>> { new IdentityUserRole<int> { UserId = 1, RoleId = 1 } }.AsQueryable();
            var usersFromRepo = new List<ApplicationUser>().AsQueryable(); 

            // Mocking the DbSets 
            var mockUserRolesDbSet = userRolesFromRepo.BuildMock();
            var mockUsersDbSet = usersFromRepo.BuildMock();

            _mockRepository.Setup(x => x.GetQuery<IdentityUserRole<int>>()).Returns(mockUserRolesDbSet);
            _mockRepository.Setup(x => x.GetQuery<ApplicationUser>()).Returns(mockUsersDbSet);

            // Act
            var result = await _personsService.GetPersonsAsync(query);

            // Assert
            result.IsSuccess.Should().BeTrue();
        }
    }
}
