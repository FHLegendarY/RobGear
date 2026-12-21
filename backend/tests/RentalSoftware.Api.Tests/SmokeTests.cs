using FluentAssertions;

namespace RentalSoftware.Api.Tests;

/// <summary>
/// Placeholder smoke test. Full integration tests require a running Postgres
/// and are not part of the skeleton.
/// </summary>
public class SmokeTests
{
    [Fact]
    public void True_Is_True()
    {
        true.Should().BeTrue();
    }
}