using InnoShop.Identity.Application.Features.Auth.Commands.ConfirmEmail;
using InnoShop.Identity.Application.Features.Auth.Commands.ConfirmEmailChange;
using InnoShop.Identity.Application.Features.Auth.Commands.ForgotPassword;
using InnoShop.Identity.Application.Features.Auth.Commands.Login;
using InnoShop.Identity.Application.Features.Auth.Commands.Logout;
using InnoShop.Identity.Application.Features.Auth.Commands.RefreshToken;
using InnoShop.Identity.Application.Features.Auth.Commands.Register;
using InnoShop.Identity.Application.Features.Auth.Commands.ResendConfirmation;
using InnoShop.Identity.Application.Features.Auth.Commands.ResetPassword;
using InnoShop.Identity.Application.Features.Users.Commands.ChangePassword;
using InnoShop.Shared.Controllers;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InnoShop.Identity.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(IMediator mediator) : BaseApiController
{
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterCommand command, CancellationToken cancellationToken)
    {
        var response = await mediator.Send(command, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, response);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginCommand command, CancellationToken cancellationToken)
    {
        var response = await mediator.Send(command, cancellationToken);
        return Ok(response);
    }

    [HttpPost("refresh-token")]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenCommand command, CancellationToken cancellationToken)
    {
        var response = await mediator.Send(command, cancellationToken);
        return Ok(response);
    }

    [HttpGet("confirm-email")]
    public async Task<IActionResult> ConfirmEmail([FromQuery] string email, [FromQuery] string token, CancellationToken cancellationToken)
    {
        var command = new ConfirmEmailCommand { Email = email, Token = token };
        await mediator.Send(command, cancellationToken);
        return Ok(new { message = "Email confirmed successfully" });
    }

    [HttpGet("confirm-email-change")]
    public async Task<IActionResult> ConfirmEmailChange([FromQuery] string email, [FromQuery] string token, CancellationToken cancellationToken)
    {
        var command = new ConfirmEmailChangeCommand { Email = email, Token = token };
        await mediator.Send(command, cancellationToken);
        return Ok(new { message = "Email changed and confirmed successfully. Please log in again with your new email." });
    }

    [HttpPost("resend-confirmation")]
    public async Task<IActionResult> ResendConfirmation([FromBody] ResendConfirmationCommand command, CancellationToken cancellationToken)
    {
        await mediator.Send(command, cancellationToken);
        return Ok(new { message = "If your email is registered and not confirmed, a new confirmation link has been sent." });
    }

    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordCommand command, CancellationToken cancellationToken)
    {
        await mediator.Send(command, cancellationToken);
        return Ok(new { message = "Password reset email sent if the user exists" });
    }

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordCommand command, CancellationToken cancellationToken)
    {
        await mediator.Send(command, cancellationToken);
        return Ok(new { message = "Password reset successfully" });
    }

    [HttpPost("change-password")]
    [Authorize]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordCommand command, CancellationToken cancellationToken)
    {
        var commandWithUser = command with { UserId = GetCurrentUserId()!.Value };
        await mediator.Send(commandWithUser, cancellationToken);
        return Ok(new { message = "Password changed successfully" });
    }

    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout(CancellationToken cancellationToken)
    {
        await mediator.Send(new LogoutCommand { UserId = GetCurrentUserId()!.Value }, cancellationToken);
        return NoContent();
    }
}
