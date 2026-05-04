using Microsoft.EntityFrameworkCore;
using ReputationSystem.Domain.Entities;

namespace ReputationSystem.Infrastructure.Data;

public class AppDbContext : DbContext
{
	public DbSet<User> Users => Set<User>();
	public DbSet<RatedEntity> Entities => Set<RatedEntity>();
	public DbSet<Review> Reviews => Set<Review>();

	public AppDbContext(DbContextOptions<AppDbContext> options)
		: base(options)
	{
	}
}