using MediatR;
using RentalSoftware.Application.Auth.Dtos;

namespace RentalSoftware.Application.Auth.UpdateDisplayName;

public record UpdateDisplayNameCommand(Guid UserId, string DisplayName) : IRequest<UserDto>;
