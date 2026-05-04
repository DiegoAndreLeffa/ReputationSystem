using Microsoft.AspNetCore.Mvc;
using ReputationSystem.Application.Interfaces;
using ReputationSystem.Domain.Entities;

namespace ReputationSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReviewController : ControllerBase
{
	private readonly IReviewService _service;

	public ReviewController(IReviewService service)
	{
		_service = service;
	}

	[HttpPost]
	public async Task<IActionResult> Create(Review review)
	{
		await _service.AddReviewAsync(review);
		return Ok();
	}
}