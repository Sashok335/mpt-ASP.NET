using AutoMapper;
using Microsoft.EntityFrameworkCore;
using WebShopApi;
using WebShopApi.Data;
using WebShopApi.Security;

var builder = WebApplication.CreateBuilder(args);
DevelopmentSetup.ConfigureKey(builder);
var configuredConnection = builder.Configuration.GetConnectionString("WebShop")
    ?? throw new InvalidOperationException("The WebShop connection string is missing.");
var connectionString = await LocalDbConnection.ResolveAsync(configuredConnection);
builder.Services.AddDbContext<WebShopDbContext>(options => options.UseSqlServer(connectionString));
builder.Services.AddApplicationLayers(builder.Configuration);
builder.Services.AddApiSecurity(builder.Configuration);
builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();
app.Services.GetRequiredService<MapperConfiguration>().AssertConfigurationIsValid();
if (app.Environment.IsDevelopment()) await DevelopmentSetup.SeedAsync(app.Services);
app.UseExceptionHandler();
app.UseRouting();
app.UseCors("Frontend");
app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();
if (app.Environment.IsDevelopment()) { app.UseSwagger(); app.UseSwaggerUI(); }
app.MapControllers();
app.Run();
