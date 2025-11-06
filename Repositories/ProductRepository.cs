using Microsoft.EntityFrameworkCore;
using ProductManagement.Data; // Import AppDbContext
using ProductManagement.Models; // Import Model Product
using ProductManagement.Repositories.Interfaces; // Import interface
namespace ProductManagement.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _context; // Biến private để giữ AppDbContext

        public ProductRepository(AppDbContext context)
        {
            _context = context; // Inject AppDbContext qua constructor
        }

        public async Task<IEnumerable<Product>> GetAllProductsAsync()
        {
            return await _context.Products.ToListAsync();
        }

        public async Task<Product?> GetProductByIdAsync(int id)
        {
            return await _context.Products.FindAsync(id);
        }

        public async Task AddProductAsync(Product product)
        {
            await _context.Products.AddAsync(product);
        }

        public Task UpdateProductAsync(Product product) // Không còn 'async'
        {
            _context.Entry(product).State = EntityState.Modified;
            return Task.CompletedTask; // Trả về một Task đã hoàn thành
        }

        public async Task DeleteProductAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                _context.Products.Remove(product); // Xóa đối tượng
            }
        }

        public async Task<bool> ProductExistsAsync(int id)
        {
            return await _context.Products.AnyAsync(e => e.Id == id);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync(); // Lưu tất cả thay đổi vào DB
        }
    }
}