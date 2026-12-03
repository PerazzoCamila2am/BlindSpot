using System.ComponentModel.DataAnnotations;
using BlindSpot.Presentation.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace BlindSpot.Presentation.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(
    ConfiguredUserService users,
    JwtTokenService tokens) : ControllerBase
{
    public sealed record LoginRequest(
        [Required, StringLength(100)]
        string Username,

        [Required, StringLength(256)]
        string Password);

    [AllowAnonymous]
    [EnableRateLimiting("login")]
    [HttpPost("login")]
    public IActionResult Login(LoginRequest request)
    {
        var role = users.ValidateCredentials(
            request.Username,
            request.Password);

        if (role is null)
        {
            return Problem(
                statusCode: 401,
                title: "Invalid credentials");
        }

        var token = tokens.GenerateToken(
            request.Username,
            role);

        Response.Headers["Cache-Control"] = "no-store";

        return Ok(new
        {
            accessToken = token,
            username = request.Username,
            role
        });
    }
}
