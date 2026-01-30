using Crosslog.Crossdesk360.API.Controllers;
using Crosslog.Crossdesk360.Application.Features.Localization.Add;
using Crosslog.Crossdesk360.Application.Features.Localization.Delete;
using Crosslog.Crossdesk360.Application.Features.Localization.Get;
using Crosslog.Crossdesk360.Application.Features.Localization.GetApplication;
using Crosslog.Crossdesk360.Application.Features.Localization.GetbyId;
using Crosslog.Crossdesk360.Application.Features.Localization.GetLanguage;
using Crosslog.Crossdesk360.Application.Features.Localization.Update;
using Crosslog.Crossdesk360.Application.Features.Menus.Get;
using Crosslog.Crossdesk360.Domain.Shared;
using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Tests.ControllerTests
{
    public class LocalizationControllerTests
    {
        private readonly Mock<IMediator> _mediatorMock;
        private readonly LocalizationController _controller;

        public LocalizationControllerTests()
        {
            _mediatorMock = new Mock<IMediator>();
            _controller = new LocalizationController(_mediatorMock.Object);
        }

        [Fact]
        public async Task GetAll_ShouldReturnOkResultWithLocalizations_WhenCalled()
        {
            // Arrange
            var result = Result.Success(new List<LocalizationLabelResult> { new LocalizationLabelResult { LocalizationLabelId = 1, Code = "TestLabel" } });
            _mediatorMock.Setup(m => m.Send(It.IsAny<GetAllLocalizationsQuery>(), It.IsAny<CancellationToken>())).ReturnsAsync(result);

            // Act
            var actionResult = await _controller.GetAll();

            // Assert
            actionResult.Should().BeOfType<ObjectResult>().Which.Value.Should().BeEquivalentTo(result);

        }

        [Fact]
        public async Task AddLocalization_ShouldReturnOkResult_WhenCommandIsValid()
        {
            // Arrange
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
            var result = Result.Success("Localization added successfully");
            _mediatorMock.Setup(m => m.Send(command, It.IsAny<CancellationToken>())).ReturnsAsync(result);

            // Act
            var actionResult = await _controller.AddLocalization(command);

            // Assert
            actionResult.Should().BeOfType<ObjectResult>().Which.Value.Should().BeEquivalentTo(result);

        }

        [Fact]
        public async Task GetLocalizationById_ShouldReturnOkResult_WhenLocalizationExists()
        {
            // Arrange
            var id = 1;
            var result = Result.Success(new LocalizationLabelResult { LocalizationLabelId = id, Code = "ExistingLabel" });
            _mediatorMock.Setup(m => m.Send(It.IsAny<GetLocalizationByIdQuery>(), It.IsAny<CancellationToken>())).ReturnsAsync(result);

            // Act
            var actionResult = await _controller.GetLocalizationById(id);

            // Assert
            actionResult.Should().BeOfType<ObjectResult>().Which.Value.Should().BeEquivalentTo(result);

        }

        [Fact]
        public async Task UpdateLocalization_ShouldReturnOkResult_WhenUpdateIsSuccessful()
        {
            // Arrange
            var command = new UpdateLocalizationCommand
            {
                LocalizationLabelId = 1,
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
            var result = Result.Success(true);
            _mediatorMock.Setup(m => m.Send(command, It.IsAny<CancellationToken>())).ReturnsAsync(result);

            // Act
            var actionResult = await _controller.UpdateLocalization(command);

            // Assert
            actionResult.Should().BeOfType<ObjectResult>().Which.Value.Should().BeEquivalentTo(result);

        }

        [Fact]
        public async Task DeleteLocalization_ShouldReturnOkResult_WhenDeleteIsSuccessful()
        {
            // Arrange
            var id = 1;
            var result = Result.Success(true);
            _mediatorMock.Setup(m => m.Send(It.IsAny<DeleteLocalizationCommand>(), It.IsAny<CancellationToken>())).ReturnsAsync(result);

            // Act
            var actionResult = await _controller.DeleteLocalization(id);

            // Assert
            actionResult.Should().BeOfType<ObjectResult>().Which.Value.Should().BeEquivalentTo(result);

        }

        [Fact]
        public async Task GetAllLanguages_ShouldReturnOkResultWithLanguages_WhenCalled()
        {
            // Arrange
            var result = Result.Success(new List<LanguageResult>
            {
            new LanguageResult{
                    LanguageId = 1,
                    Code = "en",
                    Name="English"
            },
            new LanguageResult{
                    LanguageId = 2,
                    Code = "fr",
                    Name="French"
            },
            });
            _mediatorMock.Setup(m => m.Send(It.IsAny<GetAllLanguagesQuery>(), It.IsAny<CancellationToken>())).ReturnsAsync(result);

            // Act
            var actionResult = await _controller.GetAllLanguages();

            // Assert
            actionResult.Should().BeOfType<ObjectResult>().Which.Value.Should().BeEquivalentTo(result);

        }

        [Fact]
        public async Task GetAllApplications_ShouldReturnOkResultWithApplications_WhenCalled()
        {
            // Arrange
            var result = Result.Success(new List<ApplicationResult> {

            new ApplicationResult
            {
                ApplicationId = 1,
                Name="App1"
            },
            new ApplicationResult
            {
                ApplicationId = 2,
                Name="App2"
            }

            });
            _mediatorMock.Setup(m => m.Send(It.IsAny<GetAllApplicationsQuery>(), It.IsAny<CancellationToken>())).ReturnsAsync(result);

            // Act
            var actionResult = await _controller.GetAllApplications();

            // Assert
            actionResult.Should().BeOfType<ObjectResult>().Which.Value.Should().BeEquivalentTo(result);

        }

    }
}
