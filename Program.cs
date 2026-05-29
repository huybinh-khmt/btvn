using CoffeeShop.Data;
using CoffeeShop.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    context.Database.EnsureCreated();
    if (!context.Products.Any())
    {
        context.Products.AddRange(
            new Product { Name = "Espresso Đậm Đặc", Price = 45000, CategoryId = 1, Description = "Cà phê nguyên chất pha máy, hương vị mạnh mẽ", ImageUrl = "https://images.unsplash.com/photo-1510591509098-f4fdc6d0ff04?w=500&q=80", Status = "Còn hàng", CreatedAt = DateTime.Now },
            new Product { Name = "Cappuccino Nghệ Thuật", Price = 55000, CategoryId = 1, Description = "Sự kết hợp hoàn hảo giữa espresso, sữa nóng và bọt sữa mềm mịn", ImageUrl = "https://images.unsplash.com/photo-1572442388796-11668a67e53d?w=500&q=80", Status = "Còn hàng", CreatedAt = DateTime.Now },
            new Product { Name = "Cà Phê Sữa Đá Truyền Thống", Price = 35000, CategoryId = 2, Description = "Hương vị đậm đà của cà phê Việt Nam kết hợp với sữa đặc ngọt ngào", ImageUrl = "https://images.unsplash.com/photo-1559525839-b184a4d698c7?w=500&q=80", Status = "Còn hàng", CreatedAt = DateTime.Now },
            new Product { Name = "Trà Đào Cam Sả", Price = 45000, CategoryId = 3, Description = "Giải nhiệt mùa hè với trà đào thơm mát, chua nhẹ của cam và thơm nồng của sả", ImageUrl = "https://images.unsplash.com/photo-1556679343-c7306c1976bc?w=500&q=80", Status = "Còn hàng", CreatedAt = DateTime.Now },
            new Product { Name = "Trà Vải Dâu Tây", Price = 50000, CategoryId = 3, Description = "Sự hòa quyện tuyệt vời giữa trái vải mọng nước và dâu tây tươi", ImageUrl = "https://images.unsplash.com/photo-1498804103079-a6351b050096?w=500&q=80", Status = "Còn hàng", CreatedAt = DateTime.Now }
        );
        context.SaveChanges();
    }
}

app.Run();
