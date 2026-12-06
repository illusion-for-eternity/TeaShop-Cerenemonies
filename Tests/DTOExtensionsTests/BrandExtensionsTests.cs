using DataModel.Entities;
using ServiceContracts.DTO.Brand;
using ServiceContracts.DTO.Tea;

namespace Tests.DTOExtensionsTests
{
    public class BrandExtensionsTests
    {
        #region ToBrand

        [Fact]
        public void ToBrand_ValidRequest_ReturnsExpectedResult()
        {
            // Arrange
            Guid BRAND_ID = Guid.NewGuid();
            BrandRequest request = new BrandRequest()
            {
                BrandId = BRAND_ID,
                Name = "Tea Brand",
                Country = "Japan",
                Founded = new DateOnly(2001, 1, 1)
            };
            Brand expectedBrand = new Brand()
            {
                BrandId = BRAND_ID,
                Name = "Tea Brand",
                Country = "Japan",
                Founded = new DateOnly(2001, 1, 1)
            };

            // Act
            var actualBrand = request.ToBrand();

            // Assert
            Assert.Equivalent(expectedBrand, actualBrand, strict: true);
        }

        #endregion

        #region ToBrandResponse

        [Fact]
        public void ToBrandResponse_IncludeTeasFalse_ReturnsExpectedResult()
        {
            // Arrange
            Guid BRAND_ID = Guid.NewGuid();
            Brand brand = new Brand()
            {
                BrandId = BRAND_ID,
                Name = "Tea Brand",
                Country = "Japan",
                Founded = new DateOnly(2001, 1, 1),
                Teas = new List<Tea>()
            {
                new Tea()
                {
                    TeaId = Guid.NewGuid(),
                    Name = "Tea"
                }
            }
            };
            BrandResponse expectedResponse = new BrandResponse()
            {
                BrandId = BRAND_ID,
                Name = "Tea Brand",
                Country = "Japan",
                Founded = new DateOnly(2001, 1, 1),
                Teas = null
            };

            // Act
            var actualResponse = brand.ToBrandResponse();

            // Assert
            Assert.Equivalent(expectedResponse, actualResponse, strict: true);
        }

        [Fact]
        public void ToBrandResponse_IncludeTeasTrue_ReturnsExpectedResult()
        {
            // Arrange
            Guid BRAND_ID = Guid.NewGuid();
            Guid TEA_ID = Guid.NewGuid();

            Brand brand = new Brand()
            {
                BrandId = BRAND_ID,
                Name = "Tea Brand",
                Country = "Japan",
                Founded = new DateOnly(2001, 1, 1),
                Teas = new List<Tea>()
            {
                new Tea()
                {
                    TeaId = TEA_ID,
                    Name = "Tea",
                    Price = 1m
                }
            }
            };
            BrandResponse expectedResponse = new BrandResponse()
            {
                BrandId = BRAND_ID,
                Name = "Tea Brand",
                Country = "Japan",
                Founded = new DateOnly(2001, 1, 1),
                Teas = new List<TeaResponse>()
            {
                new TeaResponse()
                {
                    TeaId = TEA_ID,
                    Name = "Tea",
                    Price = 1m
                }
            }
            };

            // Act
            var actualResponse = brand.ToBrandResponse(includeTeas: true);

            // Assert
            Assert.Equivalent(expectedResponse, actualResponse, strict: true);
        }

        #endregion
    }
}