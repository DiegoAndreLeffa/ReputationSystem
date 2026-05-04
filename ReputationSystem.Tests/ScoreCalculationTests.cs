using ReputationSystem.Domain.Entities;
using Xunit;

namespace ReputationSystem.Tests;

public class ScoreCalculationTests
{
	[Fact]
	public void EmptyReviewsList_ReturnsZero()
	{
		// Arrange
		var reviews = new List<Review>();

		// Act
		var score = CalculatePonderatedScore(reviews);

		// Assert
		Assert.Equal(0, score);
	}

	[Fact]
	public void SingleReview_CalculatesCorrectly()
	{
		// Arrange
		var user = new User { Id = Guid.NewGuid(), Name = "Test User", ReputationScore = 1.0 };
		var reviews = new List<Review>
		{
			new Review { Id = Guid.NewGuid(), UserId = user.Id, Rating = 5, IsSuspicious = false }
		};

		var users = new Dictionary<Guid, User> { { user.Id, user } };

		// Act
		var score = CalculatePonderatedScore(reviews, users);

		// Assert: 5 * 1.0 / 1.0 = 5
		Assert.Equal(5, score);
	}

	[Fact]
	public void SuspiciousReview_ReducesWeight()
	{
		// Arrange
		var trustyUser = new User { Id = Guid.NewGuid(), Name = "Trusty", ReputationScore = 3.0 };
		var suspiciousUser = new User { Id = Guid.NewGuid(), Name = "Suspicious", ReputationScore = 0.5 };

		var reviews = new List<Review>
		{
			new Review { Id = Guid.NewGuid(), UserId = trustyUser.Id, Rating = 5, IsSuspicious = false },
			new Review { Id = Guid.NewGuid(), UserId = suspiciousUser.Id, Rating = 1, IsSuspicious = true }
		};

		var users = new Dictionary<Guid, User>
		{
			{ trustyUser.Id, trustyUser },
			{ suspiciousUser.Id, suspiciousUser }
		};

		// Act
		var score = CalculatePonderatedScore(reviews, users);

		// Assert
		// Trusty: 5 * 3.0 = 15
		// Suspicious: 1 * 0.5 * 0.2 = 0.1
		// Total: (15 + 0.1) / (3.0 + 0.1) = 15.1 / 3.1 ≈ 4.87
		Assert.True(score > 4.5 && score < 5);
	}

	[Fact]
	public void MultipleTrustyUsers_HighScore()
	{
		// Arrange
		var user1 = new User { Id = Guid.NewGuid(), Name = "User 1", ReputationScore = 5.0 };
		var user2 = new User { Id = Guid.NewGuid(), Name = "User 2", ReputationScore = 4.5 };

		var reviews = new List<Review>
		{
			new Review { Id = Guid.NewGuid(), UserId = user1.Id, Rating = 5, IsSuspicious = false },
			new Review { Id = Guid.NewGuid(), UserId = user2.Id, Rating = 5, IsSuspicious = false }
		};

		var users = new Dictionary<Guid, User>
		{
			{ user1.Id, user1 },
			{ user2.Id, user2 }
		};

		// Act
		var score = CalculatePonderatedScore(reviews, users);

		// Assert: (5*5 + 5*4.5) / (5 + 4.5) = 47.5 / 9.5 = 5
		Assert.Equal(5, score);
	}

	private double CalculatePonderatedScore(List<Review> reviews, Dictionary<Guid, User>? users = null)
	{
		users ??= new Dictionary<Guid, User>();

		if (!reviews.Any())
			return 0;

		double totalPeso = 0;
		double totalScore = 0;

		foreach (var r in reviews)
		{
			if (!users.TryGetValue(r.UserId, out var user))
				continue;

			double peso = user.ReputationScore;

			if (r.IsSuspicious)
				peso *= 0.2;

			totalPeso += peso;
			totalScore += r.Rating * peso;
		}

		return totalPeso == 0 ? 0 : totalScore / totalPeso;
	}
}
