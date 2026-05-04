using ReputationSystem.Domain.Entities;

namespace ReputationSystem.Application.Interfaces;

public interface IUserService
{
	Task<User> CreateAsync(string name);
	Task<List<User>> GetAllAsync();
}