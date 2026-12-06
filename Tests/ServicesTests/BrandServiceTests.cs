using System.Runtime.InteropServices;
using DataModel.Entities;
using Moq;
using Repositories.Contracts;
using ServiceContracts.DTO.Brand;
using ServiceContracts.DTO.Tea;
using Services;
using Xunit.Sdk;

namespace Tests.ServicesTests
{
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

        #region GetAllBrands

        [Fact]
        public async Task GetAllBrands_EmptyBrandsList_ReturnsEmptyList()
        {
            // Arrange
            var service = CreateService();
            List<Brand> brandListFromGetAll = new List<Brand>();
            _brandrepo.Setup(g => g.GetAllEntities()).ReturnsAsync(brandListFromGetAll.AsQueryable());

            // Act
            var actualBrandList = await service.GetAllBrands();

            // Assert
            Assert.Empty(actualBrandList);
        }

        [Fact]
        public async Task GetAllBrands_BrandsListWithBrands_ReturnsExpectedCount()
        {
            // Arrange
            var service = CreateService();
            List<Brand> brandListFromGetAll = new List<Brand>()
        {
            new Brand() { Name = "Brand-1" },
            new Brand() { Name = "Brand-2" }
        };
            const int EXPECTED_LIST_COUNT = 2;

            _brandrepo.Setup(g => g.GetAllEntities()).ReturnsAsync(brandListFromGetAll.AsQueryable());

            // Act
            var actualBrandList = await service.GetAllBrands();

            // Assert
            Assert.Equal(EXPECTED_LIST_COUNT, actualBrandList.Count);
        }

        [Fact]
        public async Task GetAllBrands_BrandsListWithBrands_ReturnsExpectedResult()
        {
            // Arrange
            var service = CreateService();
            const string BRAND_NAME = "BestTea";
            List<Brand> brandListFromGetAll = new List<Brand>() { new Brand() { Name = BRAND_NAME } };
            List<BrandResponse> expectedBrandList = new List<BrandResponse>() { new BrandResponse() { Name = BRAND_NAME } };

            _brandrepo.Setup(g => g.GetAllEntities()).ReturnsAsync(brandListFromGetAll.AsQueryable());

            // Act
            var actualBrandList = await service.GetAllBrands();

            // Assert
            Assert.Equivalent(expectedBrandList, actualBrandList, strict: true);
        }

        [Fact]
        public async Task GetAllBrands_CallsRepositoryGetAllOnce()
        {
            // Arrange
            var service = CreateService();
            List<Brand> brandListFromGetAll = new List<Brand>();

            _brandrepo.Setup(g => g.GetAllEntities()).ReturnsAsync(brandListFromGetAll.AsQueryable());

            // Act
            await service.GetAllBrands();

            // Assert
            _brandrepo.Verify(g => g.GetAllEntities(), Times.Once);
        }

        #endregion

        #region GetBrandByIdAsync

        [Fact]
        public async Task GetBrandByIdAsync_BrandIdExists_ReturnsExpectedResult()
        {
            // Arrange
            var service = CreateService();
            Guid BRAND_ID = Guid.NewGuid();
            const string BRAND_NAME = "BestTea";
            Brand brandFromGet = new Brand() { BrandId = BRAND_ID, Name = BRAND_NAME, };
            BrandResponse expectedBrandResponse = new BrandResponse() { BrandId = BRAND_ID, Name = BRAND_NAME, };

            _brandrepo.Setup(g => g.GetEntity(It.Is<Guid?>(id => id == BRAND_ID))).ReturnsAsync(brandFromGet);

            // Act
            var actualBrand = await service.GetBrandByIdAsync(BRAND_ID);

            // Assert
            Assert.Equivalent(expectedBrandResponse, actualBrand, strict: true);
        }

        [Fact]
        public async Task GetBrandByIdAsync_BrandIdDoesNotExist_ReturnsNull()
        {
            // Arrange
            var service = CreateService();
            Guid BRAND_ID = Guid.NewGuid();
            Brand? brandFromGet = null;

            _brandrepo.Setup(g => g.GetEntity(It.Is<Guid?>(id => id == BRAND_ID))).ReturnsAsync(brandFromGet);

            // Act
            var actualBrand = await service.GetBrandByIdAsync(BRAND_ID);

            // Assert
            Assert.Null(actualBrand);
        }

        [Fact]
        public async Task GetBrandByIdAsync_BrandWithTeas_ReturnsExpectedTeas()
        {
            // Arrange
            var service = CreateService();
            Guid BRAND_ID = Guid.NewGuid();
            Guid TEA_ID = Guid.NewGuid();
            Brand brandFromGet = new Brand()
            {
                BrandId = BRAND_ID,
                Teas = new List<Tea>() { new Tea() { TeaId = TEA_ID, BrandId = BRAND_ID } }
            };
            List<TeaResponse> expectedTeas = new List<TeaResponse>() { new TeaResponse() { TeaId = TEA_ID, } };

            _brandrepo.Setup(g => g.GetEntity(It.Is<Guid?>(id => id == BRAND_ID))).ReturnsAsync(brandFromGet);

            // Act
            var actualBrand = await service.GetBrandByIdAsync(BRAND_ID);

            // Assert
            Assert.Equivalent(expectedTeas, actualBrand?.Teas, strict: true);
        }

        [Fact]
        public async Task GetBrandByIdAsync_CallsRepositoryGetEntityOnce()
        {
            // Arrange
            var service = CreateService();
            Guid BRAND_ID = Guid.NewGuid();
            Brand brandFromGet = new Brand();

            _brandrepo.Setup(g => g.GetEntity(It.IsAny<Guid?>())).ReturnsAsync(brandFromGet);

            // Act
            await service.GetBrandByIdAsync(BRAND_ID);

            // Assert
            _brandrepo.Verify(g => g.GetEntity(It.IsAny<Guid?>()), Times.Once);
        }

        #endregion

        #region GetBrandTeas

        [Fact]
        public async Task GetBrandTeas_BrandIdDoesNotExist_ThrowsArgumentException()
        {
            // Arrange
            var service = CreateService();
            Guid BRAND_ID = Guid.NewGuid();
            Brand? brandFromGet = null;

            _brandrepo.Setup(g => g.GetEntity(It.Is<Guid?>(id => id == BRAND_ID))).ReturnsAsync(brandFromGet);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => service.GetBrandTeas(BRAND_ID));
        }

        [Fact]
        public async Task GetBrandTeas_BrandWithEmptyTeasList_ReturnsEmptyList()
        {
            // Arrange
            var service = CreateService();
            Guid BRAND_ID = Guid.NewGuid();
            Brand brandFromGet = new Brand() { BrandId = BRAND_ID, Teas = new List<Tea>() };

            _brandrepo.Setup(g => g.GetEntity(It.IsAny<Guid?>())).ReturnsAsync(brandFromGet);

            // Act
            var actualTeas = await service.GetBrandTeas(BRAND_ID);

            // Assert
            Assert.Empty(actualTeas!);
        }

        [Fact]
        public async Task GetBrandTeas_BrandWithNullTeasList_ReturnsEmptyList()
        {
            // Arrange
            var service = CreateService();
            Guid BRAND_ID = Guid.NewGuid();
            Brand brandFromGet = new Brand() { BrandId = BRAND_ID, Teas = null };

            _brandrepo.Setup(g => g.GetEntity(It.IsAny<Guid?>())).ReturnsAsync(brandFromGet);

            // Act
            var actualTeas = await service.GetBrandTeas(BRAND_ID);

            // Assert
            Assert.Empty(actualTeas!);
        }

        [Fact]
        public async Task GetBrandTeas_BrandWithTeas_ReturnsExpectedResult()
        {
            // Arrange
            var service = CreateService();
            Guid BRAND_ID = Guid.NewGuid();
            Guid TEA_ID = Guid.NewGuid();
            Brand brandFromGet = new Brand()
            {
                BrandId = BRAND_ID,
                Teas = new List<Tea>() { new Tea() { TeaId = TEA_ID } }
            };
            List<TeaResponse> expectedTeas = new List<TeaResponse>() { new TeaResponse() { TeaId = TEA_ID } };

            _brandrepo.Setup(g => g.GetEntity(It.Is<Guid?>(id => id == BRAND_ID))).ReturnsAsync(brandFromGet);

            // Act
            var actualTeas = await service.GetBrandTeas(BRAND_ID);

            // Assert
            Assert.Equivalent(expectedTeas, actualTeas, strict: true);
        }

        [Fact]
        public async Task GetBrandTeas_CallsRepositoryGetEntityOnce()
        {
            // Arrange
            var service = CreateService();
            Guid BRAND_ID = Guid.NewGuid();
            Brand brandFromGet = new Brand();

            _brandrepo.Setup(g => g.GetEntity(It.IsAny<Guid?>())).ReturnsAsync(brandFromGet);

            // Act
            await service.GetBrandTeas(BRAND_ID);

            // Assert
            _brandrepo.Verify(g => g.GetEntity(BRAND_ID), Times.Once);
        }

        #endregion

        #region UpdateBrandAsync

        [Fact]
        public async Task UpdateBrandAsync_ValidBrandRequest_ReturnsExpectedResult()
        {
            // Arrange
            var service = CreateService();
            Guid BRAND_ID = Guid.NewGuid();
            BrandRequest brandRequestToUpdate = new BrandRequest()
            {
                BrandId = BRAND_ID,
                Name = "NewBrand",
                Country = "Japan",
                Founded = new DateOnly(2010, 1, 1)
            };
            Brand brandFromRepoGet = new Brand()
            {
                BrandId = BRAND_ID,
                Name = "OldBrand",
                Country = "China",
                Founded = new DateOnly(2000, 2, 1)
            };
            Brand brandFromRepoUpdate = new Brand()
            {
                BrandId = BRAND_ID,
                Name = "NewBrand",
                Country = "Japan",
                Founded = new DateOnly(2010, 1, 1)
            };
            BrandResponse expectedBrand = new BrandResponse()
            {
                BrandId = BRAND_ID,
                Name = "NewBrand",
                Country = "Japan",
                Founded = new DateOnly(2010, 1, 1)
            };

            _brandrepo.Setup(g => g.GetEntity(It.Is<Guid?>(id => id == BRAND_ID))).ReturnsAsync(brandFromRepoGet);
            _brandrepo.Setup(u => u.UpdateEntity(It.IsAny<Brand>())).ReturnsAsync(brandFromRepoUpdate);

            // Act
            var actualBrand = await service.UpdateBrandAsync(BRAND_ID, brandRequestToUpdate);

            // Assert
            Assert.Equivalent(expectedBrand, actualBrand, strict: true);
        }

        [Fact]
        public async Task UpdateBrandAsync_NullBrandRequest_ThrowsArgumentNullException()
        {
            // Arrange
            var service = CreateService();
            Guid BRAND_ID = Guid.NewGuid();
            BrandRequest? brandRequest = null;

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentNullException>(() => service.UpdateBrandAsync(BRAND_ID, brandRequest!));
        }

        [Fact]
        public async Task UpdateBrandAsync_BrandIdDoesNotExist_ThrowsArgumentException()
        {
            // Arrange
            var service = CreateService();
            Guid BRAND_ID = Guid.NewGuid();
            BrandRequest brandRequest = new BrandRequest();
            Brand? brandFromRepoGet = null;

            _brandrepo.Setup(g => g.GetEntity(It.Is<Guid?>(id => id == BRAND_ID))).ReturnsAsync(brandFromRepoGet);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => service.UpdateBrandAsync(BRAND_ID, brandRequest));
        }

        [Fact]
        public async Task UpdateBrandAsync_NullBrandRequest_CallsRepositoryNever()
        {
            // Arrange
            var service = CreateService();
            Guid BRAND_ID = Guid.NewGuid();
            BrandRequest? brandRequest = null;

            // Act
            await Record.ExceptionAsync(() => service.UpdateBrandAsync(BRAND_ID, brandRequest));

            // Assert
            _brandrepo.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task UpdateBrandAsync_BrandIdDoesNotExist_CallsBrandRepositoryUpdateEntityNever()
        {
            // Arrange
            var service = CreateService();
            Guid BRAND_ID = Guid.NewGuid();
            BrandRequest brandRequest = new BrandRequest();
            Brand? brandFromRepoGet = null;

            _brandrepo.Setup(g => g.GetEntity(It.Is<Guid?>(id => id == BRAND_ID))).ReturnsAsync(brandFromRepoGet);

            // Act
            await Record.ExceptionAsync(() => service.UpdateBrandAsync(BRAND_ID, brandRequest));

            // Assert
            _brandrepo.Verify(r => r.UpdateEntity(It.IsAny<Brand>()), Times.Never);
        }

        [Fact]
        public async Task UpdateBrandAsync_ValidBrandRequest_CallsBrandRepositoryUpdateEntityOnce()
        {
            // Arrange
            var service = CreateService();
            Guid BRAND_ID = Guid.NewGuid();
            BrandRequest brandRequestToUpdate = new BrandRequest() { BrandId = BRAND_ID, };
            Brand brandFromRepoGet = new Brand() { BrandId = BRAND_ID, };

            _brandrepo.Setup(g => g.GetEntity(It.IsAny<Guid?>())).ReturnsAsync(brandFromRepoGet);
            _brandrepo.Setup(u => u.UpdateEntity(It.IsAny<Brand>())).ReturnsAsync((Brand brand) => brand);

            // Act
            await service.UpdateBrandAsync(BRAND_ID, brandRequestToUpdate);

            // Assert
            _brandrepo.Verify(u => u.UpdateEntity(brandFromRepoGet), Times.Once);
        }

        #endregion
    }
}