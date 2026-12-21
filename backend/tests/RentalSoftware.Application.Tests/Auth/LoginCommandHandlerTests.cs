using FluentAssertions;
using Moq;
using RentalSoftware.Application.Auth.Login;
using RentalSoftware.Application.Common;
using RentalSoftware.Application.Common.Interfaces;
using RentalSoftware.Domain.Entities;
using RentalSoftware.Domain.Enums;
using RentalSoftware.Domain.Exceptions;
using RentalSoftware.Domain.Interfaces;

namespace RentalSoftware.Application.Tests.Auth;

public class LoginCommandHandlerTests
{
    private readonly Mock<IUserRepository> _users = new();
    private readonly Mock<IRefreshTokenRepository> _refresh = new();
    private readonly Mock<IPasswordHasher> _hasher = new();
    private readonly Mock<IJwtService> _jwt = new();
    private readonly Mock<IUnitOfWork> _uow = new();

    private LoginCommandHandler CreateSut() => new(
        _users.Object,
        _refresh.Object,
        _hasher.Object,
        _jwt.Object,
        _uow.Object,
        new JwtConfig { RefreshTokenDays = 7, AccessTokenMinutes = 15 });

    [Fact]
    public async Task Handle_UnknownEmail_ThrowsUnauthorized()
    {
        _users.Setup(r => r.GetByEmailAsync("x@x.io", It.IsAny<CancellationToken>()))
              .ReturnsAsync((User?)null);

        var act = () => CreateSut().Handle(new LoginCommand("x@x.io", "pwd"), default);

        await act.Should().ThrowAsync<UnauthorizedException>();
    }

    [Fact]
    public async Task Handle_BadPassword_ThrowsUnauthorized()
    {
        var user = new User("x@x.io", "hash", UserRole.User);
        _users.Setup(r => r.GetByEmailAsync("x@x.io", It.IsAny<CancellationToken>()))
              .ReturnsAsync(user);
        _hasher.Setup(h => h.Verify("pwd", "hash")).Returns(false);

        var act = () => CreateSut().Handle(new LoginCommand("x@x.io", "pwd"), default);

        await act.Should().ThrowAsync<UnauthorizedException>();
    }

    [Fact]
    public async Task Handle_ValidCredentials_ReturnsTokensAndPersistsRefresh()
    {
        var user = new User("x@x.io", "hash", UserRole.User);
        _users.Setup(r => r.GetByEmailAsync("x@x.io", It.IsAny<CancellationToken>())).ReturnsAsync(user);
        _hasher.Setup(h => h.Verify("pwd", "hash")).Returns(true);
        _jwt.Setup(j => j.GenerateAccessToken(user)).Returns("access.jwt");
        _jwt.Setup(j => j.GenerateRefreshToken()).Returns("raw.refresh");
        _jwt.Setup(j => j.HashRefreshToken("raw.refresh")).Returns("hashed.refresh");

        var result = await CreateSut().Handle(new LoginCommand("x@x.io", "pwd"), default);

        result.AccessToken.Should().Be("access.jwt");
        result.RefreshToken.Should().Be("raw.refresh");
        result.User.Email.Should().Be("x@x.io");
        _refresh.Verify(r => r.AddAsync(It.IsAny<RefreshToken>(), It.IsAny<CancellationToken>()), Times.Once);
        _uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}