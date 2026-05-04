using ReputationSystem.Application.Interfaces;
using ReputationSystem.Domain.Entities;
using ReputationSystem.Infrastructure.Data;

namespace ReputationSystem.Infrastructure.Repositories;

public class ReviewRepository : IReviewRepository
{
	private readonly AppDbContext _context;

	public ReviewRepository(AppDbContext context)
	{
		_context = context;
	}

	public async Task AddAsync(Review review)
	{
		await _context.Reviews.AddAsync(review);
	}

	public int CountRecentByUser(Guid userId, DateTime since)
	{
		return _context.Reviews.Count(r =>
			r.UserId == userId && r.CreatedAt > since);
	}

	public List<Review> GetByEntity(Guid entityId)
	{
		return _context.Reviews
			.Where(r => r.EntityId == entityId)
			.ToList();
	}

	public RatedEntity GetEntityById(Guid entityId)
	{
		return _context.Entities.First(e => e.Id == entityId);
	}

	public async Task SaveChangesAsync()
	{
		await _context.SaveChangesAsync();
	}
}