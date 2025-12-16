using NickInventoryAuditor.DataAccess.Repositories;
using Microsoft.Data.SqlClient;

const string APP_VERSION = "1.0";

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Configuration
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true)
    .AddEnvironmentVariables();

Console.WriteLine($"NickMobile version {APP_VERSION}");

// Debug: Check what environment you're running in
Console.WriteLine($"Environment: {builder.Environment.EnvironmentName}");

// Debug: Check all connection strings
var configSection = builder.Configuration.GetSection("ConnectionStrings");
foreach (var child in configSection.GetChildren())
{
    Console.WriteLine($"Key: {child.Key}, Value: {child.Value}");
}

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
var timeout = builder.Configuration["timeout"];

if (string.IsNullOrEmpty(connectionString))
{
    throw new Exception("Connection string 'DefaultConnection' is null or empty");
}

// check if connection string is OK 
using (var connection = new SqlConnection(connectionString + $";Connect Timeout={timeout}"))
{
    try
    {
        connection.Open();
    }
    catch (SqlException)
    {
        Console.WriteLine("Can't connect to database !!!");
        Console.Read();
        throw new Exception("Can't connect to database !!!");
    }
}

builder.Services.AddScoped<IProductRepository>(provider => new ProductRepository(connectionString));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
