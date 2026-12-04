using sprintApi.Models;

namespace sprintApi.Repositories;

public interface IAlunoRepository
{
    Task<IEnumerable<Aluno>> ListarTodos();
    Task Adicionar(Aluno aluno);
    Task<Aluno?> Buscar(int id);
    Task Atualizar(Aluno aluno);
    Task Remover(Aluno aluno);
}