using Microsoft.EntityFrameworkCore;
using ReputationSystem.Application.Interfaces;
using ReputationSystem.Domain.Entities;

namespace ReputationSystem.Infrastructure.Data;

public class AppDbContext : DbContext, IAppDbContext
{
	public DbSet<User> Users => Set<User>();
	public DbSet<RatedEntity> Entities => Set<RatedEntity>();
	public DbSet<Review> Reviews => Set<Review>();

	public AppDbContext(DbContextOptions<AppDbContext> options)
		: base(options)
	{
	}
}