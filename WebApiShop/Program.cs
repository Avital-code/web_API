<<<<<<< HEAD
﻿using Enteties;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Repositories;
using Services;

=======
>>>>>>> 2af8f0e94e341ff55e70c5581ac1443b7ee5b926
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

<<<<<<< HEAD
// Configure the HTTP request pipeline.
builder.Services.AddScoped<IUsersService, UsersService>();
builder.Services.AddScoped<IpasswordServices, passwordServices>();
builder.Services.AddScoped<IUsersRepository, UsersRepository>();

builder.Services.AddDbContext<API_shopContext>(static option => option.UseSqlServer("Data Source=srv2\\pupils;Initial Catalog=API_shop_328474861;Integrated Security=True;Trust Server Certificate=True"));


var app = builder.Build();

=======
var app = builder.Build();

// Configure the HTTP request pipeline.

>>>>>>> 2af8f0e94e341ff55e70c5581ac1443b7ee5b926
app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseAuthorization();

app.MapControllers();

app.Run();
<<<<<<< HEAD


=======
>>>>>>> 2af8f0e94e341ff55e70c5581ac1443b7ee5b926
