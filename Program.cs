using Repository_UnitOfWork_Dapper.Data;
using Repository_UnitOfWork_Dapper.Repositories.Interfaces;
using Repository_UnitOfWork_Dapper.Repositories.Services;

var builder = WebApplication.CreateBuilder(args);

// Add controllers
builder.Services.AddControllers();

// Add Swagger services
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register Dapper + Unit of Work
builder.Services.AddScoped<IDbContext, DapperDbContext>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

var app = builder.Build();

// Enable Swagger ONLY in development  
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Dapper API V1");
        c.RoutePrefix = string.Empty; // Open Swagger as root (localhost:5000)
    });
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();
