using ServiceContracts.DTO.Brand;

namespace ServiceContracts.DTO.Tea
{
    public class TeaResponse
    {
        public Guid TeaId { get; set; }
        public string? Name { get; set; }

        public string? Type { get; set; }

        public string? Origin { get; set; }

        public int SizeInGrams { get; set; }

        public string? HealthBenefit { get; set; }

        public string? Ingridients { get; set; }

        public decimal Price { get; set; }

        public BrandResponse Brand { get; set; }
    }
}