
var builder = WebApplication.CreateBuilder(args);

// =============================================
// SERVICE CONFIGURATION
// =============================================

// Register API controllers
builder.Services.AddControllers();

// Allow all CORS requests (temporary development configuration)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});

// Register authorization
builder.Services.AddAuthorization();

// OpenAPI
builder.Services.AddOpenApi();

// =============================================
// BUILD APPLICATION
// =============================================

var app = builder.Build();

// =============================================
// DEVELOPMENT CONFIGURATION
// =============================================

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseDeveloperExceptionPage();
}
else
{
    // =============================================
    // ANGULAR STATIC FILE CONFIGURATION
    // PRODUCTION ONLY
    // =============================================

    app.UseDefaultFiles();

    app.UseStaticFiles();
}

// =============================================
// HTTPS CONFIGURATION
// =============================================

// Enable when HTTPS is configured correctly.
// app.UseHttpsRedirection();

// =============================================
// AUTHORIZATION
// =============================================

// Enable CORS
app.UseCors("AllowAll");

app.UseAuthorization();

// =============================================
// MEETING ORGANIZER API ROUTES
// =============================================

app.MapControllers();

// =============================================
// ANGULAR ROUTING FALLBACK
// PRODUCTION ONLY
// =============================================

if (!app.Environment.IsDevelopment())
{
    app.MapFallbackToFile("index.html");
}

// =============================================
// START APPLICATION
// =============================================

app.Run();
