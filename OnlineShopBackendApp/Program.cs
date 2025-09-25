using Microsoft.AspNetCore.Mvc;
using OnlineShopBackendApp.Controller;
using OnlineShopBackendApp.Database;
using OnlineShopBackendApp.Model;
using OnlineShopBackendApp.Transliterators;
using static OnlineShopBackendApp.Controller.OrderController;

var builder = WebApplication.CreateBuilder(args);

// добавление сервисов в IoC-контейнер
builder.Services.AddDbContext<ApplicationDbContext>();

builder.Services.AddTransient<CategoryScenarios>();
builder.Services.AddTransient<ProductScenarios>();
builder.Services.AddTransient<ClientScenarios>();
builder.Services.AddTransient<OrderScenarios>();

builder.Services.AddTransient<IProductRepository, ProductRepository>();
builder.Services.AddTransient<ICategoryRepository, CategoryRepository>();
builder.Services.AddTransient<IClientRepository, ClientRepositiry>();
builder.Services.AddTransient<IOrderRepository, OrderRepository>();

builder.Services.AddTransient<ProductInOrderRequest>();

builder.Services.AddTransient<OrderProduct>();


builder.Services.AddTransient<ITransliterator, RusEngTransliterator>();

builder.Services.AddControllers();  // добавление контроллеров в IoC-контейнер

builder.Services.AddScoped<MainController>();

var app = builder.Build();

app.MapControllers(); // добавить контроллеры в приложение

app.Run();
