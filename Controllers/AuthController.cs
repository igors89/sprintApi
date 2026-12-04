using Microsoft.AspNetCore.Mvc;
using sprintApi.DTOs;
using sprintApi.Services;

namespace sprintApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authservice;

    public AuthController(IAuthService authservice)
    {
        _authservice = authservice;
    }

    [HttpPost("registrar")]
    public async Task<IActionResult> Registrar([FromBody
    ] LoginDTO dto)
    {
        try
        {
            await _authservice.Registrar(dto);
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
            var token = await _authservice.Login(dto);
            return Ok(new {token, usuario = dto.NomeUsuario});
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new {erro = ex.Message});
        }
    }
}