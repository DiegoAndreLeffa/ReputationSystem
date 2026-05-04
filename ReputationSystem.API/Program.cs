using Microsoft.EntityFrameworkCore;
using ReputationSystem.Application.Interfaces;
using ReputationSystem.Application.Services;
using ReputationSystem.Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(opt =>
	opt.UseInMemoryDatabase("db"));

builder.Services.AddScoped<IReviewService, ReviewService>();

builder.Services.AddControllers();

var app = builder.Build();

app.MapControllers();

app.Run();