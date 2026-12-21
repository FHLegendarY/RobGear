using MediatR;
using RentalSoftware.Application.Auth.Dtos;

namespace RentalSoftware.Application.Auth.Refresh;

public record RefreshTokenCommand(string RawRefreshToken) : IRequest<AuthResult>;