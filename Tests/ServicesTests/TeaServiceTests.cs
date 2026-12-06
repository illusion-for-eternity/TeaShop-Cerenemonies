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
    public class TeaServiceTests
    {
        private readonly Mock<IBrandRepository> _brandrepo = new();

        private readonly Mock<ITeaRepository> _tearepo = new();

        private TeaService CreateService()
        {
            return new TeaService(_tearepo.Object, _brandrepo.Object);
        }

        #region AddTea

        [Fact]
        public async Task AddTea_NullTeaRequest_ThrowsArgumentNullException()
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

            _brandrepo.Setup(g => g.GetEntity(It.Is<Guid?>(b => b == teaRequest.BrandId))).ReturnsAsync(brandFromRepoGet);
            _tearepo.Setup(a => a.AddEntity(It.Is<Tea>(t => t.Name == TEA_NAME && t.BrandId == BRAND_ID && t.Brand == brandFromRepoGet))).ReturnsAsync(teaFromRepoAdd);

            // Act
            var actualTeaResponce = await service.AddTea(teaRequest);

            //Assert
            Assert.Equivalent(expectedteaResponse, actualTeaResponce, strict: true);
        }

        [Fact]
        public async Task AddTea_ValidTeaRequestButBrandNotFound_ThrowsArgumentException()
        {
            //Arrange
            var service = CreateService();

            const string TEA_NAME = "tea";
            Guid BRAND_ID = Guid.NewGuid();

            TeaRequest teaRequest = new TeaRequest() { Name = TEA_NAME, BrandId = BRAND_ID };
            Brand? brandFromRepoGet = null;

            _brandrepo.Setup(g => g.GetEntity(It.IsAny<Guid?>())).ReturnsAsync(brandFromRepoGet);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => service.AddTea(teaRequest));
        }

        [Fact]
        public async Task AddTea_ValidTeaRequest_CallsTeaRepositoryAddEntityOnce()
        {
            //Arrange
            var service = CreateService();

            const string TEA_NAME = "tea";
            const string BRAND_NAME = "BestTea";
            Guid BRAND_ID = Guid.NewGuid();

            TeaRequest teaRequest = new TeaRequest() { Name = TEA_NAME, BrandId = BRAND_ID };
            Brand brandFromRepoGet = new Brand() { BrandId = BRAND_ID, Name = BRAND_NAME };
            Tea teaFromRepoAdd = new Tea() { Name = TEA_NAME, Brand = brandFromRepoGet, BrandId = BRAND_ID };

            _brandrepo.Setup(g => g.GetEntity(It.Is<Guid?>(b => b == teaRequest.BrandId))).ReturnsAsync(brandFromRepoGet);
            _tearepo.Setup(a => a.AddEntity(It.Is<Tea>(t => t.Name == TEA_NAME && t.BrandId == BRAND_ID))).ReturnsAsync(teaFromRepoAdd);

            // Act
            await service.AddTea(teaRequest);

            //Assert
            _tearepo.Verify(r => r.AddEntity(It.IsAny<Tea>()), Times.Once);
        }

        [Fact]
        public async Task AddTea_ValidTeaRequest_CallsBrandRepositoryGetEntityOnce()
        {
            //Arrange
            var service = CreateService();

            const string TEA_NAME = "tea";
            const string BRAND_NAME = "BestTea";
            Guid BRAND_ID = Guid.NewGuid();

            TeaRequest teaRequest = new TeaRequest() { Name = TEA_NAME, BrandId = BRAND_ID };
            Brand brandFromRepoGet = new Brand() { BrandId = BRAND_ID, Name = BRAND_NAME };
            Tea teaFromRepoAdd = new Tea() { Name = TEA_NAME, Brand = brandFromRepoGet, BrandId = BRAND_ID };

            _brandrepo.Setup(g => g.GetEntity(It.Is<Guid?>(b => b == teaRequest.BrandId))).ReturnsAsync(brandFromRepoGet);
            _tearepo.Setup(a => a.AddEntity(It.Is<Tea>(t => t.Name == TEA_NAME && t.BrandId == BRAND_ID))).ReturnsAsync(teaFromRepoAdd);

            // Act
            await service.AddTea(teaRequest);

            //Assert
            _brandrepo.Verify(r => r.GetEntity(BRAND_ID), Times.Once);
        }

        [Fact]
        public async Task AddTea_ValidTeaRequestButBrandNotFound_CallsTeaRepositoryAddEntityNever()
        {
            //Arrange
            var service = CreateService();

            const string TEA_NAME = "tea";
            Guid BRAND_ID = Guid.NewGuid();

            TeaRequest teaRequest = new TeaRequest() { Name = TEA_NAME, BrandId = BRAND_ID };
            Brand? brandFromRepoGet = null;

            _brandrepo.Setup(g => g.GetEntity(It.IsAny<Guid?>())).ReturnsAsync(brandFromRepoGet);

            // Act
            await Record.ExceptionAsync(() => service.AddTea(teaRequest));

            // Assert
            _tearepo.Verify(r => r.AddEntity(It.IsAny<Tea>()), Times.Never);
        }

        [Fact]
        public async Task AddTea_NullTeaRequest_CallsRepositoriesNever()
        {
            // Arrange
            var service = CreateService();
            TeaRequest? nullTeaRequest = null;

            // Act
            await Record.ExceptionAsync(() => service.AddTea(nullTeaRequest));

            // Assert
            _brandrepo.Verify(r => r.GetEntity(It.IsAny<Guid?>()), Times.Never);
            _tearepo.Verify(r => r.AddEntity(It.IsAny<Tea>()), Times.Never);
        }

        #endregion

        #region DeleteTea

        [Fact]
        public async Task DeleteTea_TeaGuidExists_ReturnTrue()
        {
            //Arrange
            var service = CreateService();
            const string TEA_NAME = "tea";
            Guid TEA_ID = Guid.NewGuid();
            Tea teaFromRepoGet = new Tea() { Name = TEA_NAME, TeaId = TEA_ID };
            _tearepo.Setup(g => g.GetEntity(It.Is<Guid?>(id => id == TEA_ID))).ReturnsAsync(teaFromRepoGet);
            _tearepo.Setup(d => d.DeleteEntity(It.Is<Tea>(t => t.TeaId == TEA_ID))).ReturnsAsync(true);

            // Act
            var actualTeaResponce = await service.DeleteTea(TEA_ID);

            //Assert
            Assert.True(actualTeaResponce);
        }

        [Fact]
        public async Task DeleteTea_TeaGuidDoesNotExist_ReturnFalse()
        {
            //Arrange
            var service = CreateService();
            Guid NON_EXISTANT_TEA_ID = Guid.NewGuid();
            Tea? teaFromRepoGet = null;
            _tearepo.Setup(g => g.GetEntity(It.IsAny<Guid?>())).ReturnsAsync(teaFromRepoGet);

            // Act
            var actualTeaResponce = await service.DeleteTea(NON_EXISTANT_TEA_ID);

            //Assert
            Assert.False(actualTeaResponce);
        }

        [Fact]
        public async Task DeleteTea_TeaGuidDoesNotExist_CallsTeaRepositoryDeleteEntityNever()
        {
            //Arrange
            var service = CreateService();
            Guid TEA_ID = Guid.NewGuid();
            Guid NON_EXISTANT_TEA_ID = Guid.NewGuid();
            Tea? teaFromRepoGet = null;
            _tearepo.Setup(g => g.GetEntity(It.IsAny<Guid?>())).ReturnsAsync(teaFromRepoGet);

            // Act
            await service.DeleteTea(NON_EXISTANT_TEA_ID);

            //Assert
            _tearepo.Verify(r => r.DeleteEntity(It.IsAny<Tea>()), Times.Never);
        }

        [Fact]
        public async Task DeleteTea_TeaGuidExists_CallsTeaRepositoryDeleteEntityOnce()
        {
            //Arrange
            var service = CreateService();
            const string TEA_NAME = "tea";
            Guid TEA_ID = Guid.NewGuid();
            Tea teaFromRepoGet = new Tea() { Name = TEA_NAME, TeaId = TEA_ID };
            _tearepo.Setup(g => g.GetEntity(It.IsAny<Guid?>())).ReturnsAsync(teaFromRepoGet);
            _tearepo.Setup(d => d.DeleteEntity(It.Is<Tea>(t => t.TeaId == TEA_ID))).ReturnsAsync(true);

            // Act
            await service.DeleteTea(TEA_ID);

            //Assert
            _tearepo.Verify(r => r.DeleteEntity(teaFromRepoGet), Times.Once);
        }

        [Fact]
        public async Task DeleteTea_ValidTeaGuid_CallsTeaRepositoryGetEntityOnce()
        {
            //Arrange
            var service = CreateService();
            Guid TEA_ID = Guid.NewGuid();
            Tea teaFromRepoGet = new Tea();
            _tearepo.Setup(g => g.GetEntity(It.IsAny<Guid?>())).ReturnsAsync(teaFromRepoGet);
            _tearepo.Setup(d => d.DeleteEntity(It.IsAny<Tea>())).ReturnsAsync(true);

            // Act
            await service.DeleteTea(TEA_ID);

            //Assert
            _tearepo.Verify(r => r.GetEntity(It.IsAny<Guid?>()), Times.Once);
        }

        #endregion

        #region GetAllTeas

        [Fact]
        public async Task GetAllTeas_EmptyTeasList_ReturnsEmptyList()
        {
            // Arrange
            var service = CreateService();
            List<Tea> teaListFromGetAll = new List<Tea>();

            _tearepo.Setup(g => g.GetAllEntities()).ReturnsAsync(teaListFromGetAll.AsQueryable());

            // Act

            var actualTeaList = await service.GetAllTeas();

            // Assert
            Assert.Empty(actualTeaList);
        }

        [Fact]
        public async Task GetAllTeas_TeasListWithTeas_ReturnsExpectedCount()
        {
            // Arrange
            var service = CreateService();
            List<Tea> teaListFromGetAll = new List<Tea>()
        {
            new Tea(){ Name="tea-1"},
            new Tea(){ Name="tea-2"}
        };
            const int EXPECTED_LIST_COUNT = 2;

            _tearepo.Setup(g => g.GetAllEntities()).ReturnsAsync(teaListFromGetAll.AsQueryable());

            // Act

            var actualTeaList = await service.GetAllTeas();

            // Assert
            Assert.Equal(EXPECTED_LIST_COUNT, actualTeaList.Count);
        }

        [Fact]
        public async Task GetAllTeas_TeasListWithTeas_ReturnsExpectedresult()
        {
            // Arrange
            var service = CreateService();
            const string TEA_NAME = "tea-1";
            List<Tea> teaListFromGetAll = new List<Tea>() { new Tea() { Name = TEA_NAME } };
            List<TeaResponse> expectedTeaList = new List<TeaResponse>() { new TeaResponse() { Name = TEA_NAME } };

            _tearepo.Setup(g => g.GetAllEntities()).ReturnsAsync(teaListFromGetAll.AsQueryable());

            // Act

            var actualTeaList = await service.GetAllTeas();

            // Assert
            Assert.Equivalent(expectedTeaList, actualTeaList, strict: true);
        }

        [Fact]
        public async Task GetAllTeas_CallsRepositoryGetAllOnce()
        {
            // Arrange
            var service = CreateService();
            List<Tea> teaListFromGetAll = new List<Tea>();
            _tearepo.Setup(g => g.GetAllEntities()).ReturnsAsync(teaListFromGetAll.AsQueryable());

            // Act

            await service.GetAllTeas();

            // Assert
            _tearepo.Verify(g => g.GetAllEntities(), Times.Exactly(1));
        }

        #endregion

        #region GetTeaByIdAsync

        [Fact]
        public async Task GetTeaByIdAsync_TeaIdExists_ReturnsExpectedresult()
        {
            // Arrange
            var service = CreateService();
            Guid TEA_ID = Guid.NewGuid();
            const string TEA_NAME = "tea";
            Tea teaFromGet = new Tea() { TeaId = TEA_ID, Name = TEA_NAME };
            TeaResponse expectedTeaResponse = new TeaResponse() { TeaId = TEA_ID, Name = TEA_NAME };
            _tearepo.Setup(g => g.GetEntity(It.Is<Guid?>(id => id == TEA_ID))).ReturnsAsync(teaFromGet);

            // Act

            var actualTeaList = await service.GetTeaByIdAsync(TEA_ID);

            // Assert
            Assert.Equivalent(expectedTeaResponse, actualTeaList, strict: true);
        }

        [Fact]
        public async Task GetTeaByIdAsync_TeaIdDoesNotExist_ReturnsNull()
        {
            // Arrange
            var service = CreateService();
            Guid TEA_ID = Guid.NewGuid();
            Tea? teaFromGet = null;
            _tearepo.Setup(g => g.GetEntity(It.Is<Guid?>(id => id == TEA_ID))).ReturnsAsync(teaFromGet);

            // Act

            var actual = await service.GetTeaByIdAsync(TEA_ID);

            // Assert
            Assert.Null(actual);
        }

        [Fact]
        public async Task GetTeaByIdAsync_CallsRepositoryGetEntityOnce()
        {
            // Arrange
            var service = CreateService();
            Guid TEA_ID = Guid.NewGuid();
            Tea? teaFromGet = new Tea();
            _tearepo.Setup(g => g.GetEntity(It.IsAny<Guid?>())).ReturnsAsync(teaFromGet);

            // Act

            await service.GetTeaByIdAsync(TEA_ID);

            // Assert
            _tearepo.Verify(g => g.GetEntity(It.Is<Guid?>(id => id == TEA_ID)), Times.Once);
        }

        #endregion

        #region UpdateTeaAsync

        [Fact]
        public async Task UpdateTeaAsync_TeaRequestWithNonExistentBrand_DoesNotModifyTea()
        {
            // Arrange
            var service = CreateService();

            Guid NEW_BRAND_ID = Guid.NewGuid();
            Guid OLD_BRAND_ID = Guid.NewGuid();
            Guid TEA_ID = Guid.NewGuid();

            Brand? brandFromRepoGet = null;

            TeaRequest teaRequestToUpdate = new TeaRequest()
            {
                TeaId = TEA_ID,
                Name = "NewTea",
                BrandId = NEW_BRAND_ID,
                Type = "White",
                Origin = "Sri Lanka",
                SizeInGrams = 50,
                HealthBenefit = "Sleep",
                Ingridients = "Pure Chinese white tea",
                Price = 1.9m
            };

            Tea teaFromRepoGet = new Tea()
            {
                TeaId = TEA_ID,
                Name = "Tea",
                BrandId = OLD_BRAND_ID,
                Type = "Green",
                Origin = "China",
                SizeInGrams = 150,
                HealthBenefit = "Relaxation",
                Ingridients = "Green tea, Jasmine flowers",
                Price = 3.2m
            };

            Tea expectedTea = new Tea()
            {
                TeaId = TEA_ID,
                Name = "Tea",
                BrandId = OLD_BRAND_ID,
                Type = "Green",
                Origin = "China",
                SizeInGrams = 150,
                HealthBenefit = "Relaxation",
                Ingridients = "Green tea, Jasmine flowers",
                Price = 3.2m
            };

            _tearepo.Setup(g => g.GetEntity(It.Is<Guid?>(id => id == TEA_ID))).ReturnsAsync(teaFromRepoGet);

            _brandrepo.Setup(g => g.GetEntity(It.Is<Guid?>(id => id == NEW_BRAND_ID))).ReturnsAsync(brandFromRepoGet);

            // Act
            await Record.ExceptionAsync(() => service.UpdateTeaAsync(TEA_ID, teaRequestToUpdate));

            // Assert
            Assert.Equivalent(expectedTea, teaFromRepoGet, strict: true);
        }

        [Fact]
        public async Task UpdateTeaAsync_TeaRequestWithNonExistentBrand_CallsTeaRepositoryUpdateNever()
        {
            // Arrange
            var service = CreateService();

            Guid NEW_BRAND_ID = Guid.NewGuid();
            Guid OLD_BRAND_ID = Guid.NewGuid();
            Guid TEA_ID = Guid.NewGuid();

            Brand? brandFromRepoGet = null;

            TeaRequest teaRequestToUpdate = new TeaRequest()
            {
                TeaId = TEA_ID,
                Name = "NewTea",
                BrandId = NEW_BRAND_ID,
            };

            Tea teaFromRepoGet = new Tea()
            {
                TeaId = TEA_ID,
                Name = "Tea",
                BrandId = OLD_BRAND_ID,
            };

            Tea expectedTea = new Tea()
            {
                TeaId = TEA_ID,
                Name = "Tea",
                BrandId = OLD_BRAND_ID,
            };

            _tearepo.Setup(g => g.GetEntity(It.Is<Guid?>(id => id == TEA_ID))).ReturnsAsync(teaFromRepoGet);
            _brandrepo.Setup(g => g.GetEntity(It.Is<Guid?>(id => id == NEW_BRAND_ID))).ReturnsAsync(brandFromRepoGet);

            // Act
            await Record.ExceptionAsync(() => service.UpdateTeaAsync(TEA_ID, teaRequestToUpdate));

            // Assert
            _tearepo.Verify(r => r.UpdateEntity(It.IsAny<Tea>()), Times.Never);
        }

        [Fact]
        public async Task UpdateTeaAsync_ValidTeaRequest_ReturnsExpectedResult()
        {
            // Arrange
            var service = CreateService();

            Guid NEW_BRAND_ID = Guid.NewGuid();
            Guid OLD_BRAND_ID = Guid.NewGuid();
            Guid TEA_ID = Guid.NewGuid();

            Brand brandFromRepoGet = new Brand() { BrandId = NEW_BRAND_ID, Name = "NewdBrand" };
            BrandResponse brandResponse = new BrandResponse() { BrandId = NEW_BRAND_ID, Name = brandFromRepoGet.Name };
            TeaRequest teaRequestToUpdate = new TeaRequest()
            {
                TeaId = TEA_ID,
                Name = "NewTea",
                BrandId = NEW_BRAND_ID,
                Type = "White",
                Origin = "Sri Lanka",
                SizeInGrams = 50,
                HealthBenefit = "Sleep",
                Ingridients = "Pure Chinese white tea",
                Price = 1.9m
            };

            Tea teaFromGet = new Tea()
            {
                TeaId = TEA_ID,
                Name = "Tea",
                BrandId = OLD_BRAND_ID,
                Brand = new Brand() { BrandId = OLD_BRAND_ID },
                Type = "Green",
                Origin = "China",
                SizeInGrams = 150,
                HealthBenefit = "Relaxation",
                Ingridients = "Green tea, Jasmine flowers",
                Price = 3.2m
            };

            TeaResponse expectedTea = new TeaResponse()
            {
                TeaId = TEA_ID,
                Name = "NewTea",
                Brand = brandResponse,
                Type = "White",
                Origin = "Sri Lanka",
                SizeInGrams = 50,
                HealthBenefit = "Sleep",
                Ingridients = "Pure Chinese white tea",
                Price = 1.9m
            };

            _tearepo.Setup(g => g.GetEntity(It.Is<Guid?>(id => id == TEA_ID))).ReturnsAsync(teaFromGet);
            _brandrepo.Setup(g => g.GetEntity(It.Is<Guid?>(id => id == NEW_BRAND_ID))).ReturnsAsync(brandFromRepoGet);
            _tearepo.Setup(u => u.UpdateEntity(It.IsAny<Tea>())).ReturnsAsync(teaFromGet);

            // Act
            var actualTea = await service.UpdateTeaAsync(TEA_ID, teaRequestToUpdate);

            // Assert
            Assert.Equivalent(expectedTea, actualTea, strict: true);
        }

        [Fact]
        public async Task UpdateTeaAsync_NullTeaRequest_ThrowsArgumentNullException()
        {
            // Arrange
            var service = CreateService();
            Guid TEA_ID = Guid.NewGuid();
            TeaRequest? teaRequest = null;
            Tea? teaFromRepoGet = null;

            _tearepo.Setup(g => g.GetEntity(It.Is<Guid?>(id => id == TEA_ID))).ReturnsAsync(teaFromRepoGet);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentNullException>(() => service.UpdateTeaAsync(TEA_ID, teaRequest));
        }

        [Fact]
        public async Task UpdateTeaAsync_TeaIdDoesNotExist_ThrowsArgumentException()
        {
            // Arrange
            var service = CreateService();
            Guid TEA_ID = Guid.NewGuid();
            TeaRequest teaRequest = new TeaRequest();
            Tea? teaFromRepoGet = null;

            _tearepo.Setup(g => g.GetEntity(It.Is<Guid?>(id => id == TEA_ID))).ReturnsAsync(teaFromRepoGet);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => service.UpdateTeaAsync(TEA_ID, teaRequest));
        }


        [Fact]
        public async Task UpdateTeaAsync_NullTeaRequest_CallsRepositoriesNever()
        {
            // Arrange
            var service = CreateService();
            Guid TEA_ID = Guid.NewGuid();
            TeaRequest? teaRequest = null;

            // Act
            await Record.ExceptionAsync(() => service.UpdateTeaAsync(TEA_ID, teaRequest));

            // Assert
            _tearepo.VerifyNoOtherCalls();
            _brandrepo.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task UpdateTeaAsync_TeaIdDoesNotExist_CallsTeaRepositoryUpdateEntityNever()
        {
            // Arrange
            var service = CreateService();
            Guid TEA_ID = Guid.NewGuid();
            TeaRequest teaRequest = new TeaRequest();
            Tea? teaFromRepoGet = null;

            _tearepo.Setup(g => g.GetEntity(It.Is<Guid?>(id => id == TEA_ID))).ReturnsAsync(teaFromRepoGet);

            // Act
            await Record.ExceptionAsync(() => service.UpdateTeaAsync(TEA_ID, teaRequest));

            // Assert
            _tearepo.Verify(r => r.UpdateEntity(It.IsAny<Tea>()), Times.Never);
        }

        [Fact]
        public async Task UpdateTeaAsync_TeaIdDoesNotExist_CallsBrandRepositoryGetEntityNever()
        {
            // Arrange
            var service = CreateService();
            Guid TEA_ID = Guid.NewGuid();
            TeaRequest teaRequest = new TeaRequest();
            Tea? teaFromRepoGet = null;

            _tearepo.Setup(g => g.GetEntity(It.Is<Guid?>(id => id == TEA_ID))).ReturnsAsync(teaFromRepoGet);

            // Act
            await Record.ExceptionAsync(() => service.UpdateTeaAsync(TEA_ID, teaRequest));

            // Assert
            _brandrepo.Verify(r => r.GetEntity(It.IsAny<Guid?>()), Times.Never);
        }

        [Fact]
        public async Task UpdateTeaAsync_ValidTeaRequest_CallsTeaRepositoryUpdateEntityOnce()
        {
            // Arrange
            var service = CreateService();

            Guid TEA_ID = Guid.NewGuid();
            Guid BRAND_ID = Guid.NewGuid();

            TeaRequest teaRequestToUpdate = new TeaRequest() { TeaId = TEA_ID, Name = "NewTea", BrandId = BRAND_ID };
            Tea teaFromRepoGet = new Tea() { TeaId = TEA_ID, Name = "OldTea" };
            Brand brandFromRepoGet = new Brand() { BrandId = BRAND_ID };

            _tearepo.Setup(g => g.GetEntity(It.IsAny<Guid?>())).ReturnsAsync(teaFromRepoGet);

            _brandrepo.Setup(g => g.GetEntity(It.IsAny<Guid?>())).ReturnsAsync(brandFromRepoGet);

            _tearepo.Setup(u => u.UpdateEntity(It.IsAny<Tea>())).ReturnsAsync((Tea tea) => tea);

            // Act
            await service.UpdateTeaAsync(TEA_ID, teaRequestToUpdate);

            // Assert
            _tearepo.Verify(u => u.UpdateEntity(teaFromRepoGet), Times.Once);
        }

        [Fact]
        public async Task UpdateTeaAsync_TeaRequestWithNonExistentBrand_ThrowsArgumentException()
        {
            // Arrange
            var service = CreateService();
            Guid TEA_ID = Guid.NewGuid();
            Guid BRAND_ID = Guid.NewGuid();
            TeaRequest teaRequest = new TeaRequest() { TeaId = TEA_ID, BrandId = BRAND_ID };

            Tea teaFromRepoGet = new Tea() { TeaId = TEA_ID };
            Brand? brandFromRepoGet = null;

            _tearepo.Setup(g => g.GetEntity(It.Is<Guid?>(id => id == TEA_ID))).ReturnsAsync(teaFromRepoGet);
            _brandrepo.Setup(g => g.GetEntity(It.Is<Guid?>(id => id == BRAND_ID))).ReturnsAsync(brandFromRepoGet);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => service.UpdateTeaAsync(TEA_ID, teaRequest));
        }

        #endregion
    }
}