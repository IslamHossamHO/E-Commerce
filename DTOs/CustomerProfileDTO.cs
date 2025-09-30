namespace E_Commerce.DTOs
{
    public class GetCustomerProfileDTO
    {
        public int Id { get; set; }
        public string Adress { get; set; }
        public int CustomerID { get; set; }
    }

    public class Create_UpdateCustomerProfileDTO
    {
        public string Adress { get; set; }
        public int CustomerID { get; set; }
    }
}