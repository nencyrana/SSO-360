using Xunit;
using Moq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using Crosslog.Crossdesk360.Infrastructure.Services;
using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Cache.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Support.Ticket.History;
using Crosslog.Crossdesk360.Application.Features.Support.Ticket.Note.Get;
using Crosslog.Crossdesk360.Application.Features.Support.Ticket.View;
using Crosslog.Crossdesk360.Domain.Results;
using Refit;
using Microsoft.Extensions.Caching.Hybrid;


namespace Crosslog.Crossdesk360.Tests.ServiceTests
{ 
    public class TicketServiceTests
    {
        private readonly Mock<ISupportService> _supportServiceMock = new();
        private readonly Mock<ICacheService> _cacheServiceMock = new();
        private readonly Mock<IUserExternalAPIService> _userApiServiceMock = new();
        private readonly TicketService _service;

        public TicketServiceTests()
        {
            _service = new TicketService(_supportServiceMock.Object, _cacheServiceMock.Object, _userApiServiceMock.Object);
        }

        [Fact]
        public async Task TicketAssignmentHistoryAsync_ShouldReturnEmptyList_WhenNoData()
        {
            // Arrange
            var httpResponse = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{}")
            };

            var apiResponse = new ApiResponse<string>(
                httpResponse,
                "{}",               // This is the raw content you'll deserialize in your service
                new RefitSettings()
            );


            _supportServiceMock.Setup(x => x.TicketAssignmentHistory(It.IsAny<int>()))
                .ReturnsAsync(apiResponse);

            _cacheServiceMock.Setup(x => x.GetOrCreateAsync(
                It.IsAny<string>(),
                It.IsAny<object>(),
                It.IsAny<Func<object, CancellationToken, ValueTask<GetUsersResponse>>>(),
                It.IsAny<HybridCacheEntryOptions>(),
                It.IsAny<IEnumerable<string>>(),
                It.IsAny<CancellationToken>()))
                .ReturnsAsync(new GetUsersResponse { Users = new List<UsersListResponse>() });

            var result = await _service.TicketAssignmentHistoryAsync(new TicketHistoryQuery { TicketId = 1 }, CancellationToken.None);

            Assert.NotNull(result);
        }

        [Fact]
        public async Task GetTicketInfoAsync_ShouldReturnResult()
        {
            // Arrange
            var httpResponse = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{}")
            };

            var apiResponse = new ApiResponse<string>(
                httpResponse,
                "{}",               // This is the raw content you'll deserialize in your service
                new RefitSettings()
            );

            // Use Task.FromResult instead of .ReturnsAsync to avoid Moq ambiguity
            _supportServiceMock.Setup(x => x.GetTicketInfo(It.IsAny<int>()))
                .Returns(Task.FromResult(apiResponse));

            _cacheServiceMock.Setup(x => x.GetOrCreateAsync(
                It.IsAny<string>(),
                It.IsAny<object>(),
                It.IsAny<Func<object, CancellationToken, ValueTask<GetUsersResponse>>>(),
                It.IsAny<HybridCacheEntryOptions>(),
                It.IsAny<IEnumerable<string>>(),
                It.IsAny<CancellationToken>()))
                .ReturnsAsync(new GetUsersResponse());

            // Act
            var result = await _service.GetTicketInfoAsync(1, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
        }


        [Fact]
        public async Task GetTicketNoteAsync_ShouldReturnResult()
        {
            // Arrange
            var httpResponse = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{}")
            };

            var apiResponse = new ApiResponse<string>(
                httpResponse,
                "{}",               // This is the raw content you'll deserialize in your service
                new RefitSettings()
            );


            _supportServiceMock.Setup(x => x.GetTicketNote(It.IsAny<int>()))
                .ReturnsAsync(apiResponse);

            _cacheServiceMock.Setup(x => x.GetOrCreateAsync(
                It.IsAny<string>(),
                It.IsAny<object>(),
                It.IsAny<Func<object, CancellationToken, ValueTask<GetUsersResponse>>>(),
                It.IsAny<HybridCacheEntryOptions>(),
                It.IsAny<IEnumerable<string>>(),
                It.IsAny<CancellationToken>()))
                .ReturnsAsync(new GetUsersResponse());

            var result = await _service.GetTicketNoteAsync(1, CancellationToken.None);

            Assert.NotNull(result);
        }
}
}
