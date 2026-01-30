using Crosslog.Crossdesk360.API.Controllers;
using Crosslog.Crossdesk360.Application.Features.Person.Get;
using Crosslog.Crossdesk360.Domain.Shared;
using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Crosslog.Crossdesk360.Tests.ControllerTests
{
    public class PersonsControllerTests
    {
        private readonly Mock<IMediator> _mediatorMock;
        private readonly PersonsController _controller;

        public PersonsControllerTests()
        {
            _mediatorMock = new Mock<IMediator>();
            _controller = new PersonsController(_mediatorMock.Object);
        }

        [Fact]
        public async Task GetPersons_ShouldReturnOkResult_WhenQueryIsValid()
        {
            // Arrange
            var query = new GetPersonsQuery();
            var result = Result.Success();
           

            _mediatorMock.Setup(m => m.Send(query, It.IsAny<CancellationToken>())).ReturnsAsync(result);

            // Act
            var actionResult = await _controller.GetPersons(query);

            // Assert
            actionResult.Should().BeOfType<ObjectResult>().Which.Value.Should().BeEquivalentTo(result);
        }
    }
}
