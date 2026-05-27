using HomeSimulation1.DAL;
using HomeSimulation1.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default"));
});
builder.Services.AddIdentity<AppUser, IdentityRole>(opt =>
{
    opt.User.AllowedUserNameCharacters = "asdfghjklqwertyuiopzxcvbnmASDFGHJKLQWERTYUIOPZXCVBNM1234567890";
    opt.User.RequireUniqueEmail = true;
    opt.Password.RequireDigit = true;
    opt.Password.RequireLowercase = true;
    opt.Password.RequireNonAlphanumeric = true;
    opt.Password.RequiredLength = 8;
}).AddEntityFrameworkStores<AppDbContext>();
var app = builder.Build();
app.MapControllerRoute(name: "areas", pattern: "{area:exists}/{Controller=Dashboard}/{Action=Index}/{Id?}");
app.MapControllerRoute(name: "Default", pattern: "{Controller=Home}/{Action=Index}/{Id?}");

app.UseStaticFiles();

app.Run();
