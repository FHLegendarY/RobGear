using MediatR;
using RentalSoftware.Application.Software.Dtos;

namespace RentalSoftware.Application.Software.Queries.GetSoftwareById;

public record GetSoftwareByIdQuery(Guid Id) : IRequest<SoftwareDto>;