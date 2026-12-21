using FluentAssertions;
using Moq;
using RentalSoftware.Application.Auth.Register;
using RentalSoftware.Application.Common.Interfaces;
using RentalSoftware.Domain.Entities;
using RentalSoftware.Domain.Enums;
using RentalSoftware.Domain.Exceptions;
using RentalSoftware.Domain.Interfaces;

namespace RentalSoftware.Application.Tests.Auth;

public class RegisterUserCommandHandlerTests
{
    private readonly Mock<IUserRepository> _users = new();
    private readonly Mock<IPasswordHasher> _hasher = new();
    private readonly Mock<IUnitOfWork> _uow = new();

    private RegisterUserCommandHandler CreateSut() => new(_users.Object, _hasher.Object, _uow.Object);

    [Fact]
    public async Task Handle_ExistingEmail_ThrowsConflict()
    {
        _users.Setup(r => r.ExistsByEmailAsync("a@a.io", It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var act = () => CreateSut().Handle(new RegisterUserCommand("a@a.io", "Password123!"), default);

        await act.Should().ThrowAsync<ConflictException>();
    }

    [Fact]
    public async Task Handle_NewEmail_CreatesUserAsUserRole()
    {
        _users.Setup(r => r.ExistsByEmailAsync("a@a.io", It.IsAny<CancellationToken>())).ReturnsAsync(false);
        _hasher.Setup(h => h.Hash("Password123!")).Returns("hashed");

        User? captured = null;
        _users.Setup(r => r.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()))
              .Callback<User, CancellationToken>((u, _) => captured = u)
              .Returns(Task.CompletedTask);

        var dto = await CreateSut().Handle(new RegisterUserCommand("a@a.io", "Password123!", "  New User  "), default);

        dto.Email.Should().Be("a@a.io");
        dto.DisplayName.Should().Be("New User");
        dto.Role.Should().Be(UserRole.User.ToString());
        captured.Should().NotBeNull();
        captured!.PasswordHash.Should().Be("hashed");
        captured.DisplayName.Should().Be("New User");
        _uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}