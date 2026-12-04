using sprintApi.DTOs;
using sprintApi.Models;

namespace sprintApi.Services;

public interface IDisciplinaService
{
     Task<IEnumerable<Disciplina>> ListarTodos();
     Task Criar(DisciplinaDTO disciplinaDTO);
     Task Atualizar(int id, DisciplinaDTO disciplinaDTO);
     Task Deletar(int id);
}