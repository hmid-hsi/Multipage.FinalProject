using Multipage.MVC.ApplicationServices.Dtos;
using Multipage.MVC.Infrastructure.Responses;

namespace Multipage.MVC.ApplicationServices.Services.Contracts
{
    public interface IProductApplicationService
    {
        Task<IResponse<GetAllProductDto>> GetAll();
        Task<IResponse<GetByIdProductDto>> GetById(Guid id);
        Task<IResponse<Guid>> Post(PostProductDto product);
        Task<IResponse<bool>> Put(PutProductDto product);
        Task<IResponse<bool>> Delete(DeleteProductDto product);
    }
}
