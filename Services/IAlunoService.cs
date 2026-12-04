using sprintApi.DTOs;
using sprintApi.Models;

namespace sprintApi.Services;

public interface IAlunoService
{
     Task<IEnumerable<Aluno>> ListarTodos();
     Task Criar(AlunoDTO alunoDTO);
     Task Atualizar(int id, AlunoDTO alunoDTO);
     Task Deletar(int id);
}