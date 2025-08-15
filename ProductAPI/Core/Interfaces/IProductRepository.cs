using ProductManager.API.Core.Entities;

namespace ProductManager.API.Core.Interfaces
{
    public interface IProductRepository
    {
        Task<Product?> GetByIdAsync(Guid id);
        Task<IEnumerable<Product>> GetAllAsync();
        Task AddAsync(Product product);
        void Delete(Product product);
        Task<int> SaveChangesAsync();
    }
}
