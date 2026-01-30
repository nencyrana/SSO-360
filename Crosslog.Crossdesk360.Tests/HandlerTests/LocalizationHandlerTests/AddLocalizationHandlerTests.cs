using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Localization.Add;
using Crosslog.Crossdesk360.Domain.Shared;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;

namespace Crosslog.Crossdesk360.Tests.HandlerTests.LocalizationHandlerTests
{
    public class AddLocalizationHandlerTests
    {
        private readonly Mock<ILocalizationService> _localizationServiceServiceMock;
        private readonly Mock<IMessageService> _messageServiceMock;
        private readonly Mock<ILogger<AddLocalizationHandler>> _loggerMock;
        private readonly AddLocalizationHandler _handler;

        public AddLocalizationHandlerTests()
        {
            _localizationServiceServiceMock = new Mock<ILocalizationService>();
            _loggerMock = new Mock<ILogger<AddLocalizationHandler>>();
            _messageServiceMock = new Mock<IMessageService>();
            _handler = new AddLocalizationHandler(_localizationServiceServiceMock.Object, _loggerMock.Object, _messageServiceMock.Object);
        }

        [Fact]
        public async Task Handle_AddUser_SuccessResult()
        {
            //Arrange
            var command = new AddLocalizationCommand
            {
                Code = "TESTCODE",
                ApplicationId = 1,
                ApplicationName = "Crossdesk360",
                Translations = new List<LocalizationInput>
                {
                    new LocalizationInput
                    {
                        LanguageId = 1,
                        Text ="Test Code"
                    },
                    new LocalizationInput
                    {
                        LanguageId = 2,
                        Text ="Code de test"
                    }
                }
            };

            int expectedLocalizationLabelId = 1001; // Mocked new localization label ID
            _localizationServiceServiceMock
                .Setup(s => s.AddLocalizationAsync(command, It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedLocalizationLabelId); // Service returns int

            var expectedResult = Result.Success(expectedLocalizationLabelId); // Handler should return Result<int>

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeEquivalentTo(expectedResult);
        }


    }
}
