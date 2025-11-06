using ProductManagement.DTOs; // Import DTOs
using ProductManagement.Models; // Import Model Product
using ProductManagement.Repositories.Interfaces; // Import Repository Interface
using ProductManagement.Services.Interfaces; // Import Service Interface
namespace ProductManagement.Services
{
    public class ProductService : IProductService
    {
private readonly IProductRepository _productRepository; // Biến private để giữ Repository

        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository; // Inject IProductRepository
        }

        public async Task<IEnumerable<ProductDto>> GetAllProductsAsync()
        {
            var products = await _productRepository.GetAllProductsAsync();
            // Ánh xạ từ Model Product sang ProductDto
            return products.Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                Stock = p.Stock,
                Description = p.Description
            });
        }

        public async Task<ProductDto?> GetProductByIdAsync(int id)
        {
            var product = await _productRepository.GetProductByIdAsync(id);
            if (product == null)
            {
                return null;
            }
            // Ánh xạ từ Model Product sang ProductDto
            return new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                Stock = product.Stock,
                Description = product.Description
            };
        }

        public async Task<ProductDto> AddProductAsync(ProductCreateDto productCreateDto)
        {
            // Ánh xạ từ ProductCreateDto sang Model Product
            var product = new Product
            {
                Name = productCreateDto.Name,
                Price = productCreateDto.Price,
                Stock = productCreateDto.Stock,
                Description = productCreateDto.Description
            };

            await _productRepository.AddProductAsync(product);
            await _productRepository.SaveChangesAsync(); // Lưu thay đổi sau khi thêm

            // Trả về ProductDto của sản phẩm vừa tạo (có ID được sinh ra)
            return new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                Stock = product.Stock,
                Description = product.Description
            };
        }

        public async Task<bool> UpdateProductAsync(int id, ProductUpdateDto productUpdateDto)
        {
            var existingProduct = await _productRepository.GetProductByIdAsync(id);
            if (existingProduct == null)
            {
                return false; // Không tìm thấy sản phẩm để cập nhật
            }

            // Cập nhật các thuộc tính của Model Product từ ProductUpdateDto
            existingProduct.Name = productUpdateDto.Name;
            existingProduct.Price = productUpdateDto.Price;
            existingProduct.Stock = productUpdateDto.Stock;
            existingProduct.Description = productUpdateDto.Description;

            await _productRepository.UpdateProductAsync(existingProduct);
            await _productRepository.SaveChangesAsync(); // Lưu thay đổi sau khi cập nhật
            return true;
        }

        public async Task<bool> DeleteProductAsync(int id)
        {
            var productExists = await _productRepository.ProductExistsAsync(id);
            if (!productExists)
            {
                return false; // Không tìm thấy sản phẩm để xóa
            }

            await _productRepository.DeleteProductAsync(id);
            await _productRepository.SaveChangesAsync(); // Lưu thay đổi sau khi xóa
            return true;
        }
    }
}