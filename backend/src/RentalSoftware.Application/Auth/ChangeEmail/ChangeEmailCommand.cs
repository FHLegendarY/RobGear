using MediatR;
using RentalSoftware.Application.Auth.Dtos;

namespace RentalSoftware.Application.Auth.ChangeEmail;

public record ChangeEmailCommand(Guid UserId, string Email, string CurrentPassword) : IRequest<UserDto>;
