using CarApi.Db;
using CarApi.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CarApi.Handlers;

internal sealed class GetCarByIdQueryHandler(AppDbContext dbContext) : IRequestHandler<GetCarByIdQuery, CarDto?>
{
    public async Task<CarDto?> Handle(GetCarByIdQuery request, CancellationToken cancellationToken)
    {
        var car = await dbContext.Cars.SingleOrDefaultAsync(x => x.Id == request.CardId, cancellationToken: cancellationToken);
        return car is null ? null : new CarDto(car.Id, car.Name);
    }
}