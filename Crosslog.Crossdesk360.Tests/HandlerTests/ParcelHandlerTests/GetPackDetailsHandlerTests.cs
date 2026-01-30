using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Parcel.GetPack;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
namespace Crosslog.Crossdesk360.Tests.HandlerTests.ParcelHandlerTests
{
    public class GetPackDetailsHandlerTests
    {
        private readonly Mock<IParcelingService> _parcelingServiceMock = new();
        private readonly Mock<ILogger<GetPackDetailsHandler>> _loggerMock = new();
        private readonly Mock<IMessageService> _messageServiceMock = new();

        private readonly GetPackDetailsHandler _handler;

        public GetPackDetailsHandlerTests()
        {
            _handler = new GetPackDetailsHandler(
                _parcelingServiceMock.Object,
                _loggerMock.Object,
                _messageServiceMock.Object
            );
        }

        [Fact]
        public async Task Handle_ShouldReturnSuccess_WhenDataIsRetrieved()
        {
            // Arrange
            var query = new GetPackDetailsQuery { CustomerId = 123 };

            var expectedList = new List<GetPackDetailsResult>
        {
            new() { OrderId = 1, PackNumber = "Pack 1" },
            new() { OrderId = 2, PackNumber = "Pack 2" }
        };

            _parcelingServiceMock
                .Setup(x => x.GetPackDetails(query.CustomerId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedList);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.IsSuccess.Should().BeTrue();
            result.Data.Should().BeEquivalentTo(expectedList);
        }

        [Fact]
        public async Task Handle_ShouldReturnFailure_WhenExceptionIsThrown()
        {
            // Arrange
            var query = new GetPackDetailsQuery { CustomerId = 999 };

            _parcelingServiceMock
                .Setup(x => x.GetPackDetails(query.CustomerId, It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("Database error"));

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error.Code.Should().Be("error");
            result.Error.Description.Should().Be("Database error");
        }
    }
}
