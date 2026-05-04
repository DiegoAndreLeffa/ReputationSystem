using ReputationSystem.Domain.Entities;

namespace ReputationSystem.Application.Interfaces;

public interface IReviewService
{
	Task AddReviewAsync(Review review);
}