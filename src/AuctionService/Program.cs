using AuctionService.Data;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using AuctionService.RequestHelpers;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddDbContext<AuctionDbContext>(opt =>
    opt.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
//builder.Services.AddOpenApi();

//builder.Services.AddAutoMapper(typeof(Program).Assembly); // from the course, but not working for me. I had to use the following line instead:
//builder.Services.AddAutoMapper(cfg => { }, typeof(Program).Assembly); //recommended by ChatGPT
builder.Services.AddAutoMapper(cfg => { }, typeof(MappingProfiles)); //recommended by ChatGPT for the Auto Mapper 16,  MappingProfiles class I created in the RequestHelpers folder, and it works for me. I had to add the using statement for AuctionService.RequestHelpers at the top of this file.

var app = builder.Build();

// Configure the HTTP request pipeline.
// if (app.Environment.IsDevelopment())
// {
//     app.MapOpenApi();
// }

//app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();
try
{
    DbInitializer.InitDb(app);
}
catch (Exception e)
{
    Console.WriteLine($"Error initializing database: {e}");
}

app.Run();
