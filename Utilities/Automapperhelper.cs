using AIAgentCustomer.Accounts;
using AIAgentCustomer.Dtos;
using AIAgentCustomer.Model;
using AutoMapper;

namespace AIAgentCustomer.Utilities
{
    public class Automapperhelper : Profile
    {
        public Automapperhelper()
        {
            CreateMap<UserRegistration, UserRegistrationDto>().ReverseMap();
            CreateMap<Product, ProductsDto>().ReverseMap();
            CreateMap<PurchaseOrder, PurchaseOrderDto>().ReverseMap();

        }

    }
}
