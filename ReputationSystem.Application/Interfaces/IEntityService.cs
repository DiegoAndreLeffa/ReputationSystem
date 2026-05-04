using ReputationSystem.Domain.Entities;

namespace ReputationSystem.Application.Interfaces;

public interface IEntityService
{
	Task<RatedEntity> CreateAsync(string name);
	Task<List<RatedEntity>> GetAllAsync();
}