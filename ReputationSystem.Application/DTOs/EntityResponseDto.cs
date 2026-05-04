namespace ReputationSystem.Application.DTOs;

public class EntityResponseDto
{
	public Guid Id { get; set; }
	public string Name { get; set; } = string.Empty;
	public double Score { get; set; }
}
