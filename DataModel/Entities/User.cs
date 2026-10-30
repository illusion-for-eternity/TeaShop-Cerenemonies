namespace DataModel.Entities
{
    public class User
    {
        public string? FirstName { get; set; }

        public string? LastName { get; set; }

        public string? Email { get; set; }

        public string? PhoneNumber { get; set; }

        public string? Country { get; set; }

        public string? Password { get; set; }

        public List<Order> Orders { get; set; } = new();
    }
}