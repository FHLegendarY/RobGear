using MediatR;

namespace RentalSoftware.Application.Auth.Logout;

public record LogoutCommand(string RawRefreshToken) : IRequest;