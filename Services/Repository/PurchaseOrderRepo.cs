using AIAgentCustomer.Dtos;
using AIAgentCustomer.Services.Interfaces;
using AIAgentCustomer.Utilities;

namespace AIAgentCustomer.Services.Repository
{
    public class PurchaseOrderRepo: IPurchaseOrder
    {
        public PurchaseOrderRepo()
        {
                
        }

        public async Task<ApiResponse> DeletePurchaseProduct(int PoId)
        {
            throw new NotImplementedException();
        }

        public async Task<ApiResponse> GetPurchaseProduct(int PoId)
        {
            throw new NotImplementedException();
        }

        public async Task<ApiResponse> GetPurchaseProductByCustomer(string UserId)
        {
            throw new NotImplementedException();
        }

        public async Task<ApiResponse> GetPurchaseProducts()
        {
            throw new NotImplementedException();
        }

        public async Task<ApiResponse> PurchaseProduct(PurchaseOrderDto order)
        {
            throw new NotImplementedException();
        }

        public Task<ApiResponse> UpdatePurchaseProduct(PurchaseOrderDto order, int PoId)
        {
            throw new NotImplementedException();
        }
    }
}
