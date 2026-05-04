namespace ReputationSystem.Domain.Entities;

public class RatedEntity
{
	public Guid Id { get; set; }
	public string Name { get; set; } = string.Empty;
	public double Score { get; set; }
}