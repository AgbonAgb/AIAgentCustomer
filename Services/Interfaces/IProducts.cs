using AIAgentCustomer.Dtos;
using AIAgentCustomer.Utilities;

namespace AIAgentCustomer.Services.Interfaces
{
    public interface IProducts
    {
        Task<ApiResponse> CreateProduct(ProductsDto products);
        Task<ApiResponse> UpdateProduct(ProductsDto products);
        Task<ApiResponse> GetProduct(int productId);
        Task<ApiResponse> GetProducts();
        Task<ApiResponse> DeleteProduct(int productId);
    }
}
