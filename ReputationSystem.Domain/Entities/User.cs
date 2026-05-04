namespace ReputationSystem.Domain.Entities;

public class User
{
	public Guid Id { get; set; }
	public string Name { get; set; } = string.Empty;
	public double ReputationScore { get; set; } = 1.0;
}