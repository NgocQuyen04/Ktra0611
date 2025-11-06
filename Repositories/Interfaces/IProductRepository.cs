using ProductManagement.Models;

namespace ProductManagement.Repositories.Interfaces
{
    public interface IProductRepository
    {
         Task<IEnumerable<Product>> GetAllProductsAsync();
        Task<Product?> GetProductByIdAsync(int id); // Trả về Product hoặc null
        Task AddProductAsync(Product product);
        Task UpdateProductAsync(Product product);
        Task DeleteProductAsync(int id);
        Task<bool> ProductExistsAsync(int id); // Kiểm tra sản phẩm tồn tại
        Task SaveChangesAsync(); // Lưu thay đổi vào DB
    }
}