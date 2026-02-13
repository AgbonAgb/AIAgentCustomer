namespace AIAgentCustomer.Model
{
    public class BaseEntities
    {
        public DateTime CreateDate { get; set; } = DateTime.UtcNow;
        public DateTime LastModified { get; set; } = DateTime.UtcNow;
    }
}
