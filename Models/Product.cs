using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace ProductManagement.Models
{
    public class Product
    {
        [Key] // Đánh dấu Id là khóa chính
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)] // Tự động tăng
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên sản phẩm là bắt buộc.")] // Ràng buộc Required
        [MinLength(3, ErrorMessage = "Tên sản phẩm phải có ít nhất 3 ký tự.")] // Ràng buộc MinLength
        public string Name { get; set; } = string.Empty; // Khởi tạo để tránh null

        [Required(ErrorMessage = "Giá sản phẩm là bắt buộc.")] // Ràng buộc Required
        [Range(0.01, double.MaxValue, ErrorMessage = "Giá sản phẩm phải lớn hơn 0.")] // Ràng buộc > 0
        [Column(TypeName = "decimal(18, 2)")] // Cấu hình kiểu dữ liệu chính xác cho SQL Server
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Số lượng tồn kho là bắt buộc.")] // Ràng buộc Required
        [Range(0, int.MaxValue, ErrorMessage = "Số lượng tồn kho không được âm.")] // Ràng buộc >= 0
        public int Stock { get; set; }

        public string? Description { get; set; } // Dấu ? cho phép trường này là null (tùy chọn)
    }
}