using Enteties;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Repositories;
using Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

// Configure the HTTP request pipeline.
builder.Services.AddScoped<IUsersService, UsersService>();
builder.Services.AddScoped<IpasswordServices, passwordServices>();
builder.Services.AddScoped<IUsersRepository, UsersRepository>();

builder.Services.AddDbContext<API_shopContext>(static option => option.UseSqlServer("Data Source=srv2\\pupils;Initial Catalog=API_shop_328474861;Integrated Security=True;Trust Server Certificate=True"));


var app = builder.Build();

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseAuthorization();

app.MapControllers();

app.Run();


