using Eurotherm.SecMan.BL.PendingChangesManager;
using Eurotherm.SecMan.Data.Entities;
using Eurotherm.SecMan.Data.Repository;
using Eurotherm.SecMan.Model.Common;
using Eurotherm.SecMan.Model.Common.Constants;
using Eurotherm.SecMan.Model.DTOs.Common;
using Eurotherm.SecMan.Model.DTOs.ProductDtos;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace Eurotherm.SecMan.BL
{
    public class ProductBl : IProductBl
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPendingChangesManager _pendingChangesManager;

        public ProductBl(IUnitOfWork unitOfWork, IPendingChangesManager pendingChangesManager)
        {
            _unitOfWork = unitOfWork;
            _pendingChangesManager = pendingChangesManager;
        }



        public async Task<ServiceResponse<ProductDto>> AddProduct(AddProductDto model, bool saveToDb = false)
        {
            var product = await _unitOfWork.ProductRepository
                                           .GetProductByName(model.Name);

            if (product is not null)
                return new(ResponseConstants.ProductAlreadyExists, HttpStatusCode.Conflict);

            if (saveToDb)
            {
                product = new Data.Entities.Product
                {
                    Description = model.Description,
                    InStock = model.InStock,
                    Name = model.Name,
                    Price = model.Price
                };
                product = _unitOfWork.ProductRepository.Add(product);
                return new ServiceResponse<ProductDto>(ResponseConstants.Success, HttpStatusCode.OK, new ProductDto
                {
                    Id = product.Id,
                    Description = product.Description,
                    InStock = product.InStock,
                    Name = product.Name,
                    Price = product.Price
                });
            }
            else
            {
                var response = await _pendingChangesManager.AddToSessionJsonAsync(model, Model.Common.JsonEntities.Product);
                return new(response.Message, response.StatusCode);
            }
        }



        public async Task<ServiceResponse<ProductDto>> UpdateProduct(UpdateProductDto model, ulong id, bool saveToDb = false)
        {
            if (model.Name != null)
            {
                var existingProduct = await _unitOfWork.ProductRepository
                                               .CheckIfProductNameIsTaken(model.Name, id);
                if (existingProduct is not null)
                    return new(ResponseConstants.ProductAlreadyExists, HttpStatusCode.Conflict);
            }

            var product = await _unitOfWork.ProductRepository.GetById(id);

            if (saveToDb)
            {
                product.Name = model.Name ?? product.Name;
                product.InStock = model.InStock ?? product.InStock;
                product.Price = model.Price ?? product.Price;
                product.Description = model.Description ?? product.Description;

                _unitOfWork.ProductRepository.Update(product);

                return new ServiceResponse<ProductDto>(ResponseConstants.Success, HttpStatusCode.OK, new ProductDto
                {
                    Id = product.Id,
                    Description = product.Description,
                    InStock = product.InStock,
                    Name = product.Name,
                    Price = product.Price
                });
            }
            else
            {
                var originalObject = new UpdateProductDto
                {
                    Description = product.Description,
                    InStock = product.InStock,
                    Name = product.Name,
                    Price = product.Price
                };

                ApiResponse res = await _pendingChangesManager.UpdateToSessionJsonAsync(model, JsonEntities.Product, originalObject, product.Id, product.Name);
                return new ServiceResponse<ProductDto>(res.Message, res.StatusCode, new ProductDto
                {
                    Description = model.Description ?? product.Description,
                    Id = id,
                    InStock = model.InStock ?? product.InStock,
                    Name = model.Name ?? product.Name,
                    Price = model.Price ?? product.Price
                });
            }
        }


        public async Task<ApiResponse> DeleteProduct(ulong id, bool saveToDb = false)
        {
            var product = await _unitOfWork.ProductRepository.GetById(id);
            if (product is null)
                return new ApiResponse(ResponseConstants.NotFound, HttpStatusCode.NotFound);
            if (saveToDb)
            {
                await _unitOfWork.ProductRepository.Delete(id);
                return new ApiResponse(ResponseConstants.Success, HttpStatusCode.OK);
            }
            else
            {
                await _pendingChangesManager.DeleteFromSessionJsonAsync(JsonEntities.Product, id, product.Name);
                return new ApiResponse(ResponseConstants.Success, HttpStatusCode.OK);
            }
        }


        public async Task<PagedResponse<List<ProductDto>>> GetAllProducts(ProductsFilterDto model)
        {
            var productsQuery = _unitOfWork.ProductRepository
                                      .GetAllAsQueryable();
            if (model.Name != null)
            {
                productsQuery = productsQuery.Where(p => p.Name.ToLower().Contains(model.Name.ToLower()));
            }

            var totalCount = await productsQuery.CountAsync();

            var products = await productsQuery.Select(x => new ProductDto
            {
                Description = x.Description,
                Id = x.Id,
                InStock = x.InStock,
                Name = x.Name,
                Price = x.Price
            }).Skip(model.Offset ?? 0)
            .Take(model.Limit ?? 500)
            .ToListAsync();

            return new PagedResponse<List<ProductDto>>(ResponseConstants.Success, HttpStatusCode.OK, products, totalCount);
        }



        public async Task<ServiceResponse<ProductDto>> GetProductById(ulong id)
        {
            var product = await _unitOfWork.ProductRepository.GetById(id);

            if(product is null)
                return new(ResponseConstants.NotFound, HttpStatusCode.NotFound);

            var productDto = new ProductDto
            {
                Description = product.Description,
                InStock = product.InStock,
                Id = product.Id,
                Name = product.Name,
                Price = product.Price
            };

            return new(ResponseConstants.Success, HttpStatusCode.OK, productDto);
        }
    }
}