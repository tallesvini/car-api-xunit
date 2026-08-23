using CarApi.Dtos;
using CarApi.Entities;
using MediatR;

namespace CarApi.Handlers;

internal record GetCarByIdQuery(Guid CardId) : IRequest<CarDto?>;