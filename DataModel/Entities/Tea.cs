namespace DataModel.Entities
{
    public class Tea
    {
        public Guid TeaId { get; set; }
        public string? Name { get; set; }

        public string? Type { get; set; }

        public string? Origin { get; set; }

        public int SizeInGrams { get; set; }

        public string? HealthBenefit { get; set; }

        public string? Ingridients { get; set; }

        public decimal Price { get; set; }

        public Guid BrandId { get; set; }

        public Brand Brand { get; set; } = new();

    }


}