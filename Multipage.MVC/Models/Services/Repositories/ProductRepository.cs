using Microsoft.EntityFrameworkCore;
using Multipage.MVC.Infrastructure.Responses;
using Multipage.MVC.Models.DomainModels.ProductAggregate;
using Multipage.MVC.Models.Services.Contracts;
using System.Net;

namespace Multipage.MVC.Models.Services.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly OnlineShopDbContext _context;

        #region [ - Ctor - ]
        public ProductRepository(OnlineShopDbContext context)
        {
            _context = context;
        }
        #endregion

        #region [ - Insert - ]
        public async Task<IResponse<Product>> Insert(Product product)
        {
            if (product == null)
            {
                return new Response<Product>(null, false, "Invalid input", "Product cannot be null", HttpStatusCode.BadRequest);
            }

            try
            {
                await _context.Product.AddAsync(product);
                await _context.SaveChangesAsync();

                // Return the product with database-generated ID
                return new Response<Product>(product, true, "Product inserted successfully", null, HttpStatusCode.Created);
            }
            catch (DbUpdateException ex)
            {
                return new Response<Product>(null, false, "Database error", ex.InnerException?.Message ?? ex.Message, HttpStatusCode.InternalServerError);
            }
            catch (Exception ex)
            {
                return new Response<Product>(null, false, "Error inserting product", ex.Message, HttpStatusCode.InternalServerError);
            }
        }
        #endregion

        #region [ - Update - ]
        public async Task<IResponse<bool>> Update(Product product)
        {
            if (product == null)
            {
                return new Response<bool>(false, false, "Invalid input", "Product cannot be null", HttpStatusCode.BadRequest);
            }

            try
            {
                _context.Update(product);
                await _context.SaveChangesAsync();
                return new Response<bool>(true, true, "Product updated successfully", null, HttpStatusCode.OK);
            }
            catch (DbUpdateException ex)
            {
                return new Response<bool>(false, false, "Database error", ex.InnerException?.Message ?? ex.Message, HttpStatusCode.InternalServerError);
            }
            catch (Exception ex)
            {
                return new Response<bool>(false, false, "Error updating product", ex.Message, HttpStatusCode.InternalServerError);
            }
        }
        #endregion

        #region [ - Delete - ]
        public async Task<IResponse<bool>> Delete(Product product)
        {
            if (product == null)
            {
                return new Response<bool>(false, false, "Invalid input", "Product cannot be null", HttpStatusCode.BadRequest);
            }

            try
            {
                _context.Remove(product);
                await _context.SaveChangesAsync();
                return new Response<bool>(true, true, "Product deleted successfully", null, HttpStatusCode.OK);
            }
            catch (DbUpdateException ex)
            {
                return new Response<bool>(false, false, "Database error", ex.InnerException?.Message ?? ex.Message, HttpStatusCode.InternalServerError);
            }
            catch (Exception ex)
            {
                return new Response<bool>(false, false, "Error deleting product", ex.Message, HttpStatusCode.InternalServerError);
            }
        }
        #endregion

        #region [ - Select - ]
        public async Task<IResponse<List<Product>>> Select()
        {
            try
            {
                var products = await _context.Product.ToListAsync();
                return new Response<List<Product>>(products, true, "Products retrieved successfully", null, HttpStatusCode.OK);
            }
            catch (Exception ex)
            {
                return new Response<List<Product>>(null, false, "Error retrieving products", ex.Message, HttpStatusCode.InternalServerError);
            }
        }
        #endregion

        #region [ - SelectById - ]
        public async Task<IResponse<Product>> SelectById(Guid id)
        {
            if (id == Guid.Empty)
            {
                return new Response<Product>(null, false, "Invalid input", "Product ID cannot be empty", HttpStatusCode.BadRequest);
            }

            try
            {
                var product = await _context.Product.FindAsync(id);

                if (product == null)
                {
                    return new Response<Product>(null, true, "Product not found", null, HttpStatusCode.NotFound);
                }

                return new Response<Product>(product, true, "Product retrieved successfully", null, HttpStatusCode.OK);
            }
            catch (Exception ex)
            {
                return new Response<Product>(null, false, "Error retrieving product", ex.Message, HttpStatusCode.InternalServerError);
            }
        }
        #endregion
    }
}
