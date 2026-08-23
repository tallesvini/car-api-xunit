using Bogus;
using Xunit;
using FluentAssertions;
using Xunit.Abstractions;
using CarApi.Handlers.Exceptions;

namespace CarApi.Tests.Handlers.Expections
{
    [Trait("Category", "InvalidChassiException")]
    public sealed class InvalidChassiExceptionTests
    {
        private readonly Faker _faker = new("pt_BR");
        private readonly ITestOutputHelper _outputHelper;

        public InvalidChassiExceptionTests(ITestOutputHelper outputHelper)
        {
            _outputHelper = outputHelper;
        }

        [Fact]
        public void Constructor_GivenMessage_ThenShouldSetMessageToExpection()
        {
            // Arrange
            var message = _faker.Lorem.Text();
            _outputHelper.WriteLine(message);

            // Act
            var expection = new InvalidChassiException(message);

            // Assert
            expection.Message.Should().Be(message);
        }
    }
}
