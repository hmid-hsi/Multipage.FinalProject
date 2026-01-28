using Multipage.MVC.ApplicationServices.Dtos;
using Multipage.MVC.ApplicationServices.Services.Contracts;
using Multipage.MVC.Infrastructure.Responses;
using Multipage.MVC.Models.DomainModels.ProductAggregate;
using Multipage.MVC.Models.Services.Contracts;
using System.Net;

namespace Multipage.MVC.ApplicationServices.Services
{
    public class ProductApplicationService : IProductApplicationService
    {
        private readonly IProductRepository _productRepository;

        #region [ - Ctor - ]
        public ProductApplicationService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }
        #endregion

        #region [ - Post - ]
        public async Task<IResponse<Guid>> Post(PostProductDto productDto)
        {
            if (productDto == null)
            {
                return new Response<Guid>(Guid.Empty, false, "Invalid input", "Product DTO cannot be null", HttpStatusCode.BadRequest);
            }

            var product = new Product
            {
                Title = productDto.Title,
                Quantity = productDto.Quantity,
                UnitPrice = productDto.UnitPrice
            };

            var insertResult = await _productRepository.Insert(product);

            if (!insertResult.IsSuccessful)
            {
                return new Response<Guid>(Guid.Empty, false, "Failed to create product", insertResult.ErrorMessage, HttpStatusCode.InternalServerError);
            }

            return new Response<Guid>(insertResult.Result.Id, true, "Product created successfully", null, HttpStatusCode.Created);
        }
        #endregion

        #region [ - Put - ]
        public async Task<IResponse<bool>> Put(PutProductDto productDto)
        {
            if (productDto == null || productDto.Id == Guid.Empty)
            {
                return new Response<bool>(false, false, "Invalid input", "Product DTO cannot be null", HttpStatusCode.BadRequest);
            }
            var existingProductResponse = await _productRepository.SelectById(productDto.Id);
            if (!existingProductResponse.IsSuccessful || existingProductResponse.Result == null)
            {
                return new Response<bool>(false, false, "Product not found", "Cannot update non-existent product", HttpStatusCode.NotFound);
            }

            var existingProduct = existingProductResponse.Result;
            existingProduct.Title = productDto.Title;
            existingProduct.Quantity = productDto.Quantity;
            existingProduct.UnitPrice = productDto.UnitPrice;

            var updateResult = await _productRepository.Update(existingProduct);

            if (!updateResult.IsSuccessful)
            {
                return new Response<bool>(false, false, "Failed to update product", updateResult.ErrorMessage, HttpStatusCode.InternalServerError);
            }

            return new Response<bool>(true, true, "Product updated successfully", null, HttpStatusCode.OK);
        }
        #endregion

        #region [ - Delete - ]
        public async Task<IResponse<bool>> Delete(DeleteProductDto productDto)
        {
            if (productDto == null || productDto.Id == Guid.Empty)
            {
                return new Response<bool>(false, false, "Invalid input", "Product ID cannot be empty", HttpStatusCode.BadRequest);
            }

            var existingProductResponse = await _productRepository.SelectById(productDto.Id);
            if (!existingProductResponse.IsSuccessful || existingProductResponse.Result == null)
            {
                return new Response<bool>(false, false, "Product not found", "Cannot delete non-existent product", HttpStatusCode.NotFound);
            }

            var deleteResult = await _productRepository.Delete(existingProductResponse.Result);

            if (!deleteResult.IsSuccessful)
            {
                return new Response<bool>(false, false, "Failed to delete product", deleteResult.ErrorMessage, HttpStatusCode.InternalServerError);
            }

            return new Response<bool>(true, true, "Product deleted successfully", null, HttpStatusCode.OK);
        }
        #endregion

        #region [ - GetAll - ]
        public async Task<IResponse<GetAllProductDto>> GetAll()
        {
            var products = await _productRepository.Select();

            if (!products.IsSuccessful)
            {
                return new Response<GetAllProductDto>(
                    new GetAllProductDto { GetByIdProductDtos = new List<GetByIdProductDto>() },
                    false,
                    "Failed to retrieve products",
                    products.ErrorMessage,
                    HttpStatusCode.InternalServerError);
            }

            if (products.Result == null || !products.Result.Any())
            {
                return new Response<GetAllProductDto>(
                    new GetAllProductDto { GetByIdProductDtos = new List<GetByIdProductDto>() },
                    true,
                    "No products found",
                    null,
                    HttpStatusCode.OK);
            }

            var result = new GetAllProductDto
            {
                GetByIdProductDtos = products.Result.Select(p => new GetByIdProductDto
                {
                    Id = p.Id,
                    Title = p.Title,
                    Quantity = p.Quantity,
                    UnitPrice = p.UnitPrice
                }).ToList()
            };

            return new Response<GetAllProductDto>(
                result,
                true,
                "Products retrieved successfully",
                null,
                HttpStatusCode.OK);
        }
        #endregion

        #region [ - GetById - ]
        public async Task<IResponse<GetByIdProductDto>> GetById(Guid id)
        {
            if (id == Guid.Empty)
            {
                return new Response<GetByIdProductDto>(
                    null,
                    false,
                    "Invalid input",
                    "Product ID cannot be empty",
                    HttpStatusCode.BadRequest);
            }

            var product = await _productRepository.SelectById(id);

            if (!product.IsSuccessful)
            {
                return new Response<GetByIdProductDto>(
                    null,
                    false,
                    "Error retrieving product",
                    product.ErrorMessage,
                    HttpStatusCode.InternalServerError);
            }

            if (product.Result == null)
            {
                return new Response<GetByIdProductDto>(
                    null,
                    true,
                    "Product not found",
                    null,
                    HttpStatusCode.NotFound);
            }

            var result = new GetByIdProductDto
            {
                Id = product.Result.Id,
                Title = product.Result.Title,
                Quantity = product.Result.Quantity,
                UnitPrice = product.Result.UnitPrice
            };

            return new Response<GetByIdProductDto>(result, true, "Product retrieved successfully", null, HttpStatusCode.OK);
        }
        #endregion
    }
}
