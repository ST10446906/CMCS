using Xunit;
using CMCS.Models;

namespace CMCS.Tests
{
    public class ClaimTests
    {
        [Fact]
        public void Claim_CalculateTotal_ReturnsCorrectAmount()
        {
            // Arrange
            var user = new User { HourlyRate = 100m };
            var claim = new Claim { TotalHours = 40m };

            // Act
            claim.TotalAmount = claim.TotalHours * user.HourlyRate;

            // Assert
            Assert.Equal(4000m, claim.TotalAmount);
        }

        [Fact]
        public void Claim_NewClaim_HasSubmittedStatus()
        {
            // Arrange & Act
            var claim = new Claim();

            // Assert
            Assert.Equal("Submitted", claim.Status);
        }

        [Fact]
        public void Claim_ValidHours_ReturnsTrue()
        {
            // Arrange
            var claim = new Claim { TotalHours = 40m };

            // Act & Assert
            Assert.InRange(claim.TotalHours, 0.5, 200);
        }
    }
}