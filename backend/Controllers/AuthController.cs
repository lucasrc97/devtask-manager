using DevTaskManager.Api.Dtos;
using DevTaskManager.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace DevTaskManager.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly ITokenService _tokenService;
    private readonly IConfiguration _configuration;

    public AuthController(ITokenService tokenService, IConfiguration configuration)
    {
        _tokenService = tokenService;
        _configuration = configuration;
    }

    // Endpoint público de login (usuário único para o MVP).
    // A senha vem do user-secrets ou da variável de ambiente Auth__Password.
    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        var expectedUser = _configuration["Auth:Username"];
        var expectedPass = _configuration["Auth:Password"];

        if (request.Username != expectedUser || request.Password != expectedPass)
            return Unauthorized(new { message = "Usuário ou senha inválidos." });

        var token = _tokenService.GenerateToken(request.Username);
        return Ok(new { token });
    }
}
