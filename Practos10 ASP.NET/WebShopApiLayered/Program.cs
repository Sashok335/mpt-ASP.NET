using AutoMapper;
using Microsoft.EntityFrameworkCore;
using WebShopApi;
using WebShopApi.Data;

var builder = WebApplication.CreateBuilder(args);

var configuredConnection = builder.Configuration.GetConnectionString("WebShop")
    ?? throw new InvalidOperationException("The WebShop connection string is missing.");
var connectionString = await LocalDbConnection.ResolveAsync(configuredConnection);
builder.Services.AddDbContext<WebShopDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddApplicationLayers(builder.Configuration);
builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
app.Services.GetRequiredService<MapperConfiguration>().AssertConfigurationIsValid();

app.UseExceptionHandler();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();
app.Run();
