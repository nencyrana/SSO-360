using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.QuickAccess.GetBrandList;
using Crosslog.Crossdesk360.Application.Features.QuickAccess.GetCarrierList;
using Crosslog.Crossdesk360.Application.Features.QuickAccess.GetCountries;
using Crosslog.Crossdesk360.Application.Features.QuickAccess.GetOrderStates;
using Crosslog.Crossdesk360.Application.Features.QuickAccess.GetParameterValue;
using Crosslog.Crossdesk360.Cache.Abstractions;
using Crosslog.Crossdesk360.Domain.Models;
using Crosslog.Crossdesk360.Infrastructure.Services;
using Moq;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Xunit;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Crosslog.Crossdesk360.Domain.Shared;
using System.Data;
using Crosslog.Crossdesk360.Domain.Helpers;
using Crosslog.Crossdesk360.Application.Features.Menus.Get;
using Microsoft.Extensions.Caching.Hybrid;

namespace Crosslog.Crossdesk360.Tests.ServiceTests
{
    public class QuickAccessServiceTests
    {
        private readonly Mock<IRepositoryFactory> _mockRepositoryFactory;
        private readonly Mock<IRepository> _mockRepository;
        private readonly Mock<ICacheService> _mockCacheService;
        private readonly Mock<IMenuService> _mockMenuService;
        private readonly Mock<ILocalizationService> _mockLocalizationService;
        private readonly Mock<IApplicationService> _mockApplicationService;
        private readonly QuickAccessService _quickAccessService;

        public QuickAccessServiceTests()
        {
            _mockRepositoryFactory = new Mock<IRepositoryFactory>();
            _mockRepository = new Mock<IRepository>();
            _mockCacheService = new Mock<ICacheService>();
            _mockMenuService = new Mock<IMenuService>();
            _mockLocalizationService = new Mock<ILocalizationService>();
            _mockApplicationService = new Mock<IApplicationService>();

            _mockRepositoryFactory.Setup(x => x.GlobalCustomerRepository()).Returns(_mockRepository.Object);

            _quickAccessService = new QuickAccessService(
                _mockRepositoryFactory.Object,
                _mockCacheService.Object,
                _mockMenuService.Object,
                _mockLocalizationService.Object,
                _mockApplicationService.Object
            );
        }

        [Fact]
        public async Task GetCountriesAsync_ShouldReturnCountryList()
        {
            // Arrange
            var testCountries = new List<Country>
            {
                new Country { CountryId = 1, Name = "USA" },
                new Country { CountryId = 2, Name = "Canada" }
            }.AsQueryable();

            var mockDbSet = testCountries.BuildMockDbSet();
            _mockRepository.Setup(x => x.GetQuery<Country>()).Returns(mockDbSet.Object);

            // Act
            var result = await _quickAccessService.GetCountriesAsync(CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Should().HaveCount(2);
            result[0].CountryId.Should().Be(1);
            result[0].Name.Should().Be("USA");
        }

        [Fact]
        public async Task GetOrderStatesAsync_ShouldReturnOrderStates()
        {
            // Arrange
            var testOrderStates = new List<GetOrderStatesResult>
    {
        new GetOrderStatesResult { Code = "ORDERED", Label = "Ordered" },
        new GetOrderStatesResult { Code = "SHIPPED", Label = "Shipped" }
    };

            // Update the mock to provide parameters
            _mockRepository.Setup(x => x.QueryAsync<GetOrderStatesResult>(
                    It.IsAny<string>(),   
                    It.IsAny<object>(),   
                    CommandType.Text      
                ))
                .ReturnsAsync(testOrderStates);

            var query = new GetOrderStatesQuery { LanguageId = 1 };

            // Act
            var result = await _quickAccessService.GetOrderStatesAsync(query, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Should().HaveCount(2);
            result[0].Code.Should().Be("ORDERED");
            result[0].Label.Should().Be("Ordered");
        }

        [Fact]
        public async Task GetCarrierListAsync_ShouldReturnCarrierList()
        {
            // Arrange
            var testCarriers = new List<GetCarrierListResult>
    {
        new GetCarrierListResult { CarrierCode = "CARRIER1", Name = "Carrier One" },
        new GetCarrierListResult { CarrierCode = "CARRIER2", Name = "Carrier Two" }
    };

            // Mock ResourceManager.Instance.CustomerId
            var mockCustomerId = 123; 
            var mockResourceManager = new Mock<IResourceManager>();
            mockResourceManager.Setup(rm => rm.CustomerId).Returns(255);

            // Mock the QueryAsync method
            _mockRepository.Setup(x => x.QueryAsync<GetCarrierListResult>(
                    It.IsAny<string>(),   
                    It.IsAny<object>(),  
                    CommandType.Text    
                ))
                .ReturnsAsync(testCarriers);

            var query = new GetCarrierListQuery { IsReturn = true };

            // Act
            var result = await _quickAccessService.GetCarrierListAsync(query, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Should().HaveCount(2);
            result[0].CarrierCode.Should().Be("CARRIER1");
            result[0].Name.Should().Be("Carrier One");
        }



        [Fact]
        public async Task GetBrandListAsync_ShouldReturnBrandList()
        {
            // Arrange
            var testBrands = new List<GetBrandListResult>
            {
                new GetBrandListResult { Code = "BRAND1", Label = "Brand One" },
                new GetBrandListResult { Code = "BRAND2", Label = "Brand Two" }
            };

            _mockRepository.Setup(x => x.QueryAsync<GetBrandListResult>(
                   It.IsAny<string>(),   
                   It.IsAny<object>(),   
                   CommandType.Text    
               ))
               .ReturnsAsync(testBrands);

            var query = new GetBrandListQuery();

            // Act
            var result = await _quickAccessService.GetBrandListAsync(query, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Should().HaveCount(2);
            result[0].Code.Should().Be("BRAND1");
            result[0].Label.Should().Be("Brand One");
        }
        [Fact]
        public async Task RefreshCacheVersionAsync_ShouldCallRefreshCacheData()
        {
            // Arrange
            _mockCacheService.Setup(x => x.UpdateVersionAsync(It.IsAny<string>(), default))
                             .Returns(Task.FromResult("Success")); 

            // Act
            var result = await _quickAccessService.RefreshCacheVersionAsync();

            // Assert
            result.Should().BeTrue();
            _mockCacheService.Verify(x => x.UpdateVersionAsync(It.IsAny<string>(), default), Times.AtLeastOnce);
        }



        [Fact]
        public async Task RefreshCacheDataAsync_ShouldSetCacheData()
        {
            // Arrange
            var key = AppConsts.CacheKeys.Menus;

            // Mocking the SetAsync method
            _mockCacheService.Setup(x => x.SetAsync(
                It.IsAny<string>(),                   
                It.IsAny<List<MenuCacheResult>>(),   
                It.IsAny<HybridCacheEntryOptions?>(), 
                It.IsAny<IEnumerable<string>>(),     
                It.IsAny<CancellationToken>()      
            ))
            .Returns(ValueTask.CompletedTask); 

            // Mocking GetAllMenusAsync
            _mockMenuService.Setup(x => x.GetAllMenusAsync(It.IsAny<CancellationToken>()))
                            .ReturnsAsync(new List<MenuCacheResult>());

            // Act
            var result = await _quickAccessService.RefreshCacheDataAsync(key, CancellationToken.None);

            // Assert
            result.Should().BeTrue();
            _mockCacheService.Verify(x => x.SetAsync(
                It.IsAny<string>(),
                It.IsAny<List<MenuCacheResult>>(),
                It.IsAny<HybridCacheEntryOptions?>(),
                It.IsAny<IEnumerable<string>>(),
                It.IsAny<CancellationToken>()
            ), Times.Once);
        }



    }
}
