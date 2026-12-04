using sprintApi.DTOs;
using sprintApi.Models;

namespace sprintApi.Services;

public interface ITurmaService
{
     Task<IEnumerable<Turma>> ListarTodos();
     Task Criar(TurmaDTO turmaDTO);
     Task Atualizar(int id, TurmaDTO turmaDTO);
     Task Deletar(int id);
}