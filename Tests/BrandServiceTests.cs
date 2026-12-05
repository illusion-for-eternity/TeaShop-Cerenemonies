using System.Runtime.InteropServices;
using DataModel.Entities;
using Moq;
using Repositories.Contracts;
using ServiceContracts.DTO.Brand;
using ServiceContracts.DTO.Tea;
using Services;
using Xunit.Sdk;

namespace Tests;

public class BrandServiceTests
{
    private readonly Mock<IBrandRepository> _brandrepo = new();

    private BrandService CreateService()
    {
        return new BrandService(_brandrepo.Object);
    }

    #region AddBrand


    [Fact]
    public async Task AddBrand_NullBrandRequest_ThrowsArgumentNullException()
    {
        //Arrange
        var service = CreateService();
        BrandRequest? nullBrandRequest = null;

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentNullException>(() => service.AddBrand(nullBrandRequest));
    }

    [Fact]
    public async Task AddBrand_ValidBrandRequest_ReturnsExpectedResult()
    {
        // Arrange
        var service = CreateService();

        const string BRAND_NAME = "BestTea";
        const string COUNTRY = "China";
        Guid BRAND_ID = Guid.NewGuid();

        BrandRequest brandRequest = new BrandRequest() { Name = BRAND_NAME, Country = COUNTRY, };

        Brand brandFromAdd = new Brand() { BrandId = BRAND_ID, Name = BRAND_NAME, Country = COUNTRY, };

        BrandResponse expectedBrandResponse = new BrandResponse()
        { BrandId = BRAND_ID, Name = BRAND_NAME, Country = COUNTRY, };

        _brandrepo.Setup(a => a.AddEntity(It.Is<Brand>(b => b.Name == BRAND_NAME && b.Country == COUNTRY))).ReturnsAsync(brandFromAdd);

        // Act
        var actualBrandResponse = await service.AddBrand(brandRequest);

        // Assert
        Assert.Equivalent(expectedBrandResponse, actualBrandResponse, strict: true);
    }

    [Fact]
    public async Task AddBrand_ValidBrandRequest_GeneratesBrandId()
    {
        // Arrange
        var service = CreateService();

        BrandRequest brandRequest = new BrandRequest() { Name = "BestTea" };
        Brand brandFromAdd = new Brand();

        _brandrepo.Setup(a => a.AddEntity(It.IsAny<Brand>())).ReturnsAsync(brandFromAdd);

        // Act
        await service.AddBrand(brandRequest);

        // Assert
        _brandrepo.Verify(r => r.AddEntity(It.Is<Brand>(b => b.BrandId != Guid.Empty)), Times.Once);
    }

    [Fact]
    public async Task AddBrand_ValidBrandRequest_CallsBrandRepositoryAddEntityOnce()
    {
        // Arrange
        var service = CreateService();
        BrandRequest brandRequest = new BrandRequest() { Name = "BestTea" };
        Brand brandFromAdd = new Brand();

        _brandrepo.Setup(a => a.AddEntity(It.IsAny<Brand>())).ReturnsAsync(brandFromAdd);

        // Act
        await service.AddBrand(brandRequest);

        // Assert
        _brandrepo.Verify(r => r.AddEntity(It.IsAny<Brand>()), Times.Once);
    }

    [Fact]
    public async Task AddBrand_NullBrandRequest_CallsBrandRepositoryAddEntityNever()
    {
        // Arrange
        var service = CreateService();
        BrandRequest? nullBrandRequest = null;

        // Act
        await Record.ExceptionAsync(() => service.AddBrand(nullBrandRequest));

        // Assert
        _brandrepo.Verify(r => r.AddEntity(It.IsAny<Brand>()), Times.Never);
    }

    #endregion

    #region DeleteBrand

    [Fact]
    public async Task DeleteBrand_BrandGuidExists_ReturnTrue()
    {
        // Arrange
        var service = CreateService();
        Guid BRAND_ID = Guid.NewGuid();
        Brand brandFromRepoGet = new Brand() { BrandId = BRAND_ID, Name = "BestTea" };

        _brandrepo.Setup(g => g.GetEntity(It.Is<Guid?>(id => id == BRAND_ID))).ReturnsAsync(brandFromRepoGet);
        _brandrepo.Setup(d => d.DeleteEntity(It.Is<Brand>(b => b.BrandId == BRAND_ID))).ReturnsAsync(true);

        // Act
        var actual = await service.DeleteBrand(BRAND_ID);

        // Assert
        Assert.True(actual);
    }

    [Fact]
    public async Task DeleteBrand_BrandGuidDoesNotExist_ReturnFalse()
    {
        // Arrange
        var service = CreateService();
        Guid BRAND_ID = Guid.NewGuid();
        Brand? brandFromRepoGet = null;

        _brandrepo.Setup(g => g.GetEntity(It.IsAny<Guid?>())).ReturnsAsync(brandFromRepoGet);

        // Act
        var actual = await service.DeleteBrand(BRAND_ID);

        // Assert
        Assert.False(actual);
    }

    [Fact]
    public async Task DeleteBrand_BrandGuidDoesNotExist_CallsBrandRepositoryDeleteEntityNever()
    {
        // Arrange
        var service = CreateService();
        Guid BRAND_ID = Guid.NewGuid();
        Brand? brandFromRepoGet = null;

        _brandrepo.Setup(g => g.GetEntity(It.IsAny<Guid?>())).ReturnsAsync(brandFromRepoGet);

        // Act
        await service.DeleteBrand(BRAND_ID);

        // Assert
        _brandrepo.Verify(r => r.DeleteEntity(It.IsAny<Brand>()), Times.Never);
    }

    [Fact]
    public async Task DeleteBrand_BrandGuidExists_CallsBrandRepositoryDeleteEntityOnce()
    {
        // Arrange
        var service = CreateService();
        Guid BRAND_ID = Guid.NewGuid();
        Brand brandFromRepoGet = new Brand() { BrandId = BRAND_ID };

        _brandrepo.Setup(g => g.GetEntity(It.IsAny<Guid?>())).ReturnsAsync(brandFromRepoGet);
        _brandrepo.Setup(d => d.DeleteEntity(It.IsAny<Brand>())).ReturnsAsync(true);

        // Act
        await service.DeleteBrand(BRAND_ID);

        // Assert
        _brandrepo.Verify(r => r.DeleteEntity(It.IsAny<Brand>()), Times.Once);
    }

    [Fact]
    public async Task DeleteBrand_ValidBrandGuid_CallsBrandRepositoryGetEntityOnce()
    {
        // Arrange
        var service = CreateService();
        Guid BRAND_ID = Guid.NewGuid();
        Brand brandFromRepoGet = new Brand();

        _brandrepo.Setup(g => g.GetEntity(It.IsAny<Guid?>())).ReturnsAsync(brandFromRepoGet);
        _brandrepo.Setup(d => d.DeleteEntity(It.IsAny<Brand>())).ReturnsAsync(true);

        // Act
        await service.DeleteBrand(BRAND_ID);

        // Assert
        _brandrepo.Verify(r => r.GetEntity(It.IsAny<Guid?>()), Times.Once);
    }

    #endregion
}
