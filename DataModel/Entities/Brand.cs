namespace DataModel.Entities
{
    public class Brand
    {
        public Guid BrandId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? Country { get; set; }

        public DateOnly? Founded { get; set; }

        public List<Tea> Teas { get; set; } = new();
    }
}