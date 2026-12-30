using BusinessLogic;
using Repository;
using Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddOpenApi();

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
