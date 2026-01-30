using Crosslog.Crossdesk360.API.Controllers;
using Crosslog.Crossdesk360.Application.Features.QuickAccess.GetBrandList;
using Crosslog.Crossdesk360.Application.Features.QuickAccess.GetCarrierList;
using Crosslog.Crossdesk360.Application.Features.QuickAccess.GetCountries;
using Crosslog.Crossdesk360.Application.Features.QuickAccess.GetOrderStates;
using Crosslog.Crossdesk360.Application.Features.QuickAccess.GetParameterValue;
using Crosslog.Crossdesk360.Application.Features.QuickAccess.RefreshCacheVersion;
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
    public class QuickAccessControllerTests
    {
        private readonly Mock<IMediator> _mediatorMock;
        private readonly QuickAccessController _controller;

        public QuickAccessControllerTests()
        {
            _mediatorMock = new Mock<IMediator>();
            _controller = new QuickAccessController(_mediatorMock.Object);
        }

        [Fact]
        public async Task GetCountries_ShouldReturnOkResult_WhenQueryIsValid()
        {
            // Arrange
            var result = Result.Success(new List<GetCountriesResult> {
            new GetCountriesResult
            {
                CountryId = 1,
                Name="India"
            },
            new GetCountriesResult
            {
                CountryId = 2,
                Name="USA"
            }
            });
            _mediatorMock.Setup(m => m.Send(It.IsAny<GetCountriesQuery>(), It.IsAny<CancellationToken>())).ReturnsAsync(result);

            // Act
            var actionResult = await _controller.GetCountries();

            // Assert
            actionResult.Should().BeOfType<ObjectResult>().Which.Value.Should().BeEquivalentTo(result);
        }

        [Fact]
        public async Task GetOrderStates_ShouldReturnOkResult_WhenQueryIsValid()
        {
            // Arrange
            var result = Result.Success(new List<GetOrderStatesResult> {

                new GetOrderStatesResult {
                Code="Pending",
                Display=1,
                Label="test"

                },

                new GetOrderStatesResult {
                Code="Completed",
                Display=2,
                Label="test12"

                }


            });
            _mediatorMock.Setup(m => m.Send(It.IsAny<GetOrderStatesQuery>(), It.IsAny<CancellationToken>())).ReturnsAsync(result);

            // Act
            var actionResult = await _controller.GetOrderStates();

            // Assert
            actionResult.Should().BeOfType<ObjectResult>().Which.Value.Should().BeEquivalentTo(result);
        }

        [Fact]
        public async Task GetCarrierList_ShouldReturnOkResult_WhenQueryIsValid()
        {
            // Arrange
            var result = Result.Success(new List<GetCarrierListResult> {

                new GetCarrierListResult {

                CarrierCode="ABCTEST",
                Name="TEST123",
                Type=1

                },
                new GetCarrierListResult {

                CarrierCode="XYZTEST",
                Name="T123",
                Type=2

                }



            });
            _mediatorMock.Setup(m => m.Send(It.IsAny<GetCarrierListQuery>(), It.IsAny<CancellationToken>())).ReturnsAsync(result);

            // Act
            var actionResult = await _controller.GetCarrierList();

            // Assert
            actionResult.Should().BeOfType<ObjectResult>().Which.Value.Should().BeEquivalentTo(result);
        }

        [Fact]
        public async Task GetBrandList_ShouldReturnOkResult_WhenQueryIsValid()
        {
            // Arrange
            var result = Result.Success(new List<GetBrandListResult> {

            new GetBrandListResult {

            BrandId=1,
            Code="BrandA"
            },
            new GetBrandListResult {

            BrandId=2,
            Code="BrandB"
            }


            });
            _mediatorMock.Setup(m => m.Send(It.IsAny<GetBrandListQuery>(), It.IsAny<CancellationToken>())).ReturnsAsync(result);

            // Act
            var actionResult = await _controller.GetBrandList();

            // Assert
            actionResult.Should().BeOfType<ObjectResult>().Which.Value.Should().BeEquivalentTo(result);
        }

        [Fact]
        public async Task GetParameterValue_ShouldReturnOkResult_WhenQueryIsValid()
        {
            // Arrange
            var query = new GetParameterValueQuery { ParameterName = "SomeParameter" };
            var result = Result.Success("ParameterValue");
            _mediatorMock.Setup(m => m.Send(query, It.IsAny<CancellationToken>())).ReturnsAsync(result);

            // Act
            var actionResult = await _controller.GetParameterValue(query);

            // Assert
            actionResult.Should().BeOfType<ObjectResult>().Which.Value.Should().BeEquivalentTo(result);
        }

        [Fact]
        public async Task RefreshCacheVersion_ShouldReturnOkResult_WhenCommandIsValid()
        {
            // Arrange
            var command = new RefreshCacheVersionCommand { Key = "testkey" };
            var result = Result.Success("Cache refreshed successfully");
            _mediatorMock.Setup(m => m.Send(command, It.IsAny<CancellationToken>())).ReturnsAsync(result);

            // Act
            var actionResult = await _controller.RefreshCacheVersion(command);

            // Assert
            actionResult.Should().BeOfType<ObjectResult>().Which.Value.Should().BeEquivalentTo(result);
        }
    }
}
