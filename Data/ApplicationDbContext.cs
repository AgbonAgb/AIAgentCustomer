using AIAgentCustomer.Accounts;
using AIAgentCustomer.Model;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AIAgentCustomer.Data
{
    public class ApplicationDbContext : IdentityDbContext<UserRegistration, UserRoles, string>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {         
            
        }
        //public DbSet<UserRegistration> Users { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<PurchaseOrder> PurchaseOrders { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

        }
    }
}
