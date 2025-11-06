// src/Program.cs
using Microsoft.EntityFrameworkCore;
using ProductManagement.Data;
using ProductManagement.Repositories;
using ProductManagement.Repositories.Interfaces;
using ProductManagement.Services;
using ProductManagement.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Thêm dịch vụ cho Controllers để xử lý các yêu cầu HTTP
builder.Services.AddControllers();

// Cấu hình Swagger/OpenAPI để tạo tài liệu API và UI thử nghiệm
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 1. Cấu hình Entity Framework Core để sử dụng SQL Server
// Đăng ký AppDbContext vào Dependency Injection container.
// Nó sẽ sử dụng chuỗi kết nối "DefaultConnection" từ appsettings.json
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. Đăng ký Repositories vào Dependency Injection container
// Sử dụng AddScoped: Một instance của Repository sẽ được tạo cho mỗi request HTTP
// Điều này giúp quản lý DbContext hiệu quả trong mỗi request
builder.Services.AddScoped<IProductRepository, ProductRepository>();

// 3. Đăng ký Services vào Dependency Injection container
// Tương tự, một instance của Service sẽ được tạo cho mỗi request HTTP
builder.Services.AddScoped<IProductService, ProductService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
// Cấu hình pipeline xử lý yêu cầu HTTP.
// Trong môi trường phát triển, sử dụng Swagger UI để dễ dàng kiểm tra API
if (app.Environment.IsDevelopment())
{
    app.UseSwagger(); // Bật middleware Swagger JSON endpoint
    app.UseSwaggerUI(); // Bật middleware Swagger UI
}

// Bắt buộc chuyển hướng HTTP sang HTTPS để tăng cường bảo mật
app.UseHttpsRedirection();

// Kích hoạt ủy quyền (Authorization) cho các endpoint API
app.UseAuthorization();

// Map các Controller thành các endpoint API
app.MapControllers();

// Chạy ứng dụng web
app.Run();