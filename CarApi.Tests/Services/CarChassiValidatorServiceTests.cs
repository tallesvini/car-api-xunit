using Xunit;
using CarApi.Services;
using FluentAssertions;
using System.Diagnostics;

namespace CarApi.Tests.Services
{
    public sealed class CarChassiValidatorServiceTests
    {
        [Fact]
        public async Task CheckIfValidAsync_GivenAnyParams_ThenShouldReturnTrueAsync()
        {
            // Given any params
            var anyId = Guid.NewGuid();
            var validator = new CarChassiValidatorService();

            // Act
            var result = await validator.CheckIfValidAsync(anyId, CancellationToken.None);

            // Then should return true
            result.Should().BeTrue();
        }

        [Fact]
        public async Task CheckIfValidAsync_GivenAnyParams_ThenShouldTakeMoreThanTwoSecondsAsync()
        {
            // Given
            var anyId = Guid.NewGuid();
            var validator = new CarChassiValidatorService();

            // When
            var stopwatch = Stopwatch.StartNew();

            await validator.CheckIfValidAsync(anyId, CancellationToken.None);

            stopwatch.Stop();

            // Then
            stopwatch.Elapsed.Should().BeGreaterThan(TimeSpan.FromSeconds(2));
        }
    }
}
