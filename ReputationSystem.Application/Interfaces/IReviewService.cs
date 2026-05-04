using ReputationSystem.Application.DTOs;
using ReputationSystem.Domain.Entities;

namespace ReputationSystem.Application.Interfaces;

public interface IReviewService
{
	Task AddReviewAsync(Review review);
	Task<List<ReviewResponseDto>> GetByEntityAsync(Guid entityId);
}