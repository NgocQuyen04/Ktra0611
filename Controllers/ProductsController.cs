using Microsoft.AspNetCore.Mvc;
using ProductManagement.DTOs; // Import DTOs
using ProductManagement.Services.Interfaces; // Import Service Interface
using System.Net; // Để sử dụng mã trạng thái HTTP
namespace ProductManagement.Controllers
{
    [Route("api/[controller]")] // Định nghĩa base route cho Controller này (/api/products)
    [ApiController] // Đánh dấu đây là một API Controller
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService; // Biến private để giữ Service

        public ProductsController(IProductService productService)
        {
            _productService = productService; // Inject IProductService
        }

        // GET: api/products
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<ProductDto>), (int)HttpStatusCode.OK)] // Mô tả kiểu trả về thành công
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetProducts()
        {
            var products = await _productService.GetAllProductsAsync();
            return Ok(products); // Trả về 200 OK
        }

        // GET: api/products/{id}
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ProductDto), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)] // Mô tả lỗi 404
        public async Task<ActionResult<ProductDto>> GetProduct(int id)
        {
            var product = await _productService.GetProductByIdAsync(id);

            if (product == null)
            {
                return NotFound(); // Trả về 404 Not Found nếu không tìm thấy
            }

            return Ok(product); // Trả về 200 OK
        }

        // POST: api/products
        [HttpPost]
        [ProducesResponseType(typeof(ProductDto), (int)HttpStatusCode.Created)] // Mô tả trả về 201 Created
        [ProducesResponseType((int)HttpStatusCode.BadRequest)] // Mô tả lỗi 400
        public async Task<ActionResult<ProductDto>> PostProduct([FromBody] ProductCreateDto productCreateDto)
        {
            // ModelState.IsValid kiểm tra các Data Annotations trong ProductCreateDto
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); // Trả về 400 Bad Request với chi tiết lỗi validation
            }

            var newProduct = await _productService.AddProductAsync(productCreateDto);
            // Trả về 201 Created cùng với URL của tài nguyên mới và đối tượng đã tạo
            return CreatedAtAction(nameof(GetProduct), new { id = newProduct.Id }, newProduct);
        }

        // PUT: api/products/{id}
        [HttpPut("{id}")]
        [ProducesResponseType((int)HttpStatusCode.NoContent)] // Mô tả 204 No Content
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> PutProduct(int id, [FromBody] ProductUpdateDto productUpdateDto)
        {
            if (id <= 0)
            {
                return BadRequest("ID sản phẩm không hợp lệ."); // ID truyền vào không hợp lệ
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); // Trả về 400 Bad Request với chi tiết lỗi validation
            }

            var updated = await _productService.UpdateProductAsync(id, productUpdateDto);

            if (!updated)
            {
                return NotFound(); // Trả về 404 Not Found nếu không tìm thấy sản phẩm
            }

            return NoContent(); // Trả về 204 No Content cho yêu cầu PUT thành công
        }

        // DELETE: api/products/{id}
        [HttpDelete("{id}")]
        [ProducesResponseType((int)HttpStatusCode.NoContent)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            if (id <= 0)
            {
                return BadRequest("ID sản phẩm không hợp lệ."); // ID truyền vào không hợp lệ
            }

            var deleted = await _productService.DeleteProductAsync(id);

            if (!deleted)
            {
                return NotFound(); // Trả về 404 Not Found nếu không tìm thấy sản phẩm
            }

            return NoContent(); // Trả về 204 No Content
        }
    }
}