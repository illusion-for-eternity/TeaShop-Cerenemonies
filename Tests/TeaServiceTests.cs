using DataModel.Entities;
using Moq;
using Repositories.Contracts;
using ServiceContracts.DTO.Brand;
using ServiceContracts.DTO.Tea;
using Services;

namespace Tests;

public class TeaServiceTests
{
    private readonly Mock<IBrandRepository> _brandrepo = new();

    private readonly Mock<ITeaRepository> _tearepo = new();

    private TeaService CreateService()
    {
        return new TeaService(_tearepo.Object, _brandrepo.Object);
    }

    [Fact]
    public async Task AddTea_NullTeaRequest_TrowsArgumentNullException()
    {
        //Arrange
        var service = CreateService();
        TeaRequest? nullTeaRequest = null;

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentNullException>(() => service.AddTea(nullTeaRequest));
    }

    [Fact]
    public async Task AddTea_ValidTeaRequest_ReturnsExpectedResult()
    {
        //Arrange
        var service = CreateService();

        const string TEA_NAME = "tea";
        const string BRAND_NAME = "BestTea";
        Guid BRAND_ID = Guid.NewGuid();

        TeaRequest teaRequest = new TeaRequest() { Name = TEA_NAME, BrandId = BRAND_ID };
        Brand brandFromRepoGet = new Brand() { BrandId = BRAND_ID, Name = BRAND_NAME };
        BrandResponse brandResponse = new BrandResponse() { BrandId = BRAND_ID, Name = BRAND_NAME };
        TeaResponse expectedteaResponse = new TeaResponse() { Name = TEA_NAME, Brand = brandResponse };
        Tea teaFromRepoAdd = new Tea() { Name = TEA_NAME, Brand = brandFromRepoGet, BrandId = BRAND_ID };

        _brandrepo.Setup(g => g.GetEntity(It.Is<Guid>(b => b == teaRequest.BrandId))).ReturnsAsync(brandFromRepoGet);
        _tearepo.Setup(a => a.AddEntity(It.Is<Tea>(t => t.Name == TEA_NAME && t.BrandId == BRAND_ID))).ReturnsAsync(teaFromRepoAdd);

        // Act
        var actualTeaResponce = await service.AddTea(teaRequest);

        //Assert
        Assert.Equivalent(expectedteaResponse, actualTeaResponce, strict: true);
    }
}
