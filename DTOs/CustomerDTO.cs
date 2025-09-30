namespace E_Commerce.DTOs
{
    public class GetCustomerDTO
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
    }

    public class Create_UpdateCustomerDTO
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }

        public string Password { get; set; }

        public string ConfirmPassword { get; set; }
    }

    public class GetCustomerWithOrderDTO
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }

        public IList<GetOrderDTO> Orders { get; set; }
    }
}
