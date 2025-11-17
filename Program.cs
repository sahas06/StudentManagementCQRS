using System.Reflection;
using MediatR;
using Microsoft.EntityFrameworkCore;
using StudentManagementCQRS.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddDbContext<AppDbContext>(opts => opts.UseInMemoryDatabase("StudentsDb"));
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Enable Swagger ALWAYS
app.UseSwagger();
app.UseSwaggerUI();

// Seed Data
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    if (!db.Students.Any())
    {
        db.Students.AddRange(
            new StudentManagementCQRS.Models.Student { Name = "Alice", Age = 20, Department = "CS", Email = "alice@uni.edu" },
            new StudentManagementCQRS.Models.Student { Name = "Bob", Age = 22, Department = "ME", Email = "bob@uni.edu" }
        );
        db.SaveChanges();
    }
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();
