using Microsoft.EntityFrameworkCore;
using IOMM.api.Data;
using IOMM.api.Endpoints;
using IOMM.api.Models.Enums;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Database connection missing.");

// Later to be moved into ENUM mapping configuration
builder.Services.AddDbContext<IommDbContext>(options => options.UseNpgsql(connectionString, npgsql =>
{
    npgsql.MapEnum<WorkOrderPriority>("work_order_priority");
    npgsql.MapEnum<WorkOrderStatus>("work_order_status");
}));

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:4200").AllowAnyHeader().AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseCors("AngularFrontend");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// Endpoints
app.MapEmployeeEndpoints();
app.MapEquipmentEndpoints();
app.MapWorkOrderEndpoints();

app.Run();