using System.Reflection.Metadata;
using DataModel;
using DataModel.IdentityEntities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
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

//Enebling identity
//application layer
builder.Services.AddIdentity<ApplicationUser, ApplicationRole>()
.AddEntityFrameworkStores<DataModelContext>()
.AddDefaultTokenProviders()//for "forgot password"
//repository layer
.AddUserStore<UserStore<ApplicationUser, ApplicationRole, DataModelContext, Guid>>()
.AddRoleStore<RoleStore<ApplicationRole, DataModelContext, Guid>>();

var app = builder.Build();

app.UseStaticFiles();
app.UseAuthentication();
app.UseRouting();
app.MapControllers();

app.Run();
