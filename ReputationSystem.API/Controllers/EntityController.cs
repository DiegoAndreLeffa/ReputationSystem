using Microsoft.AspNetCore.Mvc;
using ReputationSystem.Application.DTOs;
using ReputationSystem.Application.Interfaces;

namespace ReputationSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EntityController : ControllerBase
{
	private readonly IEntityService _service;

	public EntityController(IEntityService service)
	{
		_service = service;
	}

	[HttpPost]
	public async Task<IActionResult> Create(string name)
	{
		try
		{
			if (string.IsNullOrWhiteSpace(name))
				return BadRequest(new { error = "Nome não pode estar vazio" });

			var entity = await _service.CreateAsync(name);

			return Ok(new EntityResponseDto
			{
				Id = entity.Id,
				Name = entity.Name,
				Score = entity.Score
			});
		}
		catch (Exception ex)
		{
			return BadRequest(new { error = ex.Message });
		}
	}

	[HttpGet]
	public async Task<IActionResult> GetAll()
	{
		var entities = await _service.GetAllAsync();

		var response = entities.Select(e => new EntityResponseDto
		{
			Id = e.Id,
			Name = e.Name,
			Score = e.Score
		});

		return Ok(response);
	}

	[HttpGet("{id}")]
	public async Task<IActionResult> GetById(Guid id)
	{
		var entities = await _service.GetAllAsync();
		var entity = entities.FirstOrDefault(e => e.Id == id);

		if (entity == null)
			return NotFound();

		return Ok(new EntityResponseDto
		{
			Id = entity.Id,
			Name = entity.Name,
			Score = entity.Score
		});
	}
}