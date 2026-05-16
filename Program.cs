using Microsoft.EntityFrameworkCore;
using PruebaASPNET.Infrastructure;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();


/* EJEMPLOS DE INDEPENDENCIAS
 * 
 * // Registro de DbContext (ya lo tienes)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Registro de repositorios (capa Infrastructure)
builder.Services.AddScoped<IProductRepository, ProductRepository>();

// Registro de servicios (capa Application)
builder.Services.AddScoped<IProductService, ProductService>();

// Registro de caso de uso (si usas Use Cases explícitos)
builder.Services.AddScoped<CreateProductUseCase>();

// Controladores ya se registran con AddControllers()

*/