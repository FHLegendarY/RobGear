namespace RentalSoftware.Application.Auth.Dtos;

public record AuthResult(
    UserDto User,
    string AccessToken,
    string RefreshToken,
    DateTime RefreshTokenExpiresAt);