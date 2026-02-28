using EmployeePlayground.Data;
using EmployeePlayground.Models;
using EmployeePlayground.Services;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.AddSqlServerDbContext<EmployeeDbContext>("employeedb");
builder.Services.AddOpenApi();
builder.Services.ConfigureHttpJsonOptions(o => o.SerializerOptions.MaxDepth = 1024);
builder.Services.AddScoped<IEmployeeService, EmployeeService>();
builder.Services.AddScoped<DatabaseSeeder>();
builder.Services.AddHostedService<DatabaseInitializer>();

var app = builder.Build();

app.MapDefaultEndpoints();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapGet("/employee/{id:int}", async (int id, IEmployeeService svc, CancellationToken ct) =>
{
    var employee = await svc.GetEmployeeWithSubordinatesAsync(id, ct);
    return employee is null ? Results.NotFound() : Results.Ok(employee);
})
.WithName("GetEmployee")
.WithSummary("Retrieve an employee and their full subordinate hierarchy")
.Produces<EmployeeResponse>()
.Produces(StatusCodes.Status404NotFound);

app.Run();