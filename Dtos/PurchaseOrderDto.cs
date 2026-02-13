using System.ComponentModel.DataAnnotations;

namespace AIAgentCustomer.Dtos
{
    public class PurchaseOrderDto
    {
        public int productId { get; set; }
        public int Qty { get; set; }

        public decimal TotalAmt { get; set; }
        public int Status { get; set; } = 1;
        public string UserId { get; set; }
    }
}
