using ReputationSystem.Application.DTOs;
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
		// 🔍 Validações
		if (review.Rating < 1 || review.Rating > 5)
			throw new ArgumentException("Rating deve estar entre 1 e 5");

		if (review.UserId == Guid.Empty)
			throw new ArgumentException("UserId inválido");

		if (review.EntityId == Guid.Empty)
			throw new ArgumentException("EntityId inválido");

		var user = await _context.Users.FindAsync(review.UserId);
		if (user == null)
			throw new ArgumentException("Usuário não encontrado");

		var entity = _repository.GetEntityById(review.EntityId);
		if (entity == null)
			throw new ArgumentException("Entidade não encontrada");

		// 🔍 Detecção de fraude
		var recent = _repository.CountRecentByUser(
			review.UserId,
			DateTime.UtcNow.AddMinutes(-5)
		);

		if (recent > 5)
		{
			review.IsSuspicious = true;
			Console.WriteLine($"🚨 [FRAUDE] Usuário {review.UserId} detectado com {recent} reviews em 5 min");

			var suspiciousUser = await _context.Users.FindAsync(review.UserId);
			if (suspiciousUser != null)
			{
				suspiciousUser.ReputationScore -= 0.5;

				if (suspiciousUser.ReputationScore < 0.1)
					suspiciousUser.ReputationScore = 0.1;
			}
		}

		// ✅ Salvar review
		await _repository.AddAsync(review);

		// ✅ Aumentar reputação por participação normal
		var reviewUser = await _context.Users.FindAsync(review.UserId);
		if (reviewUser != null && !review.IsSuspicious)
		{
			reviewUser.ReputationScore += 0.1;

			if (reviewUser.ReputationScore > 5)
				reviewUser.ReputationScore = 5;

			Console.WriteLine($"✅ Reputação de {reviewUser.Name}: {reviewUser.ReputationScore:F2}");
		}

		// 📊 Recalcular score da entidade
		var reviews = _repository.GetByEntity(review.EntityId);
		entity.Score = CalculatePonderatedScore(reviews);

		Console.WriteLine($"📈 Score de {entity.Name}: {entity.Score:F2}");

		await _context.SaveChangesAsync();
	}

	public async Task<List<ReviewResponseDto>> GetByEntityAsync(Guid entityId)
	{
		var reviews = _repository.GetByEntity(entityId);

		return reviews.Select(r => new ReviewResponseDto
		{
			Id = r.Id,
			UserId = r.UserId,
			EntityId = r.EntityId,
			Rating = r.Rating,
			CreatedAt = r.CreatedAt,
			IsSuspicious = r.IsSuspicious
		}).ToList();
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