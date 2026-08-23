using Bogus;
using Xunit;
using CarApi.Entities;
using FluentAssertions;
using Xunit.Abstractions;

namespace CarApi.Tests.Entities
{
    public sealed class CarTests
    {
        private readonly Faker _faker = new Faker("pt_BR");
        private readonly ITestOutputHelper _outputHelper;

        public CarTests(ITestOutputHelper outputHelper)
        {
            _outputHelper = outputHelper;
        }

        [Fact]
        [Trait("Approach", "FluentAssertions")]
        public void FluentAssertionsConstructor_GivenAllParameters_ThenShouldSetThePropertiesCorrectly()
        {
            // Arrange
            var expectedId = Guid.NewGuid();
            var expectedName = _faker.Vehicle.Model();
            _outputHelper.WriteLine($"{expectedId} {expectedName}");

            // Act
            var carro = new Car(expectedId, expectedName);

            // Assert
            carro.Id.Should().Be(expectedId);
            carro.Name.Should().Be(expectedName);
        }

        [Fact]
        [Trait("Approach", "Static")]
        public void NoFakerConstructor_GivenAllParameters_ThenShouldSetThePropertiesCorrectly()
        {
            // Arrange
            var expectedId = Guid.NewGuid();
            var expectedName = "Nome do carro";

            // Act
            var carro = new Car(expectedId, expectedName);

            // Assert
            Assert.Equal(expectedName, carro.Name);
            Assert.Equal(expectedId, carro.Id);
        }

        [Fact]
        [Trait("Approach", "Faker")]
        public void FakerConstructor_GivenAllParameters_ThenShouldSetThePropertiesCorrectly()
        {
            // Arrange
            var expectedId = Guid.NewGuid();
            var expectedName = _faker.Vehicle.Model();
            _outputHelper.WriteLine($"{expectedId} {expectedName}");

            // Act
            var carro = new Car(expectedId, expectedName);

            // Assert
            Assert.Equal(expectedName, carro.Name);
            Assert.Equal(expectedId, carro.Id);
        }

        [Theory]
        [InlineData("Ferrari")]
        [InlineData("Fusca")]
        [InlineData("Gol")]
        [Trait("Approach", "Theory")]
        public void TheoryConstructor_GivenAllParameters_ThenShouldSetThePropertiesCorrectly(string expectedCarName)
        {
            // Arrange
            var expectedId = Guid.NewGuid();
            var expectedName = expectedCarName;

            // Act
            var carro = new Car(expectedId, expectedName);

            // Assert
            Assert.Equal(expectedName, carro.Name);
            Assert.Equal(expectedId, carro.Id);
        }

        [Fact]
        [Trait("Approach", "Empty")]
        public void EmptyConstructor_GivenEmpyConstructorParams_ThenShouldSetDefaultValues()
        {
            // Act
            var car = new Car();

            // Assert
            Assert.Equal(car.Id, Guid.Empty);
            Assert.Equal("Jaguar", car.Name);
        }
    }
}
