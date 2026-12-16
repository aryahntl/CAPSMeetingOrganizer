
var builder = WebApplication.CreateBuilder(args);

// API Controllers
builder.Services.AddControllers();

// Authorization
builder.Services.AddAuthorization();

// OpenAPI
builder.Services.AddOpenApi();

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy
            .WithOrigins(
                "http://localhost:4200",
                "https://localhost:4200"
            )
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

// OpenAPI
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// HTTPS
app.UseHttpsRedirection();

// CORS MUST be before authorization
app.UseCors("AllowAngular");

// Authorization
app.UseAuthorization();

// API endpoints
app.MapControllers();

app.Run();
