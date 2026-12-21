using MediatR;
using RentalSoftware.Application.Auth.Dtos;

namespace RentalSoftware.Application.Auth.Register;

public record RegisterUserCommand(string Email, string Password, string? DisplayName = null) : IRequest<UserDto>;