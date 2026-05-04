using ReputationSystem.Application.Interfaces;
using ReputationSystem.Domain.Entities;
using ReputationSystem.Infrastructure.Data;

namespace ReputationSystem.Application.Services;

public class ReviewService : IReviewService
{
	private readonly AppDbContext _context;

	public ReviewService(AppDbContext context)
	{
		_context = context;
	}

	public async Task AddReviewAsync(Review review)
	{
		// Regra simples de fraude
		var recent = _context.Reviews.Count(r =>
			r.UserId == review.UserId &&
			r.CreatedAt > DateTime.UtcNow.AddMinutes(-5));

		if (recent > 5)
			throw new Exception("Possível fraude");

		_context.Reviews.Add(review);

		var reviews = _context.Reviews
			.Where(r => r.EntityId == review.EntityId)
			.ToList();

		var entity = _context.Entities.First(e => e.Id == review.EntityId);

		entity.Score = reviews.Average(r => r.Rating);

		await _context.SaveChangesAsync();
	}
}