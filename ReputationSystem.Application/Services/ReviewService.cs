using ReputationSystem.Application.Interfaces;
using ReputationSystem.Domain.Entities;

namespace ReputationSystem.Application.Services;

public class ReviewService : IReviewService
{
	private readonly IReviewRepository _repository;
	private readonly IAppDbContext _context;

	public ReviewService(IReviewRepository repository, IAppDbContext context)
	{
		_repository = repository;
		_context = context;
	}

	public async Task AddReviewAsync(Review review)
	{
		var recent = _repository.CountRecentByUser(
			review.UserId,
			DateTime.UtcNow.AddMinutes(-5)
		);

		if (recent > 5)
		{
			review.IsSuspicious = true;

			var user = await _context.Users.FindAsync(review.UserId);
			if (user != null)
			{
				user.ReputationScore -= 0.5;

				if (user.ReputationScore < 0.1)
					user.ReputationScore = 0.1;
			}
		}

		await _repository.AddAsync(review);

		var reviewUser = await _context.Users.FindAsync(review.UserId);
		if (reviewUser != null && !review.IsSuspicious)
		{
			reviewUser.ReputationScore += 0.1;

			if (reviewUser.ReputationScore > 5)
				reviewUser.ReputationScore = 5;
		}

		var reviews = _repository.GetByEntity(review.EntityId);
		var entity = _repository.GetEntityById(review.EntityId);

		entity.Score = CalculatePonderatedScore(reviews);

		await _repository.SaveChangesAsync();
	}

	private double CalculatePonderatedScore(IEnumerable<Review> reviews)
	{
		if (!reviews.Any())
			return 0;

		var users = _context.Users.ToDictionary(u => u.Id);

		double totalPeso = 0;
		double totalScore = 0;

		foreach (var r in reviews)
		{
			if (!users.TryGetValue(r.UserId, out var user))
				continue;

			double peso = user.ReputationScore;

			if (r.IsSuspicious)
				peso *= 0.2;

			totalPeso += peso;
			totalScore += r.Rating * peso;
		}

		return totalPeso == 0 ? 0 : totalScore / totalPeso;
	}
}