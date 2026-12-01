namespace DataModel.Entities
{
    public class CartItem
    {
        public Guid CartItemId { get; set; }

        public Guid CartId { get; set; }
        public Cart Cart { get; set; } = null!;

        public Guid TeaId { get; set; }
        public Tea Tea { get; set; } = null!;

        public int Quantity { get; set; }
    }
}