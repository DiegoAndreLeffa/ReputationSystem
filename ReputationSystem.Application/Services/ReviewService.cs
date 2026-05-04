using ReputationSystem.Application.Interfaces;
using ReputationSystem.Domain.Entities;

namespace ReputationSystem.Application.Services;

public class ReviewService : IReviewService
{
	private readonly IReviewRepository _repository;

	public ReviewService(IReviewRepository repository)
	{
		_repository = repository;
	}

	public async Task AddReviewAsync(Review review)
	{
		var recent = _repository.CountRecentByUser(
			review.UserId,
			DateTime.UtcNow.AddMinutes(-5)
		);

		if (recent > 5)
			throw new Exception("Possível fraude");

		await _repository.AddAsync(review);

		var reviews = _repository.GetByEntity(review.EntityId);
		var entity = _repository.GetEntityById(review.EntityId);

		entity.Score = reviews.Average(r => r.Rating);

		await _repository.SaveChangesAsync();
	}
}