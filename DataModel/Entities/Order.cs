namespace DataModel.Entities
{
    public class Order
    {
        public Guid OrderId { get; set; }

        public List<Tea> Teas { get; set; } = new();

        // public User User { get; set; }
    }
}