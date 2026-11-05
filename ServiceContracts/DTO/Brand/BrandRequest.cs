using System.ComponentModel.DataAnnotations;

namespace ServiceContracts.DTO.Brand
{
    public class BrandRequest
    {
        public Guid BrandId { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string? Country { get; set; }

        [Required]
        public DateOnly? Founded { get; set; }
    }
}