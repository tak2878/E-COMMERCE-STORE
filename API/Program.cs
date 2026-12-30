using API.Data;
using API.Entities;
using API.Middleware;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddDbContext<StoreContext>(opt =>
{
    opt.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection"));
});
builder.Services.AddCors();

builder.Services.AddTransient<ExceptionMiddleware>();

builder.Services.AddIdentityApiEndpoints<User>(opt =>
{
    opt.User.RequireUniqueEmail = true;
}).AddRoles<IdentityRole>().AddEntityFrameworkStores<StoreContext>();



var app = builder.Build();
app.UseMiddleware<ExceptionMiddleware>();

app.UseCors(opt =>
{
    opt.AllowAnyHeader().AllowAnyMethod().AllowCredentials().WithOrigins("http://localhost:3000", "http://localhost:3000");
});
app.UseAuthentication();
app.UseAuthentication();
app.MapControllers();
app.MapGroup("api").MapIdentityApi<User>();  //api/login
// app.UseCors(policy =>
// {
//     policy.AllowAnyOrigin()
//           .AllowAnyHeader()
//           .AllowAnyMethod();
// });

app.MapControllers();

DbInitializer.InitDb(app);

app.Run();
