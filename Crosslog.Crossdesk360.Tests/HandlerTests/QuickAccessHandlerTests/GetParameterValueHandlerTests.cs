using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.QuickAccess.GetParameterValue;
using Crosslog.Crossdesk360.Common.Abstractions;
using Microsoft.Extensions.Logging;
using Moq;
namespace Crosslog.Crossdesk360.Tests.HandlerTests.QuickAccessHandlerTests
{
    public class GetParameterValueHandlerTests
    {
        private readonly Mock<IGlobalCustomerService> _globalCustomerService;
        private readonly Mock<IUserContext> _userContext;
        private readonly Mock<ILogger<GetParameterValueHandler>> _loggerMock;
        private readonly GetParameterValueHandler _handler;

        public GetParameterValueHandlerTests()
        {
            _globalCustomerService = new Mock<IGlobalCustomerService>();
            _loggerMock = new Mock<ILogger<GetParameterValueHandler>>();
            _userContext = new Mock<IUserContext>();
            _handler = new GetParameterValueHandler(_globalCustomerService.Object, _userContext.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task Handle_ReturnsSuccess_WhenServiceReturnsDictionary()
        {
            // Arrange
            var query = new GetParameterValueQuery();
            var expectedData = new Dictionary<string, string>
        {
            { "Theme", "Dark" },
            { "PageSize", "20" }
        };

            _globalCustomerService
                .Setup(x => x.GetParametersValueAsync(255, query.ParameterName, default, null))
                .ReturnsAsync(expectedData);

            // Act
            var result = await _handler.Handle(query, default);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(expectedData, result.Data);
        }

        [Fact]
        public async Task Handle_ReturnsFailure_WhenExceptionIsThrown()
        {
            // Arrange
            var query = new GetParameterValueQuery();
            var exceptionMessage = "Database unavailable";

            _globalCustomerService
                .Setup(x => x.GetParametersValueAsync(255, query.ParameterName, default, null))
                .ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _handler.Handle(query, default);

            // Assert
            Assert.True(result.IsFailure);
            Assert.Contains(exceptionMessage, result.Error.Description);
        }
    }
}
