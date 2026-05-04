using Microsoft.AspNetCore.Mvc;
using ReputationSystem.Application.DTOs;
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
	public async Task<IActionResult> Create(CreateReviewDto dto)
	{
		try
		{
			var review = new Review
			{
				Id = Guid.NewGuid(),
				UserId = dto.UserId,
				EntityId = dto.EntityId,
				Rating = dto.Rating
			};

			await _service.AddReviewAsync(review);
			return Ok(new { message = "Review criada com sucesso", review.Id });
		}
		catch (Exception ex)
		{
			return BadRequest(new { error = ex.Message });
		}
	}

	[HttpGet("entity/{entityId}")]
	public async Task<IActionResult> GetByEntity(Guid entityId)
	{
		var reviews = await _service.GetByEntityAsync(entityId);
		return Ok(reviews);
	}
}