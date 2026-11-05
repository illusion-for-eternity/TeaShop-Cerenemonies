using DataModel;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Repositories;
using Repositories.Contracts;
using ServiceContracts;
using ServiceContracts.DTO.Brand;
using ServiceContracts.DTO.Tea;
using Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddScoped<ITeaService, TeaService>();
builder.Services.AddScoped<IBrandService, BrandService>();

builder.Services.AddScoped(typeof(IGenericRepository<,>), typeof(GenericRepository<,>))
            .AddScoped<ITeaRepository, TeaRepository>()
            .AddScoped<IBrandRepository, BrandRepository>();

builder.Services.AddAutoMapper(
    cfg => { },
    typeof(TeaProfile),
    typeof(BrandProfile)
);

builder.Services.AddDbContext<DataModelContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

var app = builder.Build();

app.UseStaticFiles();

app.UseRouting();

app.MapControllers();

app.Run();
