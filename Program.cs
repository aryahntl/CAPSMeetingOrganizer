
var builder = WebApplication.CreateBuilder(args);

// Register API controllers
builder.Services.AddControllers();

// Register authorization
builder.Services.AddAuthorization();

// Register authentication if configured
// builder.Services.AddAuthentication(...);

// OpenAPI
builder.Services.AddOpenApi();

// CORS Configuration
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

// OpenAPI - Development only
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// HTTPS
app.UseHttpsRedirection();

// CORS
app.UseCors("AllowAngular");

// Authentication and Authorization
app.UseAuthorization();

// Angular static files
app.UseDefaultFiles();
app.UseStaticFiles();

// Backend API endpoints
app.MapControllers();

// Angular routing fallback
app.MapFallbackToFile("index.html");

app.Run();
