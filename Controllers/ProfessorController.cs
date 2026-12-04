using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using sprintApi.DTOs;
using sprintApi.Services;

namespace sprintApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProfessorController : ControllerBase
{
    private readonly IProfessorService _service;

    public ProfessorController(IProfessorService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> Get() => Ok(await _service.ListarTodos());

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Post([FromBody] ProfessorDTO professorDTO)
    {
        try
        {
            await _service.Criar(professorDTO);
            return Ok("Professor cadastrado com sucesso!");
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{id}")]
    [Authorize]
    public async Task<IActionResult> Put(int id, [FromBody] ProfessorDTO professorDTO)
    {
        try
        {
            await _service.Atualizar(id, professorDTO);
            return Ok(new {mensagem = "Registro atualizado com sucesso!"});
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
    [HttpDelete("{id}")]
    [Authorize]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _service.Deletar(id);
            return Ok("Registro apagado com sucesso!");
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
