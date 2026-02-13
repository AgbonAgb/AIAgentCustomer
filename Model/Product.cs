using System.ComponentModel.DataAnnotations;

namespace AIAgentCustomer.Model
{
    public class Product: BaseEntities
    {
        [Key]
        public int productId {  get; set; }
        public string ProductName { get; set; }
        public decimal Productprice { get; set; }  
    }
}
