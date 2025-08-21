using Eurotherm.SecMan.Model.DTOs.Common;
using Eurotherm.SecMan.Model.DTOs.ProductDtos;

namespace Eurotherm.SecMan.BL
{
    public interface IProductBl
    {
        Task<ServiceResponse<ProductDto>> AddProduct(AddProductDto model, bool saveToDb = false);
        Task<ApiResponse> DeleteProduct(ulong id, bool saveToDb = false);
        Task<PagedResponse<List<ProductDto>>> GetAllProducts(ProductsFilterDto model);
        Task<ServiceResponse<ProductDto>> GetProductById(ulong id);
        Task<ServiceResponse<ProductDto>> UpdateProduct(UpdateProductDto model, ulong id, bool saveToDb = false);
    }
}