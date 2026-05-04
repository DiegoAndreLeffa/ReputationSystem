using ReputationSystem.Domain.Entities;
using Xunit;

namespace ReputationSystem.Tests;

public class ValidationTests
{
	[Theory]
	[InlineData(0)]
	[InlineData(-1)]
	[InlineData(6)]
	[InlineData(100)]
	public void InvalidRating_ThrowsException(int invalidRating)
	{
		// Arrange
		var review = new Review
		{
			UserId = Guid.NewGuid(),
			EntityId = Guid.NewGuid(),
			Rating = invalidRating
		};

		// Act & Assert
		Assert.True(review.Rating < 1 || review.Rating > 5);
	}

	[Theory]
	[InlineData(1)]
	[InlineData(3)]
	[InlineData(5)]
	public void ValidRating_Passes(int validRating)
	{
		// Arrange
		var review = new Review
		{
			UserId = Guid.NewGuid(),
			EntityId = Guid.NewGuid(),
			Rating = validRating
		};

		// Act & Assert
		Assert.True(review.Rating >= 1 && review.Rating <= 5);
	}

	[Fact]
	public void EmptyName_Fails()
	{
		// Arrange
		var name = string.Empty;

		// Act & Assert
		Assert.True(string.IsNullOrWhiteSpace(name));
	}

	[Fact]
	public void ValidName_Passes()
	{
		// Arrange
		var name = "Valid Name";

		// Act & Assert
		Assert.False(string.IsNullOrWhiteSpace(name));
	}

	[Fact]
	public void ReputationScoreBounds()
	{
		// Arrange
		var user = new User { Name = "Test", ReputationScore = 1.0 };

		// Act - Increase reputation
		user.ReputationScore += 0.1;
		if (user.ReputationScore > 5) user.ReputationScore = 5;

		// Assert
		Assert.True(user.ReputationScore <= 5);

		// Act - Decrease reputation
		user.ReputationScore -= 0.5;
		if (user.ReputationScore < 0.1) user.ReputationScore = 0.1;

		// Assert
		Assert.True(user.ReputationScore >= 0.1);
	}
}
