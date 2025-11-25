namespace Imadis.Recruitment.Tests;

public class CandidateTests
{
    [Fact]
    public void CandidateTests_GetFullName()
    {
        // Arrange
        var candidate = new Candidate("John", "Doe");

        // Act
        var actual = candidate.GetFullName();

        // Assert
        Check.That(actual).HasSameValueAs("John Doe");
    }
}
