namespace ServiceContracts.DTO
{
    public class CartItemDTO
    {
        public Guid CartItemId { get; set; }

        public Guid CartId { get; set; }

        public Guid TeaId { get; set; }

        public int Quantity { get; set; }

        public string? TeaName { get; set; }

        public decimal TeaPrice { get; set; }

        public decimal Price => Quantity * TeaPrice;
    }
}