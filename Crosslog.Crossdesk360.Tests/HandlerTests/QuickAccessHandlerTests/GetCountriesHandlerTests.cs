
using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.QuickAccess.GetCountries;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Shared;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;

namespace Crosslog.Crossdesk360.Tests.HandlerTests.QuickAccessHandlerTests
{
    public class GetCountriesHandlerTests
    {
        private readonly Mock<IQuickAccessService> _quickAccessServiceMock;
        private readonly Mock<ILogger<GetCountriesHandler>> _loggerMock;
        private readonly GetCountriesHandler _handler;

        public GetCountriesHandlerTests()
        {
            _quickAccessServiceMock = new Mock<IQuickAccessService>();
            _loggerMock = new Mock<ILogger<GetCountriesHandler>>();
            _handler = new GetCountriesHandler(_quickAccessServiceMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task Handle_ShouldReturnSuccessResult_WhenCountriesAreAvailable()
        {
            // Arrange
            var query = new GetCountriesQuery();
            var countryResults = new List<GetCountriesResult>
            {
                new GetCountriesResult { CountryId = 1, Name = "USA" },
                new GetCountriesResult { CountryId = 2, Name = "Canada" }
            };

            _quickAccessServiceMock
                .Setup(s => s.GetCountriesAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(countryResults);

            var expectedSuccessResult = Result.Success(countryResults);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeEquivalentTo(expectedSuccessResult);
        }

        [Fact]
        public async Task Handle_ShouldReturnFailureResult_WhenExceptionOccurs()
        {
            // Arrange
            var query = new GetCountriesQuery();
            var exceptionMessage = "Unexpected error";

            _quickAccessServiceMock
                .Setup(s => s.GetCountriesAsync(It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception(exceptionMessage));

            var expectedFailureResult = Result.Failure(ClientErrors.InternalServerError(exceptionMessage));

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeEquivalentTo(expectedFailureResult);
        }
    }
}
