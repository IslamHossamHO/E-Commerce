using System.ComponentModel.DataAnnotations.Schema;

namespace E_Commerce.Models
{
    public class CustomerProfile
    {
        public int Id { get; set; }
        public required string Adress { get; set; }
        public int CustomerID { get; set; }
        [ForeignKey(nameof(CustomerID))]
        public Customer Customer { get; set; }
    }
}
