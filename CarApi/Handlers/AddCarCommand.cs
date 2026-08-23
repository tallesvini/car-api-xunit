using CarApi.Dtos;
using MediatR;

namespace CarApi.Handlers;

internal record AddCarCommand(string Nome) : IRequest<CarDto>;