using AIAgentCustomer.Dtos;
using AIAgentCustomer.Services.Interfaces;
using AIAgentCustomer.Utilities;

namespace AIAgentCustomer.Services.Repository
{
    public class ProductsRepo: IProducts
    {
        public ProductsRepo()
        {
                
        }

        public async Task<ApiResponse> CreateProduct(ProductsDto products)
        {
            throw new NotImplementedException();
        }

        public async Task<ApiResponse> DeleteProduct(int productId)
        {
            throw new NotImplementedException();
        }

        public async Task<ApiResponse> GetProduct(int productId)
        {
            throw new NotImplementedException();
        }

        public async Task<ApiResponse> GetProducts()
        {
            throw new NotImplementedException();
        }

        public async Task<ApiResponse> UpdateProduct(ProductsDto products)
        {
            throw new NotImplementedException();
        }
    }
}
