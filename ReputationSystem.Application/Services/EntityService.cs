using ReputationSystem.Application.Interfaces;
using ReputationSystem.Domain.Entities;
using ReputationSystem.Infrastructure.Data;

namespace ReputationSystem.Application.Services;

public class EntityService : IEntityService
{
	private readonly AppDbContext _context;

	public EntityService(AppDbContext context)
	{
		_context = context;
	}

	public async Task<RatedEntity> CreateAsync(string name)
	{
		var entity = new RatedEntity
		{
			Id = Guid.NewGuid(),
			Name = name
		};

		_context.Entities.Add(entity);
		await _context.SaveChangesAsync();

		return entity;
	}

	public Task<List<RatedEntity>> GetAllAsync()
	{
		return Task.FromResult(_context.Entities.ToList());
	}
}