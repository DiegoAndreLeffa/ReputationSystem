using Microsoft.EntityFrameworkCore;
using ReputationSystem.Domain.Entities;

namespace ReputationSystem.Application.Interfaces;

public interface IAppDbContext
{
	DbSet<User> Users { get; }
	DbSet<RatedEntity> Entities { get; }
	DbSet<Review> Reviews { get; }

	Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}