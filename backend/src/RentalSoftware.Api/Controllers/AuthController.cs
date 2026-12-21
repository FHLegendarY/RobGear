using System.ComponentModel.DataAnnotations;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using RentalSoftware.Api.Common;
using RentalSoftware.Api.Extensions;
using RentalSoftware.Application.Auth.ChangeEmail;
using RentalSoftware.Application.Auth.ChangePassword;
using RentalSoftware.Application.Auth.DeleteAccount;
using RentalSoftware.Application.Auth.Dtos;
using RentalSoftware.Application.Auth.GetCurrentUser;
using RentalSoftware.Application.Auth.Login;
using RentalSoftware.Application.Auth.Logout;
using RentalSoftware.Application.Auth.PasswordReset;
using RentalSoftware.Application.Auth.Refresh;
using RentalSoftware.Application.Auth.Register;
using RentalSoftware.Infrastructure.Persistence;
using RentalSoftware.Application.Auth.UpdateDisplayName;

namespace RentalSoftware.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly CookieService _cookies;

    public AuthController(IMediator mediator, CookieService cookies)
    {
        _mediator = mediator;
        _cookies = cookies;
    }

    [HttpPost("register")]
    [AllowAnonymous]
    [EnableRateLimiting("password-recovery")]
    public async Task<IActionResult> Register(
        [FromBody] RegisterRequest request,
        [FromServices] RegistrationVerificationService verification,
        CancellationToken ct)
    {
        if (!request.AcceptPrivacyPolicy)
        {
            return BadRequest(new { error = "Accept the privacy policy to create an account." });
        }

        if (!verification.CanSendEmail)
        {
            return StatusCode(503, new { error = "Registration email is currently unavailable." });
        }

        var registrationId = await verification.StartAsync(
            new RegisterUserCommand(request.Email, request.Password, request.DisplayName), ct);
        return Accepted(value: new { registrationId });
    }

    [HttpPost("verify-registration")]
    [AllowAnonymous]
    [EnableRateLimiting("password-recovery")]
    public async Task<IActionResult> VerifyRegistration(
        [FromBody] VerifyRegistrationRequest request,
        [FromServices] RegistrationVerificationService verification,
        CancellationToken ct)
    {
        var session = await verification.VerifyAsync(request.RegistrationId, request.Code, ct);
        if (session is null)
        {
            return BadRequest(new { error = "The code is incorrect or expired. Check it or start registration again." });
        }
        _cookies.SetAuthCookies(Response, session.AccessToken, session.RefreshToken, session.RefreshTokenExpiresAt);
        return NoContent();
    }

    public record VerifyRegistrationRequest(
        Guid RegistrationId,
        [Required, RegularExpression("[0-9]{6}")] string Code);

    [HttpPost("login")]
    [EnableRateLimiting("sign-in")]
    [AllowAnonymous]
    public async Task<ActionResult<UserDto>> Login(
        [FromBody] LoginRequest request,
        CancellationToken ct)
    {
        var result = await _mediator.Send(new LoginCommand(request.Email, request.Password), ct);
        _cookies.SetAuthCookies(Response, result.AccessToken, result.RefreshToken, result.RefreshTokenExpiresAt);
        return Ok(result.User);
    }

    [HttpPost("refresh")]
    [AllowAnonymous]
    public async Task<ActionResult<UserDto>> Refresh(CancellationToken ct)
    {
        var raw = _cookies.GetRefreshToken(Request);
        if (string.IsNullOrEmpty(raw))
        {
            return Unauthorized(new { error = "No refresh token." });
        }

        var result = await _mediator.Send(new RefreshTokenCommand(raw), ct);
        _cookies.SetAuthCookies(Response, result.AccessToken, result.RefreshToken, result.RefreshTokenExpiresAt);
        return Ok(result.User);
    }

    [HttpPost("forgot-password")]
    [AllowAnonymous]
    [EnableRateLimiting("password-recovery")]
    public IActionResult ForgotPassword(
        [FromBody] ForgotPasswordRequest request,
        [FromServices] PasswordResetQueue resets)
    {
        if (!resets.IsConfigured)
        {
            return StatusCode(503, new { error = "Password reset email is currently unavailable." });
        }

        resets.Enqueue(request.Email.Trim().ToLowerInvariant());
        return Accepted(value: new { message = "If the account exists, a reset link will be sent." });
    }

    [HttpPost("reset-password")]
    [AllowAnonymous]
    [EnableRateLimiting("password-recovery")]
    public async Task<IActionResult> ResetPassword(
        [FromBody] ResetPasswordRequest request,
        CancellationToken ct)
    {
        await _mediator.Send(
            new ResetPasswordCommand(request.Token, request.NewPassword, request.ConfirmPassword), ct);
        _cookies.ClearAuthCookies(Response);
        return NoContent();
    }

    [HttpPost("logout")]
    [AllowAnonymous]
    public async Task<IActionResult> Logout(CancellationToken ct)
    {
        var raw = _cookies.GetRefreshToken(Request);
        if (!string.IsNullOrEmpty(raw))
        {
            await _mediator.Send(new LogoutCommand(raw), ct);
        }

        _cookies.ClearAuthCookies(Response);
        return NoContent();
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<ActionResult<UserDto>> Me(CancellationToken ct)
    {
        var userId = User.GetUserId();
        var dto = await _mediator.Send(new GetCurrentUserQuery(userId), ct);
        return Ok(dto);
    }

    [HttpPut("me/display-name")]
    [Authorize]
    public async Task<ActionResult<UserDto>> UpdateDisplayName(
        [FromBody] UpdateDisplayNameRequest request,
        CancellationToken ct)
    {
        var dto = await _mediator.Send(
            new UpdateDisplayNameCommand(User.GetUserId(), request.DisplayName), ct);
        return Ok(dto);
    }

    [HttpPut("me/email")]
    [Authorize]
    public async Task<ActionResult<UserDto>> ChangeEmail(
        [FromBody] ChangeEmailRequest request,
        CancellationToken ct)
    {
        var dto = await _mediator.Send(
            new ChangeEmailCommand(User.GetUserId(), request.Email, request.CurrentPassword), ct);
        return Ok(dto);
    }

    [HttpPut("me/password")]
    [Authorize]
    public async Task<IActionResult> ChangePassword(
        [FromBody] ChangePasswordRequest request,
        CancellationToken ct)
    {
        await _mediator.Send(
            new ChangePasswordCommand(
                User.GetUserId(), request.CurrentPassword, request.NewPassword, request.ConfirmPassword),
            ct);
        return NoContent();
    }

    [HttpPost("me/delete")]
    [Authorize]
    public async Task<IActionResult> DeleteAccount(
        [FromBody] DeleteAccountRequest request,
        CancellationToken ct)
    {
        await _mediator.Send(
            new DeleteAccountCommand(User.GetUserId(), request.CurrentPassword), ct);
        _cookies.ClearAuthCookies(Response);
        return NoContent();
    }

    public record ForgotPasswordRequest([Required, EmailAddress, StringLength(320)] string Email);
    public record ResetPasswordRequest(string Token, string NewPassword, string ConfirmPassword);
    public record ChangeEmailRequest(string Email, string CurrentPassword);
    public record DeleteAccountRequest(string CurrentPassword);
    public record ChangePasswordRequest(string CurrentPassword, string NewPassword, string ConfirmPassword);
    public record UpdateDisplayNameRequest(string DisplayName);
    public record RegisterRequest(string Email, string Password, string? DisplayName = null, bool AcceptPrivacyPolicy = false);
    public record LoginRequest(string Email, string Password);
}