var builder = WebApplication.CreateBuilder(args);

// Registrar controladores
builder.Services.AddControllers();

// OpenAPI
builder.Services.AddOpenApi();

var app = builder.Build();

// OpenAPI
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// Mapear controladores
app.MapControllers();

app.Run();