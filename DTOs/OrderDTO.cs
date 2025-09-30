namespace E_Commerce.DTOs
{
    public class GetOrderDTO
    {
        public int OrderID { get; set; }
        public DateTime Date { get; set; }
        public double TotalPrice { get; set; }
    }

    public class GetOrderWithProductsDTO
    {
        public int OrderID { get; set; }
        public DateTime Date { get; set; }
        public double TotalPrice { get; set; }
        public IList<GetProductDTO> Products { get; set; }
    }

}
