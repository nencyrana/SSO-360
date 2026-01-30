using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.Command;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.Query;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.Results;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Helpers;
using Crosslog.Crossdesk360.Domain.Models;
using Crosslog.Crossdesk360.Domain.Results;
using Crosslog.Crossdesk360.Domain.Shared;
using Crosslog.Crossdesk360.Infrastructure.Services;
using Crosslog.Crossdesk360.Resources;
using Crosslog.Crossdesk360.Tests;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using MockQueryable;
using Moq;
using Moq.Protected;
using System.Data;
using System.Reflection;
using System.Security.Claims;
using Xunit;
using static Crosslog.Crossdesk360.Application.Features.Stockage.Retour.Results.OrderReturnEntity;

namespace Crosslog.Crossdesk360.Tests.ServiceTests
{
    public class ReturnServiceTests
    {
        private readonly Mock<IRepositoryFactory> _mockRepositoryFactory;
        private readonly Mock<IRepository> _mockRepository;
        private readonly Mock<IToolsService> _mockToolsService;
        private readonly Mock<IAuthService> _mockAuthService;
        private readonly Mock<IPrintService> _mockPrintService;
        private readonly Mock<IPrinterService> _mockPrinterService;
        private readonly Mock<IMessageService> _mockMessageService;
        private readonly Mock<IHttpContextAccessor> _mockHttpContextAccessor;
        private readonly Mock<ReturnService> _mockReturnService;
        private readonly ReturnService _returnService;

        public ReturnServiceTests()
        {
            _mockRepositoryFactory = new Mock<IRepositoryFactory>();
            _mockRepository = new Mock<IRepository>();
            _mockToolsService = new Mock<IToolsService>();
            _mockAuthService = new Mock<IAuthService>();
            _mockPrintService = new Mock<IPrintService>();
            _mockPrinterService = new Mock<IPrinterService>();
            _mockMessageService = new Mock<IMessageService>();
            _mockHttpContextAccessor = new Mock<IHttpContextAccessor>();

            _mockRepositoryFactory.Setup(x => x.GlobalCustomerRepository()).Returns(_mockRepository.Object);

            _returnService = new ReturnService(
                _mockRepositoryFactory.Object,
                _mockToolsService.Object,
                _mockAuthService.Object,
                _mockPrintService.Object,
                _mockPrinterService.Object,
                _mockMessageService.Object);
        }

        [Fact]
        public async Task GetOrderReturnAsync_ReturnsSuccess_WhenReturnExists()
        {
            // Arrange
            var returnNumber = "RET123";
            var customerId = 456;

            var returnEntity = new OrderReturnEntity
            {
                OrderReturnId = 1,
                ReturnNumber = returnNumber
            };

            var returnLines = new List<LineEntity>
        {
            new LineEntity { OrderReturnRetailId = 1, Code = "Item 1" }
        };

            var returnEvents = new List<EventEntity>
        {
            new EventEntity { ReturnNumber = "test", State = "Created" }
        };

            var returnServiceMock = new Mock<ReturnService>(
          _mockRepositoryFactory.Object,
          _mockToolsService.Object,
          _mockAuthService.Object,
          _mockPrintService.Object,
          _mockPrinterService.Object,
          _mockMessageService.Object
      )
            { CallBase = true };

            returnServiceMock
                .Setup(x => x.GetOrdersReturnAsync(returnNumber, customerId))
                .ReturnsAsync(returnEntity);

            returnServiceMock
                .Setup(x => x.GetOrderReturnRetailWithInformationAsync(customerId, returnNumber))
                .ReturnsAsync(returnLines);

            returnServiceMock
                .Setup(x => x.GetOrderReturnEventsAsync(returnEntity.OrderReturnId))
                .ReturnsAsync(returnEvents);

            // Act
            var result = await returnServiceMock.Object.GetOrderReturnAsync(returnNumber, customerId);

            // Assert
            Assert.True(result.IsSuccess);
            var value = Assert.IsType<OrderReturnEntity>(result.Data);
            Assert.Equal(returnLines, value.Lines);
            Assert.Equal(returnEvents, value.Events);
        }

        [Fact]
        public async Task GetOrderReturnAsync_ShouldThrowException_WhenNotFound()
        {
            // Arrange
            var returnNumber = "NOTFOUND";
            _mockRepository.Setup(x => x.QueryAsync<OrderReturnEntity>(
                It.IsAny<string>(),
                It.IsAny<object>(), It.IsAny<CommandType>()))
                .ReturnsAsync(new List<OrderReturnEntity>());

            // Act & Assert
            await Assert.ThrowsAsync<Exception>(() =>
                _returnService.GetOrderReturnAsync(returnNumber, 255));
        }

        [Fact]
        public async Task GetCustomerOrderAsync_ShouldReturnOrders_ForCustomer255()
        {
            // Arrange
            var query = new GetCustomerOrderQuery();
            var expectedResult = new List<RetourRechercheResult>
            {
                new RetourRechercheResult { OrderNumber = "ORDER123", CustomerId = 255 }
            };

            _mockRepository.Setup(x => x.QueryAsync<RetourRechercheResult>(
                It.IsAny<string>(),
                It.Is<object>(p => (int)p.GetType().GetProperty("CustomerId").GetValue(p) == 255), It.IsAny<CommandType>()))
                .ReturnsAsync(expectedResult);

            // Act
            var result = await _returnService.GetCustomerOrderAsync(query, 255);

            // Assert
            result.Should().HaveCount(1);
            result.First().CustomerId.Should().Be(255);
        }

        [Fact]
        public async Task GenerateCustomerReturnAsync_ShouldReturnSuccess_WhenReturnExists()
        {
            // Arrange
            var command = new GenerateCustomerReturnCommand
            {
                OrderNumber = "ORD123",
                OrderReturnId = 1,
                Login = "user"
            };

            var customerId = 456;
            TestHttpContextHelper.SetCustomerIdHeader(customerId);
            var orderReturns = new List<OrderReturn>
                {
                    new OrderReturn
                    {
                        CustomerId = customerId,
                        OrderNumber = "ORD123",
                        ReturnNumber = "RET_ORD123",
                        State = 10,
                        OrderReturnId = 1
                    }
                }.AsQueryable();

            var mockDbSet = orderReturns.BuildMock();

            _mockRepository
                .Setup(x => x.GetQuery<OrderReturn>())
                .Returns(mockDbSet);
            _mockRepositoryFactory
                .Setup(x => x.GlobalCustomerRepository())
                .Returns(_mockRepository.Object);

            var mockReturnService = new Mock<ReturnService>(
                _mockRepositoryFactory.Object,
                _mockToolsService.Object,
                _mockAuthService.Object,
                _mockPrintService.Object,
                _mockPrinterService.Object,
                _mockMessageService.Object
            )
            { CallBase = true };
            mockReturnService
                .Setup(x => x.GetParameterValueAsync("annonce_retour_required", customerId, It.IsAny<CancellationToken>()))
                .ReturnsAsync("1");

            // Act
            var result = await mockReturnService.Object.GenerateCustomerReturnAsync(command);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal("RET_ORD123", result.Data);
        }

        [Fact]
        public async Task CreateEnsembleAsync_ShouldReturnGroupNumber_WhenPrinterAndGroupNumberAreAvailable()
        {
            // Arrange
            var customerId = 123;
            var returnNumber = "RET123";
            var printerName = "ZebraPrinter";
            var productCode = "PROD123";
            var expectedGroupNumber = "GROUP001";
            var printerUrl = "http://printer-url";

            var command = new CreateEnsembleCommand
            {
                ReturnNumber = returnNumber,
                PrinterName = printerName,
                ProductCode = productCode
            };

            TestHttpContextHelper.SetCustomerIdHeader(customerId);

            _mockPrinterService
                .Setup(x => x.GetPrintersAsync(printerName))
                .ReturnsAsync(new PrinterAddress { Url = printerUrl });

            var mockService = new Mock<ReturnService>(
                _mockRepositoryFactory.Object,
                _mockToolsService.Object,
                _mockAuthService.Object,
                _mockPrintService.Object,
                _mockPrinterService.Object,
                _mockMessageService.Object
            )
            { CallBase = true };

            mockService
                .Protected()
                .Setup<Task<string>>("GetNewGroupNumberAsync",
                    ItExpr.Is<int>(id => id == customerId),
                    ItExpr.Is<string>(code => code == productCode),
                    ItExpr.Is<string>(name => name == printerName),
                    ItExpr.Is<string>(url => url == printerUrl),
                    ItExpr.Is<string>(s => s == ""),
                    ItExpr.Is<string>(fixedStr => fixedStr == "Doux Me"),
                    ItExpr.Is<int>(i => i == 20),
                    ItExpr.Is<string>(rn => rn == returnNumber),
                    ItExpr.Is<string>(s => s == "")
                )
                .ReturnsAsync(expectedGroupNumber);

            // Act
            var result = await mockService.Object.CreateEnsembleAsync(command);

            // Assert
            Assert.Equal(expectedGroupNumber, result);
        }

        [Fact]
        public async Task GetOrderReturnMotiveAsync_ShouldReturnFilteredMotives_WhenFilterIsAppliedAndActiveOnly()
        {
            // Arrange
            var customerId = 123;
            var cancellationToken = CancellationToken.None;
            var filterParam = "M1,M2";
            var motives = new List<OrderReturnMotive>
    {
        new OrderReturnMotive { OrderReturnMotiveId = 1, Code = "M1", Label = "Reason A", Display = 1, DisplaySorting = 2 },
        new OrderReturnMotive { OrderReturnMotiveId = 2, Code = "M2", Label = "Reason B", Display = 1, DisplaySorting = 0 },
        new OrderReturnMotive { OrderReturnMotiveId = 3, Code = "M3", Label = "Reason C", Display = 1, DisplaySorting = 1 }, // should be filtered out
        new OrderReturnMotive { OrderReturnMotiveId = 4, Code = "M1", Label = "Reason D", Display = 0, DisplaySorting = 3 }  // filtered by Display
    }.AsQueryable();

            var mockDbSet = motives.BuildMock();

            _mockRepository
                .Setup(x => x.GetQuery<OrderReturnMotive>())
                .Returns(mockDbSet);

            _mockRepositoryFactory
                .Setup(x => x.GlobalCustomerRepository())
                .Returns(_mockRepository.Object);

            var mockService = new Mock<ReturnService>(
                _mockRepositoryFactory.Object,
                _mockToolsService.Object,
                _mockAuthService.Object,
                _mockPrintService.Object,
                _mockPrinterService.Object,
                _mockMessageService.Object
            )
            { CallBase = true };

            mockService
                .Setup(x => x.GetParameterValueAsync(AppConsts.CustomerParameters.FilterReturnMotives, customerId, cancellationToken))
                .ReturnsAsync(filterParam);

            // Act
            var result = await mockService.Object.GetOrderReturnMotiveAsync(customerId, getMotiveActive: true, cancellationToken);

            // Assert
            var list = result.ToList();
            Assert.Equal(2, list.Count); // M1 and M2 with Display = 1
            Assert.Contains(list, m => m.Code == "M1" && m.Label == "Reason A");
            Assert.Contains(list, m => m.Code == "M2" && m.Label == "Reason B");
        }

        [Fact]
        public async Task UpdateOrderReturnAsync_ShouldUpdateCommentAndMotive()
        {
            // Arrange
            var command = new UpdateOrderReturnCommand
            {
                OrderReturnId = 1,
                MotiveCode = "NEW_MOTIVE",
                Comment = "Updated comment"
            };

            var orderReturn = new OrderReturn { OrderReturnId = 1 };

            _mockRepository.Setup(x => x.GetQuery<OrderReturn>())
                .Returns(new List<OrderReturn> { orderReturn }.AsQueryable().BuildMockDbSet().Object);

            // Act
            var result = await _returnService.UpdateOrderReturnAsync(command);

            // Assert
            result.Should().BeTrue();
            orderReturn.OrderReturnMotiveCode.Should().Be("NEW_MOTIVE");
            orderReturn.Comment.Should().Be("Updated comment");
        }

    }
}