using ReputationSystem.Domain.Entities;

namespace ReputationSystem.Application.Interfaces;

public interface IReviewRepository
{
	Task AddAsync(Review review);
	int CountRecentByUser(Guid userId, DateTime since);
	List<Review> GetByEntity(Guid entityId);
	RatedEntity GetEntityById(Guid entityId);
	Task SaveChangesAsync();
}