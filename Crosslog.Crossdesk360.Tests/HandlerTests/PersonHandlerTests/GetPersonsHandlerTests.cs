using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Person.Get;
using Crosslog.Crossdesk360.Domain.Shared;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;

namespace Crosslog.Crossdesk360.Tests.HandlerTests.PersonHandlerTests
{
    public class GetPersonsHandlerTests
    {
        private readonly Mock<IPersonsService> _personsServiceMock = new();
        private readonly Mock<ILogger<GetPersonsHandler>> _loggerMock = new();
        private readonly GetPersonsHandler _handler;

        public GetPersonsHandlerTests()
        {
            _handler = new GetPersonsHandler(_personsServiceMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task Handle_ShouldReturnSuccess_WhenDataIsRetrieved()
        {
            // Arrange
            var query = new GetPersonsQuery { Roles = [1, 2] };

            var expectedData = Result.Success(new List<GetPersonsResult>
        {
            new() { Login = "john", Email = "john@gmail.com" },
            new() { Login = "doe", Email = "doe@gmail.com" }
        });

            _personsServiceMock
                .Setup(x => x.GetPersonsAsync(query, It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedData);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.IsSuccess.Should().BeTrue();
            result.Data.Should().BeEquivalentTo(expectedData.Data);
        }

        [Fact]
        public async Task Handle_ShouldReturnFailure_WhenExceptionThrown()
        {
            // Arrange
            var query = new GetPersonsQuery { Roles = [1, 2] };

            _personsServiceMock
                .Setup(x => x.GetPersonsAsync(query, It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("Database failure"));

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error.Description.Should().Be("Database failure");
        }
    }
}
