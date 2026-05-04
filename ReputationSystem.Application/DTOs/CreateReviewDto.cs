namespace ReputationSystem.Application.DTOs;

public class CreateReviewDto
{
	public Guid UserId { get; set; }
	public Guid EntityId { get; set; }
	public int Rating { get; set; }
}
