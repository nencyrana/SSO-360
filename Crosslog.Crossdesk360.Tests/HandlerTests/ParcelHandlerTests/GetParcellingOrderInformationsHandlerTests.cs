using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Parcel.Get;
using Crosslog.Crossdesk360.Domain.Shared;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;

namespace Crosslog.Crossdesk360.Tests.HandlerTests.ParcelHandlerTests
{
    public class GetParcelingOrderInformationHandlerTests
    {
        private readonly Mock<IParcelingService> _parcelingServiceMock = new();
        private readonly Mock<ILogger<GetParcelingOrderInformationHandler>> _loggerMock = new();

        private readonly GetParcelingOrderInformationHandler _handler;

        public GetParcelingOrderInformationHandlerTests()
        {
            _handler = new GetParcelingOrderInformationHandler(
                _parcelingServiceMock.Object,
                _loggerMock.Object
            );
        }

        [Fact]
        public async Task Handle_ShouldReturnSuccess_WhenParcelingDataIsRetrieved()
        {
            // Arrange
            var query = new GetParcelingOrderInformationQuery
            {
                Identifier = "ABC123",
                WarehouseId = 5
            };

            var expectedData = new { OrderNumber = "ABC123", Items = 10 };
            var expectedResult = Result.Success(expectedData, "Fetched");

            _parcelingServiceMock
                .Setup(x => x.GetParcelingOrderInformationAsync(query.Identifier, query.WarehouseId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedResult);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.IsSuccess.Should().BeTrue();
            result.Data.Should().BeEquivalentTo(expectedData);
            result.Message.Should().Be("Fetched");
        }
        [Fact]
        public async Task Handle_ShouldReturnFailure_WhenExceptionIsThrown()
        {
            // Arrange
            var query = new GetParcelingOrderInformationQuery
            {
                Identifier = "XYZ789",
                WarehouseId = 3
            };

            _parcelingServiceMock
                .Setup(x => x.GetParcelingOrderInformationAsync(query.Identifier, query.WarehouseId, It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("Something went wrong"));

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.IsSuccess.Should().BeFalse();
            result.Error.Code.Should().Be("error");
            result.Error.Description.Should().Be("Something went wrong");
        }
    }
}
