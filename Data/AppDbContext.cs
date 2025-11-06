// src/Data/AppDbContext.cs
using Microsoft.EntityFrameworkCore; // ĐẢM BẢO CÓ DÒNG NÀY!
using ProductManagement.Models;

namespace ProductManagement.Data
{
    public class AppDbContext : DbContext // ĐẢM BẢO AppDbContext KẾ THỪA TỪ DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Có thể thêm cấu hình model tại đây nếu cần
            base.OnModelCreating(modelBuilder);
        }
    }
}