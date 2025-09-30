namespace E_Commerce.Models
{
    public class Customer
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public required string Email { get; set; }
        public required string Phone { get; set; }
        public required string Password { get; set; }
        public required string ConfirmPassword { get; set; }
        public IList<Order>? Orders { get; set; }
        public CustomerProfile? CustomerProfile { get; set; }
    }
}
