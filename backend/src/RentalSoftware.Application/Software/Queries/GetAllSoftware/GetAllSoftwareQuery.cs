using MediatR;
using RentalSoftware.Application.Software.Dtos;

namespace RentalSoftware.Application.Software.Queries.GetAllSoftware;

public record GetAllSoftwareQuery() : IRequest<List<SoftwareDto>>;