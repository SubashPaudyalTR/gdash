using Microsoft.EntityFrameworkCore;
using YuViDash.Api.Data;
using YuViDash.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();

// Configure PostgreSQL DbContext
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
    ?? "Host=localhost;Port=5432;Database=yuvdash;Username=yuvdash;Password=yuvdash";

builder.Services.AddDbContext<YuViDashDbContext>(options =>
    options.UseNpgsql(connectionString));

// Register services
builder.Services.AddSingleton<IProfanityFilter, ProfanityFilter>();

// Configure CORS for Angular frontend
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// Configure Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "YuVi GDash API",
        Version = "v1.0.0",
        Description = "API for YuVi GDash game - a Geometry Dash inspired auto-runner"
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "YuVi GDash API v1");
        c.RoutePrefix = "swagger";
    });
}
else
{
    // Only use HTTPS redirection in non-development environments
    app.UseHttpsRedirection();
}

// Enable CORS
app.UseCors("AllowFrontend");

app.UseAuthorization();

app.MapControllers();

app.Logger.LogInformation("YuVi GDash API starting...");
app.Logger.LogInformation("Swagger UI available at: http://localhost:5000/swagger");

app.Run();
