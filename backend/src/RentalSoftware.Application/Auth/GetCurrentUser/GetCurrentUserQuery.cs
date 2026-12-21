using MediatR;
using RentalSoftware.Application.Auth.Dtos;

namespace RentalSoftware.Application.Auth.GetCurrentUser;

public record GetCurrentUserQuery(Guid UserId) : IRequest<UserDto>;