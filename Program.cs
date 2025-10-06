using Microsoft.EntityFrameworkCore;
using DemoApp.Data;
using DemoApp.Repositories;
using DemoApp.Middlewares;
using MediatR;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// EF Core In-Memory
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseInMemoryDatabase("EmployeeDb"));

// Repository
builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();

// ✅ MediatR registration
builder.Services.AddMediatR(Assembly.GetExecutingAssembly());

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseMiddleware<ErrorHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
