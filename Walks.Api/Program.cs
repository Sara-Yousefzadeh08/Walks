using Microsoft.EntityFrameworkCore;
using Walks.Api.Data;
using Walks.Api.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<WalksDbContext>(option => option.UseSqlServer(builder.Configuration.GetConnectionString
    ("WalksConnectionString")));
builder.Services.AddScoped<IRegionRepository, SQLRegionRepository>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();