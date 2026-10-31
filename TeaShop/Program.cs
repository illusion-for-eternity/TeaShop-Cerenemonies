using ServiceContracts;
using Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddScoped<ITeaService, TeaService>();
builder.Services.AddScoped<IBrandService, BrandService>();

var app = builder.Build();
app.Run();
