
var builder = WebApplication.CreateBuilder(args);

// Register API controllers
builder.Services.AddControllers();

// OpenAPI
builder.Services.AddOpenApi();

var app = builder.Build();

// OpenAPI - Development only
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// Serve Angular files from wwwroot
app.UseDefaultFiles();
app.UseStaticFiles();

// API authorization middleware
app.UseAuthorization();

// API endpoints
app.MapControllers();

// Angular routing fallback
app.MapFallbackToFile("index.html");

app.Run();
