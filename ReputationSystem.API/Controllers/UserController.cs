using Microsoft.AspNetCore.Mvc;
using ReputationSystem.Application.DTOs;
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
		try
		{
			if (string.IsNullOrWhiteSpace(name))
				return BadRequest(new { error = "Nome não pode estar vazio" });

			var user = await _service.CreateAsync(name);

			return Ok(new UserResponseDto
			{
				Id = user.Id,
				Name = user.Name,
				ReputationScore = user.ReputationScore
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
		var users = await _service.GetAllAsync();

		var response = users.Select(u => new UserResponseDto
		{
			Id = u.Id,
			Name = u.Name,
			ReputationScore = u.ReputationScore
		});

		return Ok(response);
	}

	[HttpGet("{id}")]
	public async Task<IActionResult> GetById(Guid id)
	{
		var users = await _service.GetAllAsync();
		var user = users.FirstOrDefault(u => u.Id == id);

		if (user == null)
			return NotFound();

		return Ok(new UserResponseDto
		{
			Id = user.Id,
			Name = user.Name,
			ReputationScore = user.ReputationScore
		});
	}

	[HttpGet("trusted")]
	public async Task<IActionResult> GetTrustedUsers()
	{
		var users = await _service.GetAllAsync();

		// Usuários com reputação > 2.0
		var trusted = users
			.Where(u => u.ReputationScore > 2.0)
			.OrderByDescending(u => u.ReputationScore)
			.Select(u => new UserResponseDto
			{
				Id = u.Id,
				Name = u.Name,
				ReputationScore = u.ReputationScore
			});

		return Ok(trusted);
	}
}