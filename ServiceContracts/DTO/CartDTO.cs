namespace ServiceContracts.DTO
{
    public class CartDTO
    {
        public Guid CartId { get; set; }

        public Guid UserId { get; set; }

        public List<CartItemDTO> Items { get; set; } = new List<CartItemDTO>();
    }
}