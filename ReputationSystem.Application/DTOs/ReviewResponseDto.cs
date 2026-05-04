namespace ReputationSystem.Application.DTOs;

public class ReviewResponseDto
{
	public Guid Id { get; set; }
	public Guid UserId { get; set; }
	public Guid EntityId { get; set; }
	public int Rating { get; set; }
	public DateTime CreatedAt { get; set; }
	public bool IsSuspicious { get; set; }
}
