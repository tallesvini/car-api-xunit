using Bogus;
using Xunit;
using CarApi.Db;
using NSubstitute;
using CarApi.Handlers;
using CarApi.Services;
using FluentAssertions;
using CarApi.Handlers.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace CarApi.Tests.Handlers
{
    public sealed class AddCarCommandHandlerTests
    {
        private readonly AddCarCommandHandler _handler;
        private readonly Faker _faker = new("pt_BR");
        private readonly ICarChassiValidatorService _mockCarChassiValidatorService;
        private readonly AppDbContext _appDbContext;

        public AddCarCommandHandlerTests()
        {
            // In memory do EF
            var dbContextOptions = new DbContextOptionsBuilder<AppDbContext>();
            dbContextOptions.UseInMemoryDatabase("FundamentosTestes");

            _appDbContext = new AppDbContext(dbContextOptions.Options);

            // Moq Car Chassi
            _mockCarChassiValidatorService = Substitute.For<ICarChassiValidatorService>();

            _handler = new AddCarCommandHandler(_mockCarChassiValidatorService, _appDbContext);
        }

        [Fact]
        public async Task Handler_GivenChassiInvalid_ThenShouldThrowException()
        {
            // Given invalid chassi command
            var carName = _faker.Vehicle.Model();
            var invalidCommand = new AddCarCommand(carName);

            // Given invalid chassi
            _mockCarChassiValidatorService.CheckIfValidAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>())
                .Returns(Task.FromResult(false));

            // When handle
            var resultAction = () => _handler.Handle(invalidCommand, CancellationToken.None);

            // Then should return expection
            var expectedErrorMessage = $"[{carName}] chassi invalido!";

            await resultAction.Should().ThrowAsync<InvalidChassiException>()
                .WithMessage(expectedErrorMessage);
        }

        [Fact]
        public async Task Handle_GivenChassiValid_ThenShouldInsertAndReturnNewCar()
        {
            var expectedCarName = _faker.Vehicle.Model();
            var validCommand = new AddCarCommand(expectedCarName);

            // Given valid chassi
            _mockCarChassiValidatorService.CheckIfValidAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>())
                .Returns(Task.FromResult(true));

            // Then handler is called
            var result = await _handler.Handle(validCommand, CancellationToken.None);

            // Them should insert and return a new car.
            result.Name.Should().Be(expectedCarName);
            result.Id.Should().NotBeEmpty();

            var carId = result.Id;

            var insertedCar = await _appDbContext.Cars.SingleOrDefaultAsync(x => x.Id == carId, CancellationToken.None);

            insertedCar.Name.Should().Be(expectedCarName);
        }
    }
}
