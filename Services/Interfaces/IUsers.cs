using AIAgentCustomer.Dtos;
using AIAgentCustomer.Utilities;

namespace AIAgentCustomer.Services.Interfaces
{
    public interface IUsers
    {
        Task<ApiResponse> CreateUser(UserRegistrationDto userDetails);
        Task<ApiResponse> UpdateUser(UserRegistrationDto userDetails);
        Task<ApiResponse> GetUser(string Email);
        Task<ApiResponse> GetAllUsers();
        Task<ApiResponse> DeleteUser(string UserId);
    }
}
