using ReputationSystem.Application.Interfaces;
using ReputationSystem.Domain.Entities;
using ReputationSystem.Infrastructure.Data;

namespace ReputationSystem.Application.Services;

public class UserService : IUserService
{
	private readonly AppDbContext _context;

	public UserService(AppDbContext context)
	{
		_context = context;
	}

	public async Task<User> CreateAsync(string name)
	{
		var user = new User
		{
			Id = Guid.NewGuid(),
			Name = name
		};

		_context.Users.Add(user);
		await _context.SaveChangesAsync();

		return user;
	}

	public Task<List<User>> GetAllAsync()
	{
		return Task.FromResult(_context.Users.ToList());
	}
}