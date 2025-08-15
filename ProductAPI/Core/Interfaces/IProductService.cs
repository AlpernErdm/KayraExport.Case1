using ProductManager.API.Core.Models;

namespace ProductManager.API.Core.Interfaces
{

    public interface IProductService
    {
        Task<ProductDto> GetProductByIdAsync(Guid id);
        Task<IEnumerable<ProductDto>> GetAllProductsAsync();
        Task<ProductDto> CreateProductAsync(CreateProductDto createProductDto);
        Task DeleteProductAsync(Guid id);
    }
}
