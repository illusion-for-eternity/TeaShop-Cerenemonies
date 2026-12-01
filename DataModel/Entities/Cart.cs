using DataModel.IdentityEntities;

namespace DataModel.Entities
{
    public class Cart
    {
        public Guid CartId { get; set; }

        public Guid UserId { get; set; }
        public ApplicationUser User { get; set; } = null!;

        public List<CartItem> Items { get; set; } = new List<CartItem>();
    }
}