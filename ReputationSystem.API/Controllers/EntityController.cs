using Microsoft.AspNetCore.Mvc;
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
		var entity = await _service.CreateAsync(name);
		return Ok(entity);
	}

	[HttpGet]
	public async Task<IActionResult> GetAll()
	{
		return Ok(await _service.GetAllAsync());
	}
}