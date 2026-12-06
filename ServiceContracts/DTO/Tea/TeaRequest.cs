using System.ComponentModel.DataAnnotations;

namespace ServiceContracts.DTO.Tea
{
    public class TeaRequest
    {
        public Guid TeaId { get; set; }

        [Required]
        [StringLength(100)]
        public string? Name { get; set; }

        [Required]
        [StringLength(10)]
        public string? Type { get; set; }

        [Required]
        [StringLength(100)]
        public string? Origin { get; set; }

        [Required]
        public int SizeInGrams { get; set; }

        [StringLength(100)]
        public string? HealthBenefit { get; set; }

        [StringLength(100)]
        public string? Ingridients { get; set; }

        public decimal Price { get; set; }

        [Required]
        public Guid? BrandId { get; set; }
    }
}