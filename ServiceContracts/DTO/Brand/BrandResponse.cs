using ServiceContracts.DTO.Tea;

namespace ServiceContracts.DTO.Brand
{
    public class BrandResponse
    {
        public Guid BrandId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? Country { get; set; }

        public DateOnly? Founded { get; set; }

        public List<TeaResponse>? Teas { get; set; }
    }
}