using Crosslog.Crossdesk360.API.Controllers;
using Crosslog.Crossdesk360.Application.Features.Parcel.Finish;
using Crosslog.Crossdesk360.Application.Features.Parcel.Get;
using Crosslog.Crossdesk360.Application.Features.Parcel.GetPack;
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
    public class ParcelingControllerTests
    {
        private readonly Mock<IMediator> _mediatorMock;
        private readonly ParcelingController _controller;

        public ParcelingControllerTests()
        {
            _mediatorMock = new Mock<IMediator>();
            _controller = new ParcelingController(_mediatorMock.Object);
        }

        [Fact]
        public async Task GetParcelingOrderInformation_ShouldReturnOkResult_WhenQueryIsValid()
        {
            // Arrange
            var query = new GetParcelingOrderInformationQuery();
            var result = Result.Success(new GetParcelingOrderInformationResult { OrderNumber = "12345" });
            _mediatorMock.Setup(m => m.Send(query, It.IsAny<CancellationToken>())).ReturnsAsync(result);

            // Act
            var actionResult = await _controller.GetParcelingOrderInformation(query);

            // Assert
            actionResult.Should().BeOfType<ObjectResult>().Which.Value.Should().BeEquivalentTo(result);
        }

        [Fact]
        public async Task FinishParceling_ShouldReturnOkResult_WhenCommandIsValid()
        {
            // Arrange
            var command = new FinishParcelingCommand { Identificant = "BAC", CustomerId = 255 };
            var result = Result.Success("Parceling finished successfully");
            _mediatorMock.Setup(m => m.Send(command, It.IsAny<CancellationToken>())).ReturnsAsync(result);

            // Act
            var actionResult = await _controller.FinishParceling(command);

            // Assert
            actionResult.Should().BeOfType<ObjectResult>().Which.Value.Should().BeEquivalentTo(result);
        }

        [Fact]
        public async Task GetPackDetails_ShouldReturnOkResult_WhenPackExists()
        {
            // Arrange
            var id = 1;
            var result = Result.Success(new GetPackDetailsResult { OrderId = 1, PackNumber = "PACKQWE", OrderNumber = "ABC234" });
            _mediatorMock.Setup(m => m.Send(It.IsAny<GetPackDetailsQuery>(), It.IsAny<CancellationToken>())).ReturnsAsync(result);

            // Act
            var actionResult = await _controller.GetPackDetails(id);

            // Assert
            actionResult.Should().BeOfType<ObjectResult>().Which.Value.Should().BeEquivalentTo(result);
        }
    }
}
