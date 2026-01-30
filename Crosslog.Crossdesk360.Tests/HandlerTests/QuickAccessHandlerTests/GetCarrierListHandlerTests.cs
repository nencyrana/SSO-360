using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.QuickAccess.GetCarrierList;
using Microsoft.Extensions.Logging;
using Moq;
namespace Crosslog.Crossdesk360.Tests.HandlerTests.QuickAccessHandlerTests
{
    public class GetCarrierListHandlerTests
    {
        private readonly Mock<IQuickAccessService> _quickAccessServiceMock;
        private readonly Mock<ILogger<GetCarrierListHandler>> _loggerMock;
        private readonly GetCarrierListHandler _handler;

        public GetCarrierListHandlerTests()
        {
            _quickAccessServiceMock = new Mock<IQuickAccessService>();
            _loggerMock = new Mock<ILogger<GetCarrierListHandler>>();
            _handler = new GetCarrierListHandler(_quickAccessServiceMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task Handle_ShouldReturnSuccess_WhenServiceReturnsData()
        {
            // Arrange
            var query = new GetCarrierListQuery();
            var expectedData = new List<GetCarrierListResult>
        {
            new() { CarrierCode = "A", Name = "UPS" },
            new() { CarrierCode = "B", Name = "FedEx" }
        };

            _quickAccessServiceMock
                .Setup(x => x.GetCarrierListAsync(query, default))
                .ReturnsAsync(expectedData);

            // Act
            var result = await _handler.Handle(query, default);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(expectedData, result.Data);
        }

        [Fact]
        public async Task Handle_ShouldReturnFailure_WhenExceptionThrown()
        {
            // Arrange
            var query = new GetCarrierListQuery();
            var exceptionMessage = "Something went wrong";

            _quickAccessServiceMock
                .Setup(x => x.GetCarrierListAsync(query, default))
                .ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _handler.Handle(query, default);

            // Assert
            Assert.True(result.IsFailure);
            Assert.Contains(exceptionMessage, result.Error.Description);
        }
    }
}