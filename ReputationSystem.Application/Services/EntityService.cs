using ReputationSystem.Application.Interfaces;
using ReputationSystem.Domain.Entities;

namespace ReputationSystem.Application.Services;

public class EntityService : IEntityService
{
	private readonly IAppDbContext _context;

	public EntityService(IAppDbContext context)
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