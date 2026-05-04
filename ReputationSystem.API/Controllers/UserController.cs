using Microsoft.AspNetCore.Mvc;
using ReputationSystem.Application.Interfaces;

namespace ReputationSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
	private readonly IUserService _service;

	public UserController(IUserService service)
	{
		_service = service;
	}

	[HttpPost]
	public async Task<IActionResult> Create(string name)
	{
		var user = await _service.CreateAsync(name);
		return Ok(user);
	}

	[HttpGet]
	public async Task<IActionResult> GetAll()
	{
		return Ok(await _service.GetAllAsync());
	}
}