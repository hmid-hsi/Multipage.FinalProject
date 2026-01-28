using Azure;
using Multipage.MVC.Models.DomainModels.ProductAggregate;
using Multipage.MVC.Infrastructure.Responses;

namespace Multipage.MVC.Models.Services.Contracts
{
    public interface IProductRepository
    {
        Task<IResponse<List<Product>>> Select();
        Task<IResponse<Product>> SelectById(Guid id);
        Task<IResponse<Product>> Insert(Product product);
        Task<IResponse<bool>> Update(Product product);
        Task<IResponse<bool>> Delete(Product product);
    }
}
