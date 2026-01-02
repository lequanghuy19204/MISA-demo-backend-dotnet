using backend.demo.dotnet.Repositories;
using backend.demo.dotnet.Repositories.Interfaces;
using backend.demo.dotnet.Services;
using backend.demo.dotnet.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Dapper tự động map snake_case → PascalCase    
Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Đăng ký AutoMapper
builder.Services.AddAutoMapper(typeof(Program));

// Đăng ký Dependency Injection
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<ICustomerService, CustomerService>();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
