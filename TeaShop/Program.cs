using System.Reflection.Metadata;
using DataModel;
using DataModel.Entities;
using DataModel.IdentityEntities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Repositories;
using Repositories.Contracts;
using ServiceContracts;
using ServiceContracts.DTO;
using ServiceContracts.DTO.Brand;
using ServiceContracts.DTO.Tea;
using ServiceContracts.ServiceContracts;
using Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(
        new AutoValidateAntiforgeryTokenAttribute());
});

builder.Services.AddScoped<ITeaService, TeaService>();
builder.Services.AddScoped<IBrandService, BrandService>();
builder.Services.AddScoped<ICartService, CartService>();

builder.Services.AddScoped(typeof(IGenericRepository<,>), typeof(GenericRepository<,>))
            .AddScoped<ITeaRepository, TeaRepository>()
            .AddScoped<IBrandRepository, BrandRepository>()
            .AddScoped<ICartRepository, CartRepository>();

builder.Services.AddAutoMapper(
    cfg => { },
    typeof(TeaProfile),
    typeof(BrandProfile),
    typeof(CartDTOProfile),
    typeof(CartItemDTOProfile)
);

builder.Services.AddDbContext<DataModelContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

//Enebling identity
//application layer
builder.Services.AddIdentity<ApplicationUser, ApplicationRole>()
.AddEntityFrameworkStores<DataModelContext>()
.AddDefaultTokenProviders()//for "forgot password"
//repository layer
.AddUserStore<UserStore<ApplicationUser, ApplicationRole, DataModelContext, Guid>>()
.AddRoleStore<RoleStore<ApplicationRole, DataModelContext, Guid>>();

// builder.Services.AddAuthorization();


var app = builder.Build();
app.UseStaticFiles();
app.UseRouting();
// app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
