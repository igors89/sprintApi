using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using sprintApi.DTOs;
using sprintApi.Services;

namespace sprintApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AlunoController : ControllerBase
{
    private readonly IAlunoService _service;

    public AlunoController(IAlunoService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> Get() => Ok(await _service.ListarTodos());

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Post([FromBody] AlunoDTO alunoDTO)
    {
        try
        {
            await _service.Criar(alunoDTO);
            return Ok("Aluno cadastrado com sucesso!");
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{id}")]
    [Authorize]
    public async Task<IActionResult> Put(int id, [FromBody] AlunoDTO alunoDTO)
    {
        try
        {
            await _service.Atualizar(id, alunoDTO);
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
