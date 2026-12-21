using MediatR;
using RentalSoftware.Application.Auth.Dtos;

namespace RentalSoftware.Application.Auth.Login;

public record LoginCommand(string Email, string Password) : IRequest<AuthResult>;