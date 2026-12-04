using sprintApi.DTOs;
using sprintApi.Models;

namespace sprintApi.Services;

public interface IProfessorService
{
    Task<IEnumerable<Professor>> ListarTodos();
    Task Criar(ProfessorDTO professorDTO);
    Task Atualizar(int id, ProfessorDTO professorDTO);
    Task Deletar(int id);
}