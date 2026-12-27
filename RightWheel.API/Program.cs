using Microsoft.EntityFrameworkCore;
using RightWheel.API;
using RightWheel.API.BackgroundJobs;
using RightWheel.Application.Repositories;
using RightWheel.Application.Services;
using RightWheel.Infrastructure;
using RightWheel.Infrastructure.Repositories;
using System.Text.Json.Serialization;
using Amazon.S3;
using RightWheel.Application.Common.Storage;
using RightWheel.Infrastructure.Storage;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(
            new JsonStringEnumConverter()
        );
    });
builder.Services.AddSingleton<IAmazonS3>(_ =>
{
    var s3 = builder.Configuration.GetSection("S3");
    return new AmazonS3Client(
        s3["AccessKey"],
        s3["SecretKey"],
        new AmazonS3Config { ServiceURL = s3["Endpoint"] });
});
builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(
    builder.Configuration.GetConnectionString("DefaultConnection")
));
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IPartRepository, PartRepository>();
builder.Services.AddScoped<IPartService, PartService>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<ICarRepository, CarRepository>();
builder.Services.AddScoped<ICarService, CarService>();
builder.Services.AddScoped<IImageRepository, ImageRepository>();
builder.Services.AddScoped<IImageService, ImageService>();
builder.Services.AddScoped<IFileStorage, S3FileStorage>();
builder.Services.AddHostedService<OrderExpirationService>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy.WithOrigins("http://localhost:3000", "http://localhost:5173", "https://japancarpartweb.danielpchelincev123.workers.dev")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseSwagger();
app.UseSwaggerUI();
app.UseCors("Frontend");

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
}

app.MapGet("/health", async (AppDbContext db) =>
{
    var ok = await db.Database.CanConnectAsync();
    return ok ? Results.Ok(new { status = "ok" }) : Results.StatusCode(503);
});

app.MapControllers();

app.Run();
