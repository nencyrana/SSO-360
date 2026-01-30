using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Crosslog.Crossdesk360.Application.Features.Menus.Get;
using Crosslog.Crossdesk360.Application.Features.Localization.GetApplication;
using Crosslog.Crossdesk360.Domain.Shared;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;
using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Domain.Errors;

namespace Crosslog.Crossdesk360.Tests.HandlerTests.LocalizationHandlerTests
{
    public class GetAllApplicationsHandlerTests
    {
        private readonly Mock<IApplicationService> _applicationServiceMock;
        private readonly Mock<ILogger<GetAllApplicationsHandler>> _loggerMock;
        private readonly GetAllApplicationsHandler _handler;

        public GetAllApplicationsHandlerTests()
        {
            _applicationServiceMock = new Mock<IApplicationService>();
            _loggerMock = new Mock<ILogger<GetAllApplicationsHandler>>();
            _handler = new GetAllApplicationsHandler(_applicationServiceMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task Handle_ShouldReturnSuccessResult_WhenApplicationsExist()
        {
            // Arrange
            var applicationResults = new List<ApplicationResult>
            {
                new ApplicationResult { ApplicationId = 1, Name = "App1" },
                new ApplicationResult { ApplicationId = 2, Name = "App2" }
            };

            // Mock the application service to return some data
            _applicationServiceMock
                .Setup(s => s.GetAllAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(applicationResults);

            // The expected result from the handler
            var expectedResult = Result.Success(applicationResults);

            // Act
            var result = await _handler.Handle(new GetAllApplicationsQuery(), CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.IsSuccess.Should().BeTrue();
            result.Data.Should().BeEquivalentTo(applicationResults); // Verifying the data is returned as expected
        }

        [Fact]
        public async Task Handle_ShouldReturnFailureResult_WhenExceptionOccurs()
        {
            // Arrange
            var exceptionMessage = "Some error occurred";

            // Mock the application service to throw an exception
            _applicationServiceMock
                .Setup(s => s.GetAllAsync(It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception(exceptionMessage));

            // Expected failure result
            var expectedError = ClientErrors.InternalServerError(exceptionMessage);
            var expectedResult = Result.Failure(expectedError);

            // Act
            var result = await _handler.Handle(new GetAllApplicationsQuery(), CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.IsFailure.Should().BeTrue();
            result.Error.Should().BeEquivalentTo(expectedError); // Verifying the error is returned as expected
        }
    }
}
