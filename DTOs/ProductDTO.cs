namespace E_Commerce.DTOs
{
    public class GetProductDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }

    public class GetCustomerWithOrdersAndProductsDTO
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public IList<GetOrderWithProductsDTO> Orders { get; set; }
    }


    public class Create_UpdateProductDTO
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public int CategoryID { get; set; }
    }
}