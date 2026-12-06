using DataModel.Entities;
using ServiceContracts.DTO.Tea;
using ServiceContracts.DTO.Brand;

namespace Tests.DTOExtensionsTests
{
    public class TeaExtensionsTests
    {
        #region ToTea

        [Fact]
        public void ToTea_RequestWithBrandId_ReturnsExpectedResult()
        {
            // Arrange
            Guid TEA_ID = Guid.NewGuid();
            Guid BRAND_ID = Guid.NewGuid();
            TeaRequest request = new TeaRequest()
            {
                TeaId = TEA_ID,
                Name = "Tea",
                Type = "Green",
                Origin = "Japan",
                SizeInGrams = 10,
                HealthBenefit = "Relaxation",
                Ingridients = "Green tea leaves",
                Price = 2m,
                BrandId = BRAND_ID
            };
            Tea expectedTea = new Tea()
            {
                TeaId = TEA_ID,
                Name = "Tea",
                Type = "Green",
                Origin = "Japan",
                SizeInGrams = 10,
                HealthBenefit = "Relaxation",
                Ingridients = "Green tea leaves",
                Price = 2m,
                BrandId = BRAND_ID
            };

            // Act
            var actualTea = request.ToTea();

            // Assert
            Assert.Equivalent(expectedTea, actualTea, strict: true);
        }

        [Fact]
        public void ToTea_RequestWithNullBrandId_ReturnsEmptyBrandId()
        {
            // Arrange
            TeaRequest request = new TeaRequest() { BrandId = null };

            // Act
            var actualTea = request.ToTea();

            // Assert
            Assert.Equal(Guid.Empty, actualTea.BrandId);
        }

        #endregion

        #region ToTeaResponse

        [Fact]
        public void ToTeaResponse_TeaWithBrand_ReturnsExpectedResult()
        {
            // Arrange
            Guid TEA_ID = Guid.NewGuid();
            Guid BRAND_ID = Guid.NewGuid();
            Tea tea = new Tea()
            {
                TeaId = TEA_ID,
                Name = "Tea",
                Type = "Green",
                Origin = "Japan",
                SizeInGrams = 10,
                HealthBenefit = "Relaxation",
                Ingridients = "Green tea leaves",
                Price = 2m,
                BrandId = BRAND_ID,
                Brand = new Brand()
                {
                    BrandId = BRAND_ID,
                    Name = "Tea Brand",
                    Country = "Japan",
                    Founded = new DateOnly(2000, 1, 1)
                }
            };
            TeaResponse expectedResponse = new TeaResponse()
            {
                TeaId = TEA_ID,
                Name = "Tea",
                Type = "Green",
                Origin = "Japan",
                SizeInGrams = 10,
                HealthBenefit = "Relaxation",
                Ingridients = "Green tea leaves",
                Price = 2m,
                Brand = new BrandResponse()
                {
                    BrandId = BRAND_ID,
                    Name = "Tea Brand",
                    Country = "Japan",
                    Founded = new DateOnly(2000, 1, 1)
                }
            };

            // Act
            var actualResponse = tea.ToTeaResponse();

            // Assert
            Assert.Equivalent(expectedResponse, actualResponse, strict: true);
        }

        [Fact]
        public void ToTeaResponse_TeaWithoutBrand_ReturnsNullBrand()
        {
            // Arrange
            Tea tea = new Tea() { Brand = null };

            // Act
            var actualResponse = tea.ToTeaResponse();

            // Assert
            Assert.Null(actualResponse.Brand);
        }

        #endregion

        #region ToTeaRequest

        [Fact]
        public void ToTeaRequest_ResponseWithBrand_ReturnsExpectedResult()
        {
            // Arrange
            Guid TEA_ID = Guid.NewGuid();
            Guid BRAND_ID = Guid.NewGuid();
            TeaResponse response = new TeaResponse()
            {
                TeaId = TEA_ID,
                Name = "Tea",
                Type = "Green",
                Origin = "Japan",
                SizeInGrams = 10,
                HealthBenefit = "Relaxation",
                Ingridients = "Green tea leaves",
                Price = 2m,
                Brand = new BrandResponse()
                {
                    BrandId = BRAND_ID,
                    Name = "Tea Brand"
                }
            };
            TeaRequest expectedRequest = new TeaRequest()
            {
                TeaId = TEA_ID,
                Name = "Tea",
                Type = "Green",
                Origin = "Japan",
                SizeInGrams = 10,
                HealthBenefit = "Relaxation",
                Ingridients = "Green tea leaves",
                Price = 2m,
                BrandId = BRAND_ID
            };

            // Act
            var actualRequest = response.ToTeaRequest();

            // Assert
            Assert.Equivalent(expectedRequest, actualRequest, strict: true);
        }

        [Fact]
        public void ToTeaRequest_ResponseWithoutBrand_ReturnsNullBrandId()
        {
            // Arrange
            TeaResponse response = new TeaResponse() { Brand = null };

            // Act
            var actualRequest = response.ToTeaRequest();

            // Assert
            Assert.Null(actualRequest.BrandId);
        }

        #endregion
    }
}