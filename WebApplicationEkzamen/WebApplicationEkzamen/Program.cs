using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WebApplicationEkzamen.Data;
using WebApplicationEkzamen.Data.Entities.Identity;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<MyContext>(opt =>
    opt.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

//??????? ???????????? ??? UserManager ? RoleManager ? SigninManager - ?????????? cookies
builder.Services.AddIdentity<UserEntity, RoleEntity>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequiredLength = 6;
    options.Password.RequiredUniqueChars = 1;
})
    .AddEntityFrameworkStores<MyContext>()
    .AddDefaultTokenProviders();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Main}/{action=Index}/{id?}")
    .WithStaticAssets();

using var scope = app.Services.CreateScope();
var myDbContext = scope.ServiceProvider.GetService<MyContext>();
var roleManager = scope.ServiceProvider.GetService<RoleManager<RoleEntity>>();
var userManager = scope.ServiceProvider.GetService<UserManager<UserEntity>>();

if (myDbContext != null)
{

    if (!roleManager.Roles.Any())
    {
        RoleEntity[] roles = {
            new () { Name = "Admin" },
            new () { Name = "Manager" },
            new () { Name = "User" }
        };
        foreach (var role in roles)
            await roleManager.CreateAsync(role);
    }
    if (!userManager.Users.Any())
    {
        var admin = new UserEntity
        {
            Email = "admin@gmail.com",
            UserName = "admin@gmail.com",
            FirstName = "aaaa",
            LastName = "alalala",
            Image = "default.jpg"
        };
        var result = await userManager.CreateAsync(admin, "123456");
        if (result.Succeeded)
            await userManager.AddToRoleAsync(admin, "Admin");
    }
}

app.Run();
