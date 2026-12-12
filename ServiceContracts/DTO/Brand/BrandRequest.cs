using System.ComponentModel.DataAnnotations;

namespace ServiceContracts.DTO.Brand
{
    public class BrandRequest
    {
        public Guid BrandId { get; set; }

        [Required]
        [StringLength(25)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(15)]
        public string? Country { get; set; }

        [Required]
        public DateOnly? Founded { get; set; }
    }
}