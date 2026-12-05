using System.ComponentModel.DataAnnotations;

namespace ServiceContracts.DTO.Tea
{
    public class TeaRequest
    {
        public Guid TeaId { get; set; }

        [Required]
        public string? Name { get; set; }

        [Required]
        public string? Type { get; set; }

        [Required]
        public string? Origin { get; set; }

        [Required]
        public int SizeInGrams { get; set; }

        public string? HealthBenefit { get; set; }

        public string? Ingridients { get; set; }

        public decimal Price { get; set; }

        [Required]
        public Guid? BrandId { get; set; }
    }
}