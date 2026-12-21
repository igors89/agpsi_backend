using Microsoft.AspNetCore.Mvc;
using agpsi_backend.DTOs;
using agpsi_backend.Services;

namespace agpsi_backend.Controllers;


[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("registrar")]
    public async Task<IActionResult> Registrar([FromBody
    ] LoginDTO dto)
    {
        try
        {
            await _authService.Registrar(dto);
            return Ok(new {mensagem = "Usuário cadastrado com sucesso!"});
        }
        catch (Exception ex)
        {
            return BadRequest(new {erro = ex.Message});
        }
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDTO dto)
    {
        try
        {
            var token = await _authService.Login(dto);
            return Ok(new {token, usuario = dto.Nome});
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new {erro = ex.Message});
        }
    }
}
