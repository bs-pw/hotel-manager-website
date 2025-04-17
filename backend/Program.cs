using backend.Services;
using database;
using database.Context;
using Microsoft.EntityFrameworkCore;
// using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add database services
builder.Services.AddDatabaseServices(builder.Configuration);

// Register hotel service. It lives only when making request
builder.Services.AddScoped<IHotelService, HotelService>();

// Configure CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// Automatically apply migrations at startup
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    dbContext.Database.Migrate();
}

// if (app.Environment.IsDevelopment()) {}
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "API V1");
    c.RoutePrefix = "api";
});
app.UseDeveloperExceptionPage();


// Use CORS middleware - this must be called before UseRouting
app.UseCors("AllowReactApp");

app.MapControllers();

// Static files configuration for frontend
// app.UseDefaultFiles();
// app.UseStaticFiles();
// app.MapFallbackToFile("index.html");

app.Run();