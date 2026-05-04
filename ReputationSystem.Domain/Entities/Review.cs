namespace ReputationSystem.Domain.Entities;

public class Review
{
	public Guid Id { get; set; }
	public Guid UserId { get; set; }
	public Guid EntityId { get; set; }
	public int Rating { get; set; }
	public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
	public bool IsSuspicious { get; set; } = false;
}