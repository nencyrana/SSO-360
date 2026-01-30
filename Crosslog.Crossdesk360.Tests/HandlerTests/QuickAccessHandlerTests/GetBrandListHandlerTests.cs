using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.QuickAccess.GetBrandList;
using Microsoft.Extensions.Logging;
using Moq;
namespace Crosslog.Crossdesk360.Tests.HandlerTests.QuickAccessHandlerTests
{
    public class GetBrandListHandlerTests
    {
        private readonly Mock<IQuickAccessService> _quickAccessServiceMock;
        private readonly Mock<ILogger<GetBrandListHandler>> _loggerMock;
        private readonly GetBrandListHandler _handler;

        public GetBrandListHandlerTests()
        {
            _quickAccessServiceMock = new Mock<IQuickAccessService>();
            _loggerMock = new Mock<ILogger<GetBrandListHandler>>();
            _handler = new GetBrandListHandler(_quickAccessServiceMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task Handle_ShouldReturnSuccessResult_WhenServiceReturnsData()
        {
            // Arrange
            var query = new GetBrandListQuery();
            var expectedBrands = new List<GetBrandListResult>
        {
            new() { Code = "A", Label = "Brand A" },
            new() { Code = "B", Label = "Brand B" }
        };

            _quickAccessServiceMock
                .Setup(service => service.GetBrandListAsync(query, It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedBrands);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.True(result.IsSuccess);
            var actualData = Assert.IsType<List<GetBrandListResult>>(result.Data);
            Assert.Equal(2, actualData.Count);
            Assert.Equal("Brand A", actualData[0].Label);
        }

        [Fact]
        public async Task Handle_ShouldReturnFailureResult_WhenExceptionIsThrown()
        {
            // Arrange
            var query = new GetBrandListQuery();

            _quickAccessServiceMock
                .Setup(service => service.GetBrandListAsync(query, It.IsAny<CancellationToken>()))
                .ThrowsAsync(new System.Exception("Something went wrong"));

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.True(result.IsFailure);
            Assert.Contains("Something went wrong", result.Error.Description);
        }
    }
}