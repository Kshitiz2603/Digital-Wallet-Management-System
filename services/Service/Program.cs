using BusinessLogic;
using Repository;
using Interfaces;
using Npgsql;

var builder = WebApplication.CreateBuilder(args);

if (builder.Environment.IsDevelopment())
    builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Database
Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;
var connectionString = builder.Configuration.GetConnectionString("WalletDb")
    ?? throw new InvalidOperationException("WalletDb connection string is missing.");
builder.Services.AddSingleton(_ => NpgsqlDataSource.Create(connectionString));

builder.Services.AddScoped<IPaymentsBusinessLogic, PaymentsBusinessLogic>();
builder.Services.AddScoped<IPaymentsRepository,PaymentsRepository>();

var app = builder.Build();

//CORS Configuration
const string MyAllowSpecificOrigins = "_myAllowSpecificOrigins"; //"http://localhost:3000"
app.UseCors(builder =>
{
    builder.WithOrigins("http://localhost:4200")
           .AllowAnyHeader()
           .AllowAnyMethod();
}); 

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();


app.Run();
