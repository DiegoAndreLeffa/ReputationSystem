namespace ReputationSystem.Application.DTOs;

public class UserResponseDto
{
	public Guid Id { get; set; }
	public string Name { get; set; } = string.Empty;
	public double ReputationScore { get; set; }
}
