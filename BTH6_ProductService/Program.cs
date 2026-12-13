
using Microsoft.EntityFrameworkCore;
using BTH6_ProductService.Data;
using BTH6_ProductService.Models;

var builder = WebApplication.CreateBuilder(args);

// Đăng ký Controller
builder.Services.AddControllers();

// Đăng ký SQLite Database
builder.Services.AddDbContext<ProductDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

// Đăng ký Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Cấu hình cổng chạy
builder.WebHost.UseUrls("http://localhost:5001");

var app = builder.Build();

// Tạo database và dữ liệu mẫu
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ProductDbContext>();

    db.Database.EnsureCreated();

    if (!db.Products.Any())
    {
        db.Products.AddRange(
            new Product
            {
                Name = "Laptop Dell",
                Description = "Laptop Dell Core i5",
                Price = 15000000,
                Cost = 12000000,
                Quantity = 20
            },
            new Product
            {
                Name = "Chuột Logitech",
                Description = "Chuột không dây",
                Price = 350000,
                Cost = 200000,
                Quantity = 50
            },
            new Product
            {
                Name = "Bàn phím cơ",
                Description = "Bàn phím cơ RGB",
                Price = 1200000,
                Cost = 800000,
                Quantity = 30
            }
        );

        db.SaveChanges();
    }
}

// Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();
