using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace AIAgentCustomer.Accounts
{
    public class UserRegistration:IdentityUser
    {
        [Required]
        public string UserId { get; set; }
        [Required]
        public string FirstName { get; set; }
        [Required]
        public string LastName { get; set; }
        public string Phone {  get; set; }
        public string? UserRole { get; set; }
    }
}
