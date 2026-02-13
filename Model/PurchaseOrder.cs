using System.ComponentModel.DataAnnotations;

namespace AIAgentCustomer.Model
{
    public class PurchaseOrder: BaseEntities
    {
        [Key]
        public int PurchaseOrderId { get; set; }    
        public int productId { get; set; }
        public int Qty { get; set; }

        public decimal TotalAmt { get; set; }
        public int Status { get; set; } = 1;
        public string UserId { get; set; }
    }
}
