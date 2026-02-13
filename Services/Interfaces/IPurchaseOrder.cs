using AIAgentCustomer.Dtos;
using AIAgentCustomer.Utilities;

namespace AIAgentCustomer.Services.Interfaces
{
    public interface IPurchaseOrder
    {
        Task<ApiResponse> PurchaseProduct(PurchaseOrderDto order);
        Task<ApiResponse> UpdatePurchaseProduct(PurchaseOrderDto order, int PoId);
        Task<ApiResponse> GetPurchaseProduct(int PoId);
        Task<ApiResponse> GetPurchaseProductByCustomer(string UserId);
        Task<ApiResponse> GetPurchaseProducts();
        Task<ApiResponse> DeletePurchaseProduct(int PoId);

    }
}
