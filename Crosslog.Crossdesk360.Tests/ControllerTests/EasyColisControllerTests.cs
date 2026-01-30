using Crosslog.Crossdesk360.API.Controllers;
using Crosslog.Crossdesk360.Application.Features.EasyColis;
using Crosslog.Crossdesk360.Domain.Shared;
using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Crosslog.Crossdesk360.Tests.ControllerTests
{
    public class EasyColisControllerTests
    {
        private readonly Mock<IMediator> _mediatorMock;
        private readonly EasyColisController _controller;

        public EasyColisControllerTests()
        {
            _mediatorMock = new Mock<IMediator>();
            _controller = new EasyColisController(_mediatorMock.Object);
        }

        [Fact]
        public async Task GetLatestPackForCustomer_ShouldReturnOkResult_WhenQueryIsValid()
        {
            // Arrange
            var result = Result.Success(new GetLatestPackForCustomerResult { OrderId = 1, PackNumber = "XYZ34", TrackingNumber = "TEST0987" , OrderNumber ="ABC12"});
            _mediatorMock.Setup(m => m.Send(It.IsAny<GetLatestPackForCustomerQuery>(), It.IsAny<CancellationToken>())).ReturnsAsync(result);

            // Act
            var actionResult = await _controller.GetLatestPackForCustomer();

            // Assert
            actionResult.Should().BeOfType<ObjectResult>().Which.Value.Should().BeEquivalentTo(result);
        }
    }
}
