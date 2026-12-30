using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.InterFaces;
using WebApplication1.Repos;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<AppDbContext>(o => o.UseSqlServer(builder.Configuration.GetConnectionString("nameDb")));
builder.Services.AddScoped<ISteff, SteffRepo>();
builder.Services.AddScoped<IDepartment, DepartmentRepos>();
builder.Services.AddScoped<IGuest, GuestRepo>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
