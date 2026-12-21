using MediatR;

namespace RentalSoftware.Application.Software.Commands.DeleteSoftware;

public record DeleteSoftwareCommand(Guid Id) : IRequest;